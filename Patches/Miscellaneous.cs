using System;

namespace US.Patches
{
    [HarmonyPatch(typeof(GorillaNot))]
    public class AntiCheat : MonoBehaviour
    {
        [HarmonyPatch("SendReport")]
        private static bool Prefix(string susReason, string susId, string susNick)
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoLogErrorCount : MonoBehaviour
    {
        [HarmonyPatch("LogErrorCount")]
        private static bool Prefix(string logString, string stackTrace, LogType type)
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoCloseInvalidRoom : MonoBehaviour
    {
        [HarmonyPatch("CloseInvalidRoom")]
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoCheckReports : MonoBehaviour
    {
        [HarmonyPatch("CheckReports")]
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoQuitDelay : MonoBehaviour
    {
        [HarmonyPatch("QuitDelay", MethodType.Enumerator)]
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoIncrementRPCCallLocal : MonoBehaviour
    {
        [HarmonyPatch("IncrementRPCCallLocal")]
        private static bool Prefix(PhotonMessageInfoWrapped infoWrapped, string rpcFunction)
        {
            // Debug.Log(info.Sender.NickName + " sent rpc: " + rpcFunction);
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoGetRPCCallTracker : MonoBehaviour
    {
        [HarmonyPatch("GetRPCCallTracker")]
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(GorillaNot))]
    public class NoIncrementRPCCall : MonoBehaviour
    {
        [HarmonyPatch("IncrementRPCCall")]
        private static bool Prefix(PhotonMessageInfo info, string callingMethod = "")
        {
            return false;
        }
    }

    // Thanks DrPerky
    [HarmonyPatch(typeof(VRRig))]
    public class NoIncrementRPC : MonoBehaviour
    {
        [HarmonyPatch("IncrementRPC")]
        private static bool Prefix(PhotonMessageInfoWrapped info, string sourceCall)
        {
            return false;
        }
    }
}
