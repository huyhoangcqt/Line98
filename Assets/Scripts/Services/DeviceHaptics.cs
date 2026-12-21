using Line98.Presentation;
using UnityEngine;

namespace Line98.Services
{
    /// <summary>
    /// Short vibration on Android phones. Does nothing in the Editor and on other platforms,
    /// where Unity offers only a long, strong vibration.
    /// </summary>
    public sealed class DeviceHaptics : IHaptics
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private const long LightMilliseconds = 35L;

        public void PlayLight()
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                {
                    vibrator.Call("vibrate", LightMilliseconds);
                }
            }
            catch (AndroidJavaException)
            {
                // This reference also makes Unity add the VIBRATE permission to the manifest.
                Handheld.Vibrate();
            }
        }
#else
        public void PlayLight()
        {
        }
#endif
    }
}
