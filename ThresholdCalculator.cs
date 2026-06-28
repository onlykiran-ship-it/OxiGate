namespace Alprogcitra1.ML
{
    public static class ThresholdCalculator
    {
        public const int CriticalSpO2Threshold = 95;

        /// <summary>
        /// Evaluates if the current SpO2 value is below the critical threshold, indicating potential hypoxia.
        /// </summary>
        /// <param name="spO2">The current blood oxygen saturation percentage.</param>
        /// <returns>True if the SpO2 is critical (below 95%), false otherwise.</returns>
        public static bool IsCritical(int spO2)
        {
            return spO2 < CriticalSpO2Threshold;
        }
    }
}
