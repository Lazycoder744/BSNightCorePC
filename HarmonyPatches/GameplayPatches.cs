using HarmonyLib;
using System.Reflection;

namespace BSNightcore.HarmonyPatches
{
    [HarmonyPatch(typeof(GameplayCoreInstaller), "InstallBindings")]
    public class GameplayCoreInstallerPatch
    {
        private static FieldInfo _audioManagerField;

        static GameplayCoreInstallerPatch()
        {
            _audioManagerField = typeof(GameplayCoreInstaller).GetField("_audioManager", BindingFlags.Instance | BindingFlags.NonPublic);
        }

        static void Postfix(GameplayCoreInstaller __instance)
        {
            if (!PluginConfig.Instance.ModEnabled) return;

            var audioManager = _audioManagerField?.GetValue(__instance);
            if (audioManager != null)
            {
                AudioManagerHolder.SetProperty(audioManager, "musicPitch", 1f);
                DynamicPatches.EnsureAudioManagerPatched(audioManager.GetType());
            }
        }
    }

    [HarmonyPatch(typeof(SettingsApplicatorSO), "ApplyGameSettings")]
    public class SettingsApplicatorPatch
    {
        private static FieldInfo _audioManagerField;

        static SettingsApplicatorPatch()
        {
            _audioManagerField = typeof(SettingsApplicatorSO).GetField("_audioManager", BindingFlags.Instance | BindingFlags.NonPublic);
        }

        static void Postfix(SettingsApplicatorSO __instance)
        {
            var audioManager = _audioManagerField?.GetValue(__instance);
            if (audioManager != null)
            {
                AudioManagerHolder.Instance = audioManager;
                DynamicPatches.EnsureAudioManagerPatched(audioManager.GetType());
            }
        }
    }

    public static class AudioManagerPitchPatch
    {
        public static bool Prefix(ref float value)
        {
            if (!PluginConfig.Instance.ModEnabled) return true;
            value = 1f;
            return true;
        }
    }
}
