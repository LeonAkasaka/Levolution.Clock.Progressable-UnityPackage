using Levolution.Clock;
using System.Collections;
using System.Collections.Generic;

namespace Levolution.Clock.Progressable
{
    /// <summary>
    /// 進行状況の差分を管理する進捗可能なアニメーション定義。
    /// IEnumerable パターンに基づき、アニメーション定義と実行状態を分離する。
    /// </summary>
    /// <typeparam name="TClock">時間プロバイダーの型。</typeparam>
    /// <remarks>
    /// このクラスは IEnumerable&lt;float&gt; を実装し、アニメーションの進行状況差分を
    /// 列挙可能なシーケンスとして扱える。実際の進行状況管理は DeltaProgressor が担当する。
    /// 
    /// 使用例:
    /// <code>
    /// var deltaProgressable = new DeltaProgressable&lt;ManualClock&gt;(2.0f, timeProvider);
    /// foreach (var progressDelta in deltaProgressable)
    /// {
    ///     // フレーム間の進行状況差分に応じた処理
    ///     var moveDelta = distance * progressDelta;
    ///     transform.position += transform.forward * moveDelta;
    ///     await Task.Yield();
    /// }
    /// </code>
    /// </remarks>
    public readonly struct DeltaProgressable<TClock> : IEnumerable<float>
    where TClock : notnull, IClock
    {
        private readonly Progressable<TClock> _progressable;

        /// <summary>
        /// アニメーションの継続時間（秒）。
        /// </summary>
        /// <value>アニメーションが完了するまでの時間。0以下の場合は即座に完了する。</value>
        public float Duration => _progressable.Duration;

        /// <summary>
        /// 時間の取得に使用するプロバイダー。
        /// </summary>
        /// <value>現在時刻を提供するオブジェクト。</value>
        public TClock Clock => _progressable.Clock;

        /// <summary>
        /// DeltaProgressable の新しいインスタンスを初期化する。
        /// </summary>
        /// <param name="duration">アニメーションの継続時間（秒）。</param>
        /// <param name="clock">時間プロバイダー。</param>
        /// <exception cref="ArgumentOutOfRangeException">duration が負の値の場合。</exception>
        public DeltaProgressable(float duration, TClock clock)
        {
            _progressable = new(duration, clock);
        }

        /// <summary>
        /// 内部の Progressable から DeltaProgressable を作成する。
        /// </summary>
        /// <param name="progressable">基となる Progressable。</param>
        public DeltaProgressable(Progressable<TClock> progressable)
        {
            _progressable = progressable;
        }

        /// <summary>
        /// 進行状況差分を列挙する DeltaProgressor を取得する。
        /// </summary>
        /// <returns>このアニメーションの進行状況差分を管理する DeltaProgressor インスタンス。</returns>
        /// <remarks>
        /// このメソッドを呼び出すたびに新しい DeltaProgressor が作成される。
        /// 複数の DeltaProgressor を同時に使用することで、同じアニメーション定義を
        /// 複数回並行して実行できる。
        /// </remarks>
        public DeltaProgressor<TClock> GetEnumerator() => new(_progressable);

        /// <summary>
        /// ジェネリック版の列挙子を取得する。
        /// </summary>
        /// <returns>進行状況差分を列挙する IEnumerator&lt;float&gt;。</returns>
        IEnumerator<float> IEnumerable<float>.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// 非ジェネリック版の列挙子を取得する。
        /// </summary>
        /// <returns>進行状況差分を列挙する IEnumerator。</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// Progressable の経過時間の差分を管理する列挙子。
    /// IEnumerator パターンに基づき、MoveNext() 毎に前回からの経過時間差分を段階的に提供する。
    /// </summary>
    /// <typeparam name="TClock">時間プロバイダーの型。</typeparam>
    /// <remarks>
    /// この構造体は IEnumerator&lt;float&gt; を実装し、内部的に Progressable&lt;TClock&gt; を使用して
    /// 進行状況を管理し、MoveNext() の呼び出し毎に前回からの経過時間差分を Current で提供する。
    /// 
    /// 使用例:
    /// <code>
    /// var progressable = new Progressable&lt;ManualClock&gt;(2.0f, timeProvider);
    /// var deltaProgressor = new DeltaProgressor&lt;ManualClock&gt;(progressable);
    /// foreach (var deltaTime in deltaProgressor)
    /// {
    ///     // フレーム間の経過時間に応じた処理
    ///     ApplyDelta(deltaTime);
    /// }
    /// </code>
    /// 
    /// アニメーションが完了すると MoveNext() は false を返し、列挙が終了する。
    /// Dispose() を呼び出してリソースを適切に解放すること。
    /// </remarks>
    public struct DeltaProgressor<TClock> : IEnumerator<float>
        where TClock : notnull, IClock
    {
        private Progressor<TClock> _progressor;
        private float _lastProgress;
        private float _currentDelta;
        private bool _isFirstCall;

        /// <summary>
        /// 前回の MoveNext() 呼び出しからの進行状況差分（0-1範囲）。
        /// </summary>
        /// <value>
        /// 前回の MoveNext() 呼び出し時点からの進行状況の差分。
        /// 初回の MoveNext() 呼び出し時は現在の進行状況。
        /// </value>
        /// <exception cref="InvalidOperationException">
        /// MoveNext() が一度も呼び出されていない、または最後の MoveNext() が false を返した場合。
        /// </exception>
        /// <remarks>
        /// この値は前回の進行状況と現在の進行状況の差分として計算される。
        /// Duration が 0 の場合は 1.0 を返す。
        /// </remarks>
        public readonly float Current => _currentDelta;

        /// <summary>
        /// 非ジェネリック版の現在値。
        /// </summary>
        /// <value>Current プロパティと同じ値をオブジェクト型で返す。</value>
        readonly object IEnumerator.Current => Current;

        /// <summary>
        /// 指定された Progressable に対する新しい DeltaProgressor を初期化する。
        /// </summary>
        /// <param name="progressable">進行状況差分を管理する対象の Progressable。</param>
        /// <remarks>
        /// 初期化時点では内部の Progressor も初期化される。
        /// 最初の MoveNext() 呼び出し時に初期状態が設定される。
        /// </remarks>
        public DeltaProgressor(Progressable<TClock> progressable)
        {
            _progressor = new(progressable);
            _lastProgress = 0f;
            _currentDelta = 0f;
            _isFirstCall = true;
        }

        /// <summary>
        /// DeltaProgressor によって使用されているリソースを解放する。
        /// </summary>
        /// <remarks>
        /// このメソッドを呼び出した後は、このインスタンスの他のメソッドを使用してはいけない。
        /// using ステートメントや foreach ループの終了時に自動的に呼び出される。
        /// </remarks>
        public void Dispose() => _progressor.Dispose();

        /// <summary>
        /// 次の進行状況差分に進む。
        /// </summary>
        /// <returns>
        /// アニメーションがまだ進行中の場合は true、完了した場合は false。
        /// </returns>
        /// <exception cref="ObjectDisposedException">
        /// この DeltaProgressor が既に破棄されている場合。
        /// </exception>
        /// <remarks>
        /// 内部の Progressor の MoveNext() を呼び出して進行状況を更新し、
        /// 前回からの差分を計算する。
        /// 
        /// このメソッドが false を返した後は、Current プロパティにアクセスすると
        /// InvalidOperationException が発生する。
        /// </remarks>
        public bool MoveNext()
        {
            if (!_progressor.MoveNext())
                return false;

            var currentProgress = _progressor.Current;

            if (_isFirstCall)
            {
                _currentDelta = currentProgress;
                _isFirstCall = false;
            }
            else
            {
                _currentDelta = currentProgress - _lastProgress;
            }

            _lastProgress = currentProgress;
            return true;
        }

        /// <summary>
        /// 未サポート。このメソッドは常に NotSupportedException を発生させる。
        /// 同じアニメーションを再実行したい場合は、新しい DeltaProgressor インスタンスを作成する。
        /// </summary>
        /// <exception cref="NotSupportedException">常に発生する。</exception>
        public void Reset() => _progressor.Reset();
    }
}

