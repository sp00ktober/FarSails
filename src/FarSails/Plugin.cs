using BepInEx;
using HarmonyLib;
using ShaderLoader;

namespace FarSails;

// Shows solar sails from afar on a Mac: registers the edited sail shader and puts it on every swarm's material.
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency(ShaderLoader.Plugin.Guid)]
public sealed class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        if (!Host.IsMac())
        {
            Logger.LogInfo("Not under Wine on a Mac: nothing to fix.");
            return;
        }
        Shaders.Add(SailEdits.Set());
        Harmony.CreateAndPatchAll(typeof(Plugin), MyPluginInfo.PLUGIN_GUID);
    }

    // Init makes the swarm's material. Without a built shader the game's stays; the loader logs why.
    [HarmonyPostfix, HarmonyPatch(typeof(DysonSwarm), nameof(DysonSwarm.Init))]
    private static void UseEditedShader(DysonSwarm __instance)
    {
        var edited = Shaders.Built(SailEdits.Shader);
        if (edited != null)
            __instance.sailFarMaterial.shader = edited;
    }
}
