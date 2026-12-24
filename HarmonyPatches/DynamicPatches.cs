using HarmonyLib;
using System;

namespace BSNightcore.HarmonyPatches
{
    internal static class DynamicPatches
    {
        private static Harmony _harmony;
        private static bool _audioManagerPatched;

        public static void Apply(Harmony harmony)
        {
            _harmony = harmony;

            var timeScalePatch = new HarmonyMethod(typeof(AudioTimeSyncControllerTimeScalePatch), nameof(AudioTimeSyncControllerTimeScalePatch.Postfix));
            var setTimeScale = AccessTools.Method(typeof(AudioTimeSyncController), "SetTimeScale", new[] { typeof(float) });
            var timeScaleSetter = AccessTools.Method(typeof(AudioTimeSyncController), "set_timeScale");
            if (setTimeScale != null)
            {
                TryPatch(setTimeScale, null, timeScalePatch, "AudioTimeSyncController.SetTimeScale");
            }
            else if (timeScaleSetter != null)
            {
                TryPatch(timeScaleSetter, null, timeScalePatch, "AudioTimeSyncController.set_timeScale");
            }

            var audioManagerType = AccessTools.TypeByName("AudioManagerSO") ?? AccessTools.TypeByName("AudioManager");
            if (audioManagerType != null)
            {
                EnsureAudioManagerPatched(audioManagerType);
            }
        }

        public static void EnsureAudioManagerPatched(Type audioManagerType)
        {
            if (_audioManagerPatched || _harmony == null || audioManagerType == null) return;

            var setter = AccessTools.PropertySetter(audioManagerType, "musicPitch") ?? AccessTools.Method(audioManagerType, "set_musicPitch");
            if (TryPatch(setter, new HarmonyMethod(typeof(AudioManagerPitchPatch), nameof(AudioManagerPitchPatch.Prefix)), null, audioManagerType.Name + ".set_musicPitch"))
            {
                _audioManagerPatched = true;
            }
        }

        private static bool TryPatch(System.Reflection.MethodBase target, HarmonyMethod prefix, HarmonyMethod postfix, string name)
        {
            if (target == null)
            {
                Plugin.Log?.Warn("BSNightcore: patch target not found: " + name);
                return false;
            }

            try
            {
                _harmony.Patch(target, prefix: prefix, postfix: postfix);
                return true;
            }
            catch (Exception ex)
            {
                Plugin.Log?.Warn("BSNightcore: failed to patch " + name + ": " + ex.Message);
                return false;
            }
        }
    }
}
