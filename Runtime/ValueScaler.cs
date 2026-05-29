namespace Levolution.Clock.Progressable
{
    /// <summary>
    /// 0-1の進行状況を具体的な値にスケールするクラス。
    /// </summary>
    /// <typeparam name="T">スケール対象の型。</typeparam>
    /// <typeparam name="TLerp">線形補間を行う型。</typeparam>
    public readonly struct ValueScaler<T, TLerp>
        where TLerp : struct, ILerp<T>
    {
        private readonly T _startValue;
        private readonly T _endValue;
        private readonly TLerp _lerp;

        /// <summary>
        /// ValueScaler の新しいインスタンスを初期化する。
        /// </summary>
        /// <param name="startValue">開始値。</param>
        /// <param name="endValue">終了値。</param>
        /// <param name="lerp">線形補間を行うインスタンス。指定しない場合は default が使用される。</param>
        public ValueScaler(
            T startValue,
            T endValue,
            TLerp lerp = default)
        {
            _startValue = startValue;
            _endValue = endValue;
            _lerp = lerp;
        }

        /// <summary>
        /// 指定された進行状況（0-1）に対応する値を計算する。
        /// </summary>
        /// <param name="progress">進行状況（0-1）。</param>
        /// <returns>スケールされた値。</returns>
        public T Scale(float progress) => _lerp.Lerp(_startValue, _endValue, progress);
    }
}
