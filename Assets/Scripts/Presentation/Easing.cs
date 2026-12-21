using UnityEngine;

namespace Line98.Presentation
{
    /// <summary>Easing curves. Input and output run from 0 to 1.</summary>
    public static class Easing
    {
        /// <summary>Overshoots slightly before it settles.</summary>
        public static float OutBack(float t)
        {
            const float overshoot = 1.70158f;
            float p = Mathf.Clamp01(t) - 1f;
            return 1f + (overshoot + 1f) * p * p * p + overshoot * p * p;
        }

        public static float OutCubic(float t)
        {
            float p = 1f - Mathf.Clamp01(t);
            return 1f - p * p * p;
        }

        /// <summary>Falls and bounces like a ball.</summary>
        public static float OutBounce(float t)
        {
            const float strength = 7.5625f;
            const float period = 2.75f;

            t = Mathf.Clamp01(t);
            if (t < 1f / period)
                return strength * t * t;

            if (t < 2f / period)
            {
                t -= 1.5f / period;
                return strength * t * t + 0.75f;
            }

            if (t < 2.5f / period)
            {
                t -= 2.25f / period;
                return strength * t * t + 0.9375f;
            }

            t -= 2.625f / period;
            return strength * t * t + 0.984375f;
        }
    }
}
