using Levolution.Clock;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Levolution.Clock.Progressable
{
    /// <summary>
    /// 0-1の進行状況を管理する進捗可能なアニメーション定義。
    /// IEnumerable パターンに基づき、アニメーション定義と実行状態を分離する。
    /// </summary>
    /// <remarks>
    /// このクラスは IEnumerable&lt;float&gt; を実装し、アニメーションの進行状況（0-1）を
    /// 列挙可能なシーケンスとして扱える。実際の進行状況管理は Progressor が担当する。
    /// 
    /// 使用例:
    /// <code>
    /// var progressable = new Progressable(2.0f);
    /// foreach (var progress in progressable)
    /// {
    ///     // 進行状況に応じた処理
    ///     var value = progress;
    /// }
    /// </code>
    /// </remarks>
    public readonly struct Progressable<TClock> : IClock, IEnumerable<float> where TClock : notnull, IClock
    {
        /// <summary>
        /// アニメーションの継続時間（秒）。
        /// </summary>
        /// <value>アニメーションが完了するまでの時間。0以下の場合は即座に完了する。</value>
        public float Duration { get; }

        /// <summary>
        /// 時間の取得に使用するクロック。
        /// </summary>
        /// <value>現在時刻を提供するオブジェクト。nullの場合はデフォルトプロバイダーを使用する。</value>
        public TClock Clock { get; }

        /// <summary>
        /// この Progressable に続く時間を取得する。
        /// </summary>
        public float GetTime() => Math.Min(0, Clock.GetTime() - Duration);

        /// <summary>
        /// Progressable の新しいインスタンスを初期化する。
        /// </summary>
        /// <param name="duration">アニメーションの継続時間（秒）。</param>
        /// <param name="clock">クロック。null の場合はデフォルトの Unity プロバイダーを使用する。</param>
        /// <exception cref="ArgumentOutOfRangeException">duration が負の値の場合。</exception>
        public Progressable(float duration, TClock clock)
        {
            if (duration < 0)
                throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be non-negative.");

            Duration = duration;
            Clock = clock;
        }

        /// <summary>
        /// 進行状況を列挙する Progressor を取得する。
        /// </summary>
        /// <returns>このアニメーションの進行状況を管理する Progressor インスタンス。</returns>
        /// <remarks>
        /// このメソッドを呼び出すたびに新しい Progressor が作成される。
        /// 複数の Progressor を同時に使用することで、同じアニメーション定義を
        /// 複数回並行して実行できる。
        /// </remarks>
        public Progressor<TClock> GetEnumerator() => new(this);

        /// <summary>
        /// ジェネリック版の列挙子を取得する。
        /// </summary>
        /// <returns>進行状況を列挙する IEnumerator&lt;float&gt;。</returns>
        IEnumerator<float> IEnumerable<float>.GetEnumerator() => GetEnumerator();


        /// <summary>
        /// 非ジェネリック版の列挙子を取得する。
        /// </summary>
        /// <returns>進行状況を列挙する IEnumerator。</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// Progressable の進行状況を管理する列挙子。
    /// IEnumerator パターンに基づき、アニメーションの進行状況を段階的に提供する。
    /// </summary>
    /// <remarks>
    /// この構造体は IEnumerator&lt;float&gt; を実装し、MoveNext() の呼び出しごとに
    /// アニメーションの現在の進行状況（0-1の範囲）を Current プロパティで提供する。
    /// 
    /// アニメーションが完了すると MoveNext() は false を返し、列挙が終了する。
    /// Dispose() を呼び出してリソースを適切に解放すること。
    /// </remarks>
    public struct Progressor<TClock> : IEnumerator<float> where TClock : notnull, IClock
    {
        private readonly Progressable<TClock> _progressable;

        /// <summary>
        /// 現在のアニメーション進行状況（0-1の範囲）。
        /// </summary>
        /// <value>
        /// 0.0: アニメーション開始
        /// 1.0: アニメーション完了
        /// </value>
        /// <exception cref="InvalidOperationException">
        /// MoveNext() が一度も呼び出されていない、または最後の MoveNext() が false を返した場合。
        /// </exception>
        /// <remarks>
        /// この値は Duration に基づいて計算され、時間の経過に応じて 0 から 1 に向かって増加する。
        /// Duration が 0 の場合は常に 1.0 を返す。
        /// </remarks>
        public readonly float Current => float.IsNaN(_startTime)
            ? throw new InvalidOperationException("Progressor has not started yet. Call MoveNext() first.")
            : _progressable.Duration > 0
                ? Math.Clamp(_elapsedTime / _progressable.Duration, 0, 1)
                : 1.0f;

        /// <summary>
        /// 非ジェネリック版の現在値。
        /// </summary>
        /// <value>Current プロパティと同じ値をオブジェクト型で返す。</value>
        readonly object IEnumerator.Current => Current;

        private float _startTime;
        private float _elapsedTime;
        private bool _isDisposed;

        /// <summary>
        /// 指定された Progressable に対する新しい Progressor を初期化する。
        /// </summary>
        /// <param name="progressable">進行状況を管理する対象の Progressable。</param>
        /// <remarks>
        /// 初期化時点では開始時刻は設定されない（NaN状態）。
        /// 最初の MoveNext() 呼び出し時に開始時刻が記録される。
        /// </remarks>
        public Progressor(Progressable<TClock> progressable)
        {
            _progressable = progressable;
            _startTime = float.NaN;
            _elapsedTime = 0;
            _isDisposed = false;
        }

        /// <summary>
        /// Progressor によって使用されているリソースを解放する。
        /// </summary>
        /// <remarks>
        /// このメソッドを呼び出した後は、このインスタンスの他のメソッドを使用してはいけない。
        /// using ステートメントや foreach ループの終了時に自動的に呼び出される。
        /// </remarks>
        public void Dispose()
        {
            _isDisposed = true;
        }

        /// <summary>
        /// 次の進行状況に進む。
        /// </summary>
        /// <returns>
        /// アニメーションがまだ進行中の場合は true、完了した場合は false。
        /// </returns>
        /// <exception cref="ObjectDisposedException">
        /// この Progressor が既に破棄されている場合。
        /// </exception>
        /// <remarks>
        /// 最初の呼び出し時にアニメーションの開始時刻を記録する。
        /// その後の呼び出しでは現在時刻から経過時間を計算し、Duration と比較して
        /// アニメーションの継続可否を判定する。
        /// 
        /// このメソッドが false を返した後は、Current プロパティにアクセスすると
        /// InvalidOperationException が発生する。
        /// </remarks>
        public bool MoveNext()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(Progressor<TClock>));

            // 初回呼び出し時：開始時刻を記録
            if (float.IsNaN(_startTime))
            {
                _startTime = _progressable.Clock.GetTime();
            }

            // 経過時間を計算
            _elapsedTime = _progressable.Clock.GetTime() - _startTime;

            // Duration が 0 以下の場合は即座に完了
            if (_progressable.Duration <= 0)
                return false;

            // アニメーションが継続中かどうかを判定
            return _elapsedTime < _progressable.Duration;
        }

        /// <summary>
        /// 未サポート。このメソッドは常に NotSupportedException を発生させる。
        /// 同じアニメーションを再実行したい場合は、新しい Progressor インスタンスを作成する。
        /// </remarks>
        public void Reset()
        {
            throw new NotSupportedException("Animation progress cannot be reset. Create a new Progressor instance instead.");
        }
    }


    /// <summary>
    /// 0-1の進行状況を具体的な値にスケールして管理する進捗可能なアニメーション定義。
    /// IEnumerable パターンに基づき、アニメーション定義と実行状態を分離する。
    /// </summary>
    /// <typeparam name="TClock">時間のクロックの型。</typeparam>
    /// <typeparam name="T">スケール対象の値の型。</typeparam>
    /// <typeparam name="TLerp">線形補間を行う型。</typeparam>
    /// <remarks>
    /// このクラスは IEnumerable&lt;T&gt; を実装し、アニメーションの進行状況に応じてスケールされた値を
    /// 列挙可能なシーケンスとして扱える。内部的に Progressable&lt;TClock&gt; を使用して
    /// 進行状況を管理し、ValueScaler で値をスケールする。
    /// 
    /// 使用例:
    /// <code>
    /// var scaler = new ValueScaler&lt;float, FloatLerp&gt;(0f, 1f, new FloatLerp());
    /// var progressable = new Progressable&lt;ManualClock, float, FloatLerp&gt;(2.0f, clock, scaler);
    /// foreach (var scale in progressable)
    /// {
    ///     // スケールされた値に応じた処理
    ///     ApplyValue(scale);
    /// }
    /// </code>
    /// </remarks>
    public readonly struct Progressable<TClock, T, TLerp> : IClock, IEnumerable<T>
        where TClock : notnull, IClock
        where TLerp : struct, ILerp<T>
    {
        private readonly Progressable<TClock> _progressable;
        public float GetTime() => _progressable.GetTime();

        /// <summary>
        /// アニメーションの継続時間（秒）。
        /// </summary>
        /// <value>アニメーションが完了するまでの時間。0以下の場合は即座に完了する。</value>
        public float Duration => _progressable.Duration;

        /// <summary>
        /// 時間の取得に使用するクロック。
        /// </summary>
        /// <value>現在時刻を提供するオブジェクト。</value>
        public TClock Clock => _progressable.Clock;

        /// <summary>
        /// 値のスケーリングを行う ValueScaler インスタンス。
        /// </summary>
        /// <value>進行状況を具体的な値にスケールするオブジェクト。</value>
        public ValueScaler<T, TLerp> ValueScaler { get; }

        /// <summary>
        /// Progressable の新しいインスタンスを初期化する。
        /// </summary>
        /// <param name="duration">アニメーションの継続時間（秒）。</param>
        /// <param name="clock">クロック。</param>
        /// <param name="valueScaler">値のスケーリングを行う ValueScaler インスタンス。</param>
        /// <exception cref="ArgumentOutOfRangeException">duration が負の値の場合。</exception>
        /// <exception cref="ArgumentNullException">valueScaler が null の場合。</exception>
        public Progressable(float duration, TClock clock, ValueScaler<T, TLerp> valueScaler)
        {
            _progressable = new(duration, clock);
            ValueScaler = valueScaler;
        }

        /// <summary>
        /// スケールされた値を列挙する ValueProgressor を取得する。
        /// </summary>
        /// <returns>このアニメーションのスケールされた値を管理する ValueProgressor インスタンス。</returns>
        /// <remarks>
        /// このメソッドを呼び出すたびに新しい ValueProgressor が作成される。
        /// 複数の ValueProgressor を同時に使用することで、同じアニメーション定義を
        /// 複数回並行して実行できる。
        /// </remarks>
        public ValueProgressor<TClock, T, TLerp> GetEnumerator() => new(this);

        /// <summary>
        /// ジェネリック版の列挙子を取得する。
        /// </summary>
        /// <returns>スケールされた値を列挙する IEnumerator&lt;T&gt;。</returns>
        IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// 非ジェネリック版の列挙子を取得する。
        /// </summary>
        /// <returns>スケールされた値を列挙する IEnumerator。</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// Progressable&lt;TClock, T, TLerp&gt; のスケールされた値を管理する列挙子。
    /// IEnumerator パターンに基づき、アニメーションの進行状況に応じてスケールされた値を段階的に提供する。
    /// </summary>
    /// <typeparam name="TClock">時間のクロックの型。</typeparam>
    /// <typeparam name="T">スケール対象の値の型。</typeparam>
    /// <typeparam name="TLerp">線形補間を行う型。</typeparam>
    /// <remarks>
    /// この構造体は IEnumerator&lt;T&gt; を実装し、内部的に Progressor&lt;TClock&gt; を使用して
    /// 進行状況を管理し、ValueScaler でスケールされた値を提供する。
    /// 
    /// アニメーションが完了すると MoveNext() は false を返し、列挙が終了する。
    /// Dispose() を呼び出してリソースを適切に解放すること。
    /// </remarks>
    public struct ValueProgressor<TClock, T, TLerp> : IEnumerator<T>
        where TClock : notnull, IClock
        where TLerp : struct, ILerp<T>
    {
        private readonly ValueScaler<T, TLerp> _valueScaler;
        private Progressor<TClock> _progressor;

        /// <summary>
        /// 現在のスケールされた値。
        /// </summary>
        /// <value>
        /// アニメーションの現在の進行状況（0-1）に応じてスケールされた値。
        /// </value>
        /// <exception cref="InvalidOperationException">
        /// MoveNext() が一度も呼び出されていない、または最後の MoveNext() が false を返した場合。
        /// </exception>
        /// <remarks>
        /// この値は内部の進行状況（0-1）を ValueScaler でスケールして計算される。
        /// Duration が 0 の場合は終了値が返される。
        /// </remarks>
        public readonly T Current => _valueScaler.Scale(_progressor.Current);

        /// <summary>
        /// 非ジェネリック版の現在値。
        /// </summary>
        /// <value>Current プロパティと同じ値をオブジェクト型で返す。</value>
        readonly object IEnumerator.Current => Current;

        /// <summary>
        /// 指定された Progressable に対する新しい ValueProgressor を初期化する。
        /// </summary>
        /// <param name="progressable">スケールされた値を管理する対象の Progressable。</param>
        /// <remarks>
        /// 初期化時点では内部の Progressor も初期化される。
        /// 最初の MoveNext() 呼び出し時に開始時刻が記録される。
        /// </remarks>
        public ValueProgressor(Progressable<TClock, T, TLerp> progressable)
        {
            _valueScaler = progressable.ValueScaler;
            _progressor = new(new(progressable.Duration, progressable.Clock));
        }

        /// <summary>
        /// ValueProgressor によって使用されているリソースを解放する。
        /// </summary>
        /// <remarks>
        /// このメソッドを呼び出した後は、このインスタンスの他のメソッドを使用してはいけない。
        /// using ステートメントや foreach ループの終了時に自動的に呼び出される。
        /// </remarks>
        public void Dispose() => _progressor.Dispose();

        /// <summary>
        /// 次のスケールされた値に進む。
        /// </summary>
        /// <returns>
        /// アニメーションがまだ進行中の場合は true、完了した場合は false。
        /// </returns>
        /// <exception cref="ObjectDisposedException">
        /// この ValueProgressor が既に破棄されている場合。
        /// </exception>
        /// <remarks>
        /// 内部の Progressor の MoveNext() を呼び出して進行状況を更新する。
        /// 
        /// このメソッドが false を返した後は、Current プロパティにアクセスすると
        /// InvalidOperationException が発生する。
        /// </remarks>
        public bool MoveNext() => _progressor.MoveNext();

        /// <summary>
        /// 未サポート。このメソッドは常に NotSupportedException を発生させる。
        /// 同じアニメーションを再実行したい場合は、新しい ValueProgressor インスタンスを作成する。
        /// </summary>
        /// <exception cref="NotSupportedException">常に発生する。</exception>
        public void Reset() => _progressor.Reset();
    }
}

