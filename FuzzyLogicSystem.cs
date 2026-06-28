using System;

namespace Alprogcitra1.ML
{
    public class FuzzyLogicSystem
    {
        // =====================================================================
        // MEMBERSHIP FUNCTIONS FOR SpO2 (Saturasi Oksigen)
        // =====================================================================
        
        public static double GetSpO2LowMembership(double x)
        {
            if (x <= 90) return 1.0;
            if (x >= 95) return 0.0;
            return (95.0 - x) / 5.0; // Linear decrease between 90 and 95
        }

        public static double GetSpO2NormalMembership(double x)
        {
            if (x <= 90) return 0.0;
            if (x >= 95) return 1.0;
            return (x - 90.0) / 5.0; // Linear increase between 90 and 95
        }

        // =====================================================================
        // MEMBERSHIP FUNCTIONS FOR BPM (Detak Jantung)
        // =====================================================================

        public static double GetBpmSlowMembership(double x)
        {
            if (x <= 55) return 1.0;
            if (x >= 65) return 0.0;
            return (65.0 - x) / 10.0; // Linear decrease between 55 and 65
        }

        public static double GetBpmNormalMembership(double x)
        {
            if (x <= 55 || x >= 105) return 0.0;
            if (x >= 70 && x <= 90) return 1.0;
            if (x > 55 && x < 70) return (x - 55.0) / 15.0; // Linear increase
            return (105.0 - x) / 15.0; // Linear decrease (90 < x < 105)
        }

        public static double GetBpmFastMembership(double x)
        {
            if (x <= 90) return 0.0;
            if (x >= 105) return 1.0;
            return (x - 90.0) / 15.0; // Linear increase between 90 and 105
        }

        // =====================================================================
        // FUZZY INFERENCE ENGINE (Sugeno Style)
        // =====================================================================

        /// <summary>
        /// Calculates the Respiratory Health Index (0-100%) based on SpO2 and BPM.
        /// </summary>
        public double CalculateRespiratoryHealthIndex(double spO2, double bpm)
        {
            // 1. Fuzzification
            double spO2Low = GetSpO2LowMembership(spO2);
            double spO2Normal = GetSpO2NormalMembership(spO2);

            double bpmSlow = GetBpmSlowMembership(bpm);
            double bpmNormal = GetBpmNormalMembership(bpm);
            double bpmFast = GetBpmFastMembership(bpm);

            // 2. Rule Evaluation (6 Rules, using MIN operator for AND)
            // Rule 1: IF SpO2 is Normal AND BPM is Normal -> Health is High (Singleton: 95)
            double w1 = Math.Min(spO2Normal, bpmNormal);
            double z1 = 95.0;

            // Rule 2: IF SpO2 is Normal AND BPM is Fast -> Health is Medium-High (Singleton: 65)
            double w2 = Math.Min(spO2Normal, bpmFast);
            double z2 = 65.0;

            // Rule 3: IF SpO2 is Normal AND BPM is Slow -> Health is Medium (Singleton: 60)
            double w3 = Math.Min(spO2Normal, bpmSlow);
            double z3 = 60.0;

            // Rule 4: IF SpO2 is Low AND BPM is Normal -> Health is Medium-Low (Singleton: 45)
            double w4 = Math.Min(spO2Low, bpmNormal);
            double z4 = 45.0;

            // Rule 5: IF SpO2 is Low AND BPM is Fast -> Health is Critical (Singleton: 20)
            double w5 = Math.Min(spO2Low, bpmFast);
            double z5 = 20.0;

            // Rule 6: IF SpO2 is Low AND BPM is Slow -> Health is Critical (Singleton: 15)
            double w6 = Math.Min(spO2Low, bpmSlow);
            double z6 = 15.0;

            // 3. Defuzzification (Weighted Average)
            double sumWeights = w1 + w2 + w3 + w4 + w5 + w6;
            double sumOutputs = (w1 * z1) + (w2 * z2) + (w3 * z3) + (w4 * z4) + (w5 * z5) + (w6 * z6);

            if (sumWeights == 0.0)
            {
                // Fallback default
                return 50.0;
            }

            double result = sumOutputs / sumWeights;
            return Math.Round(result, 2);
        }
    }
}
