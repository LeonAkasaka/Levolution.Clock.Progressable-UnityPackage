using System;

namespace Levolution.Clock.Progressable
{
    /// <summary>
    /// 線形補間を行うインターフェイス。
    /// </summary>
    /// <typeparam name="T">補間対象の型。</typeparam>
    public interface ILerp<T>
    {
        /// <summary>
        /// 指定された開始値と終了値の間で線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間された値。</returns>
        T Lerp(T start, T end, float t);
    }

    /// <summary>
    /// Func&lt;T, T, float, T&gt; デリゲートを ILerp&lt;T&gt; インターフェイスにアダプトする構造体。
    /// </summary>
    /// <typeparam name="T">補間対象の型。</typeparam>
    /// <remarks>
    /// 既存の関数やラムダ式を ILerp&lt;T&gt; として使用するためのアダプター。
    /// 例：
    /// <code>
    /// var lerp = new DelegateLerp&lt;float&gt;((start, end, t) => start + (end - start) * t);
    /// var result = lerp.Lerp(0f, 10f, 0.5f); // 5.0f
    /// 
    /// // 暗黙的変換の使用
    /// DelegateLerp&lt;float&gt; lerp2 = (start, end, t) => start + (end - start) * t;
    /// </code>
    /// </remarks>
    public readonly struct DelegateLerp<T> : ILerp<T>
    {
        private readonly Func<T, T, float, T> _lerpFunction;

        /// <summary>
        /// 指定したデリゲートを使用して DelegateLerp の新しいインスタンスを初期化する。
        /// </summary>
        /// <param name="lerpFunction">線形補間を行うデリゲート。</param>
        /// <exception cref="ArgumentNullException">lerpFunction が null の場合。</exception>
        public DelegateLerp(Func<T, T, float, T> lerpFunction)
        {
            _lerpFunction = lerpFunction ?? throw new ArgumentNullException(nameof(lerpFunction));
        }

        /// <summary>
        /// 指定された開始値と終了値の間で線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間された値。</returns>
        /// <exception cref="InvalidOperationException">デリゲートが設定されていない場合。</exception>
        public T Lerp(T start, T end, float t)
        {
            if (_lerpFunction == null)
                throw new InvalidOperationException("Lerp function is not set. Use constructor to initialize.");
            
            return _lerpFunction(start, end, t);
        }

        /// <summary>
        /// Func&lt;T, T, float, T&gt; から DelegateLerp&lt;T&gt; への暗黙的変換を提供する。
        /// </summary>
        /// <param name="lerpFunction">変換するデリゲート。</param>
        /// <returns>デリゲートをラップした DelegateLerp&lt;T&gt; インスタンス。</returns>
        public static implicit operator DelegateLerp<T>(Func<T, T, float, T> lerpFunction)
            => new(lerpFunction);
    }
}

