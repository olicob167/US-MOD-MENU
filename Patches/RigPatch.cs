using HarmonyLib;
using UnityEngine;

namespace US.Patches
{
    [HarmonyPatch(typeof(VRRig), "OnDisable")]
    public class GhostPatch : MonoBehaviour
    {
        public static bool Prefix(VRRig __instance) =>
            __instance != VRRig.LocalRig;
    }
}
