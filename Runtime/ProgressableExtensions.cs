using Levolution.Clock;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Levolution.Clock.Progressable
{
    public static partial class ProgressableExtensions
    {
        /// <summary>
        /// 指定したクロックから新しい Progressable を開始する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <param name="clock">クロック。</param>
        /// <param name="duration">アニメーションの継続時間（秒）。</param>
        /// <returns>新しい Progressable インスタンス。</returns>
        public static Progressable<TClock> Begin<TClock>(this TClock clock, float duration)
            where TClock : notnull, IClock
            => new(duration, clock);

        /// <summary>
        /// 指定したクロックから新しい Progressable を開始する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <param name="clock">クロック。</param>
        /// <param name="duration">アニメーションの継続時間。</param>
        /// <returns>新しい Progressable インスタンス。</returns>
        public static Progressable<TClock> Begin<TClock>(this TClock clock, TimeSpan duration)
            where TClock : notnull, IClock
            => new((float)duration.TotalSeconds, clock);

        /// <summary>
        /// 指定した時間だけ非同期で待機する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <param name="clock">クロック。</param>
        /// <param name="duration">待機時間（秒）。</param>
        /// <param name="cancellationToken">キャンセレーショントークン。</param>
        /// <returns>待機を表す非同期タスク。</returns>
        /// <exception cref="OperationCanceledException">
        /// 待機中にキャンセレーションが要求された場合。
        /// </exception>
        /// <remarks>
        /// 指定したクロックを使用して正確な時間経過を測定します。
        /// duration が 0 以下の場合は即座に完了します。
        /// </remarks>
        public static async ValueTask WaitAsync<TClock>(this TClock clock, float duration, CancellationToken cancellationToken = default)
            where TClock : notnull, IClock
        {
            if (duration <= 0) { return; }

            var progressable = clock.Begin(duration);
            foreach (var _ in progressable)
            {
                cancellationToken.ThrowIfCancellationRequested();
                // 進行状況を待つ
                await Task.Yield();
            }
        }

        /// <summary>
        /// 指定した時間だけ非同期で待機する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <param name="clock">クロック。</param>
        /// <param name="duration">待機時間。</param>
        /// <param name="cancellationToken">キャンセレーショントークン。</param>
        /// <returns>待機を表す非同期タスク。</returns>
        /// <exception cref="OperationCanceledException">
        /// 待機中にキャンセレーションが要求された場合。
        /// </exception>
        /// <remarks>
        /// 指定したクロックを使用して正確な時間経過を測定します。
        /// duration が 0 以下の場合は即座に完了します。
        /// </remarks>
        public static async ValueTask WaitAsync<TClock>(this TClock clock, TimeSpan duration, CancellationToken cancellationToken = default)
            where TClock : notnull, IClock
            => await clock.WaitAsync((float)duration.TotalSeconds, cancellationToken);

        /// <summary>
        /// 指定した値の範囲でアニメーションを作成する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <typeparam name="T">アニメーション対象の値の型。</typeparam>
        /// <typeparam name="TLerp">線形補間を行う型。</typeparam>
        /// <param name="progressable">基となる Progressable。</param>
        /// <param name="from">開始値。</param>
        /// <param name="to">終了値。</param>
        /// <param name="lerp">線形補間を行うインスタンス。</param>
        /// <returns>値がスケールされた Progressable インスタンス。</returns>
        public static Progressable<TClock, T, TLerp> From<TClock, T, TLerp>(
            this Progressable<TClock> progressable,
            T from,
            T to,
            TLerp lerp)
            where TClock : notnull, IClock
            where TLerp : struct, ILerp<T>
            => new(progressable.Duration, progressable.Clock, new ValueScaler<T, TLerp>(from, to, lerp));

        /// <summary>
        /// 指定した値の範囲でアニメーションを作成する。開始値は型のデフォルト値を使用する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <typeparam name="T">アニメーション対象の値の型。</typeparam>
        /// <typeparam name="TLerp">線形補間を行う型。</typeparam>
        /// <param name="progressable">基となる Progressable。</param>
        /// <param name="to">終了値。</param>
        /// <param name="lerp">線形補間を行うインスタンス。</param>
        /// <returns>値がスケールされた Progressable インスタンス。</returns>
        public static Progressable<TClock, T, TLerp> To<TClock, T, TLerp>(
            this Progressable<TClock> progressable,
            T to,
            TLerp lerp)
            where TClock : notnull, IClock
            where TLerp : struct, ILerp<T>
            => progressable.From(default, to, lerp);

        /// <summary>
        /// 経過時間差分を提供する DeltaProgressable を作成する。
        /// </summary>
        /// <typeparam name="TClock">クロックの型。</typeparam>
        /// <param name="progressable">基となる Progressable。</param>
        /// <returns>経過時間差分を提供する DeltaProgressable インスタンス。</returns>
        /// <remarks>
        /// 返される DeltaProgressable は foreach 文で使用できる。
        /// </remarks>
        public static DeltaProgressable<TClock> AsDelta<TClock>(
            this Progressable<TClock> progressable)
            where TClock : notnull, IClock
            => new(progressable);
    }
}


