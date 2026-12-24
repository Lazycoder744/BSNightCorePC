using System;
using System.Reflection;

namespace BSNightcore
{
    public static class AudioManagerHolder
    {
        public static object Instance { get; set; }

        public static void SetMusicSpeed(float value)
        {
            SetProperty(Instance, "musicSpeed", value);
        }

        public static void SetMusicPitch(float value)
        {
            SetProperty(Instance, "musicPitch", value);
        }

        // AudioManagerSO was renamed to AudioManager and moved assemblies in newer Beat Saber versions.
        public static void SetProperty(object manager, string propertyName, float value)
        {
            if (manager == null) return;
            var property = manager.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            property?.SetValue(manager, value);
        }
    }
}
