using System;

namespace Levolution.Clock.Progressable
{
    /// <summary>
    /// float型の線形補間を行う構造体。
    /// </summary>
    public readonly struct FloatLerp : ILerp<float>
    {
        /// <summary>
        /// float値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたfloat値。</returns>
        public float Lerp(float start, float end, float t) => start + (end - start) * t;
    }

    /// <summary>
    /// double型の線形補間を行う構造体。
    /// </summary>
    public readonly struct DoubleLerp : ILerp<double>
    {
        /// <summary>
        /// double値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたdouble値。</returns>
        public double Lerp(double start, double end, float t) => start + (end - start) * t;
    }

    /// <summary>
    /// int型の線形補間を行う構造体。
    /// </summary>
    public readonly struct IntLerp : ILerp<int>
    {
        /// <summary>
        /// int値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたint値。</returns>
        public int Lerp(int start, int end, float t) => (int)(start + (end - start) * t);
    }

    /// <summary>
    /// long型の線形補間を行う構造体。
    /// </summary>
    public readonly struct LongLerp : ILerp<long>
    {
        /// <summary>
        /// long値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたlong値。</returns>
        public long Lerp(long start, long end, float t) => (long)(start + (end - start) * t);
    }

    /// <summary>
    /// decimal型の線形補間を行う構造体。
    /// </summary>
    public readonly struct DecimalLerp : ILerp<decimal>
    {
        /// <summary>
        /// decimal値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたdecimal値。</returns>
        public decimal Lerp(decimal start, decimal end, float t) => start + (end - start) * (decimal)t;
    }

    /// <summary>
    /// byte型の線形補間を行う構造体。
    /// </summary>
    public readonly struct ByteLerp : ILerp<byte>
    {
        /// <summary>
        /// byte値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたbyte値。</returns>
        public byte Lerp(byte start, byte end, float t) => (byte)(start + (end - start) * t);
    }

    /// <summary>
    /// short型の線形補間を行う構造体。
    /// </summary>
    public readonly struct ShortLerp : ILerp<short>
    {
        /// <summary>
        /// short値間の線形補間を行う。
        /// </summary>
        /// <param name="start">開始値。</param>
        /// <param name="end">終了値。</param>
        /// <param name="t">補間パラメータ（0-1）。</param>
        /// <returns>補間されたshort値。</returns>
        public short Lerp(short start, short end, float t) => (short)(start + (end - start) * t);
    }
}

