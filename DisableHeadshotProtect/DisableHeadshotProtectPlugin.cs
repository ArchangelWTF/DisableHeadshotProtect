using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace DisableHeadshotProtect;

[BepInPlugin(
    DisableHeadshotProtectCompileConstants.PLUGIN_GUID,
    DisableHeadshotProtectCompileConstants.PLUGIN_NAME,
    DisableHeadshotProtectCompileConstants.PLUGIN_VERSION
)]
[BepInIncompatibility("me.sol.sain")]
public class DisableHeadshotProtectPlugin : BaseUnityPlugin
{
    private PatchManager _patchManager;

    protected void Awake()
    {
        _patchManager = new(this, true);
        _patchManager.EnablePatches();
    }
}

/// <summary>
/// This patch was added because BSG added a method that checks if people are headshot within a certain distance for certain bots
/// And if so, will stop that damage entirely.
/// </summary>
public class ShouldApplyDamagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotOwner), nameof(BotOwner.ShouldApplyDamage));
    }

    [PatchTranspiler]
    public static IEnumerable<CodeInstruction> Transpile()
    {
        return [new CodeInstruction(OpCodes.Ldc_I4_1), new CodeInstruction(OpCodes.Ret)];
    }
}
