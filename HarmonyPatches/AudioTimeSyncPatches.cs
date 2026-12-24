using HarmonyLib;
using System.Reflection;

namespace BSNightcore.HarmonyPatches
{
    public static class AudioTimeSyncHelper
    {
        private static FieldInfo _audioSourceField;

        static AudioTimeSyncHelper()
        {
            _audioSourceField = typeof(AudioTimeSyncController).GetField("_audioSource", BindingFlags.Instance | BindingFlags.NonPublic);
        }

        public static void RemovePitchCompensation(AudioTimeSyncController controller)
        {
            if (!PluginConfig.Instance.ModEnabled) return;
            if (_audioSourceField == null) return;

            var audioSource = _audioSourceField.GetValue(controller) as UnityEngine.AudioSource;
            if (audioSource != null)
            {
                audioSource.pitch = controller.timeScale;
            }
        }
    }

    [HarmonyPatch(typeof(AudioTimeSyncController), "StartSong")]
    public class AudioTimeSyncControllerStartPatch
    {
        static void Postfix(AudioTimeSyncController __instance)
        {
            AudioTimeSyncHelper.RemovePitchCompensation(__instance);
        }
    }

    // Applied dynamically: 1.40 has no timeScale setter, newer versions have SetTimeScale.
    public class AudioTimeSyncControllerTimeScalePatch
    {
        public static void Postfix(AudioTimeSyncController __instance)
        {
            AudioTimeSyncHelper.RemovePitchCompensation(__instance);
        }
    }
}
