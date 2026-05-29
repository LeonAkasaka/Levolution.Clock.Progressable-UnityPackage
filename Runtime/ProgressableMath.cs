namespace Levolution.Clock.Progressable
{
    internal static class ProgressableMath
    {
        public static float Clamp01(float value)
            => value < 0f ? 0f : value > 1f ? 1f : value;
    }
}
