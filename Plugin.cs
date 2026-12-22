using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using KnifeSprint.Patches;

namespace KnifeSprint
{
    [BepInPlugin("com.20fpsguy.knifesprint", "KnifeSprint", "2.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;
        public static ConfigEntry<float> SpeedMultiplier;

        public override void Load()
        {
            LogSource = Log;

            SpeedMultiplier = Config.Bind(
                "General",
                "Sprint Speed Multiplier",
                1.15f,
                new ConfigDescription(
                    "How much faster you sprint with a knife out.",
                    new AcceptableValueRange<float>(1.0f, 2.0f))
            );

            new ApplyMotionPatch().Enable();

            LogSource.LogInfo("KnifeSprint loaded.");
        }
    }
}
