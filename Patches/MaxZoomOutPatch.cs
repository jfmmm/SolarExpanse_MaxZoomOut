using BepInEx.Logging;
using CameraControl;
using HarmonyLib;
using UnityEngine;

namespace MaxZoomOut.Patches
{
    internal static class Log
    {
        internal static ManualLogSource S = BepInEx.Logging.Logger.CreateLogSource("MaxZoomOut");
    }

    // Extends minMaxZoom.x to -415 (world-space cap = -415 000, engine multiplies by
    // 1000 internally) — just inside the point where geometry vanishes (~-642 868).
    // DontClampZoom bypasses the secondary ClampZoom() world-space check.
    [HarmonyPatch(typeof(MyCameraController), "Awake")]
    internal static class MaxZoomOutAwakePatch
    {
        [HarmonyPostfix]
        static void Postfix(MyCameraController __instance)
        {
            try
            {
                var t = Traverse.Create(__instance);
                Vector2 patched = t.Field("minMaxZoom").GetValue<Vector2>();
                patched.x = -415f;
                t.Field("minMaxZoom").SetValue(patched);
                __instance.DontClampZoom = true;
                Log.S.LogInfo("minMaxZoom.x → -415  DontClampZoom → true");
            }
            catch (System.Exception e)
            {
                Log.S.LogError($"Awake patch exception: {e}");
            }
        }
    }
}
