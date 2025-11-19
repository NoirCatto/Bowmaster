using System;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using BepInEx;
using BepInEx.Logging;
using SlugBase;

#pragma warning disable CS0618

[module: UnverifiableCode]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

namespace Bowmaster;

[BepInPlugin(Const.MOD_ID, "Bowmaster", Const.MOD_VERSION)]
[BepInDependency("slime-cubed.slugbase")]
public partial class Bowmaster : BaseUnityPlugin
{
    public static BowmasterOptions ModOptions;
    public static ManualLogSource LogSource;

    public Bowmaster()
    {
        try
        {
            LogSource = Logger;
            ModOptions = new BowmasterOptions();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }
    }
    
    private void OnEnable()
    {
        On.RainWorld.OnModsInit += RainWorldOnOnModsInit;
        On.RainWorld.PostModsInit += RainWorldOnPostModsInit;
    }

    private bool _isInit;
    private void RainWorldOnOnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        if (_isInit) return;
        try
        {
            _isInit = true;
            Hooks.Apply();
            MachineConnector.SetRegisteredOI("NoirCatto.Bowmaster", ModOptions);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }
    }

    private bool _isPostInit;
    private void RainWorldOnPostModsInit(On.RainWorld.orig_PostModsInit orig, RainWorld self)
    {
        orig(self);
        if (_isPostInit) return;

        try
        {
            _isPostInit = true;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }
    }
}
