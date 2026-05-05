using BepInEx;
using HarmonyLib;

namespace MaxZoomOut
{
    [BepInPlugin("com.mod.solarexpanse.maxzoomout", "MaxZoomOut", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            new Harmony("com.mod.solarexpanse.maxzoomout").PatchAll();
            Logger.LogInfo("MaxZoomOut loaded");
        }
    }
}
