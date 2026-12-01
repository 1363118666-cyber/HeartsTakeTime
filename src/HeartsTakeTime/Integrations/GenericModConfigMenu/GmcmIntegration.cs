using System;
using GenericModConfigMenu;
using HeartsTakeTime.Core.Config;
using StardewModdingAPI;

namespace HeartsTakeTime.Integrations.GenericModConfigMenu;

internal static class GmcmIntegration
{
    public const string ModId = "spacechase0.GenericModConfigMenu";

    public static bool TryRegister(
        Func<IGenericModConfigMenuApi?> getApi,
        IManifest manifest,
        ModConfig config,
        Action<ModConfig> saveConfig,
        Func<string, string> translate,
        Action<string, LogLevel> log)
    {
        try
        {
            IGenericModConfigMenuApi? api = getApi();
            if (api is null)
            {
                log(translate("gmcm.not_installed"), LogLevel.Trace);
                return false;
            }

            new GmcmConfigPage(
                api,
                manifest,
                config,
                saveConfig,
                translate,
                message => log(message, LogLevel.Warn)).Register();
            log(translate("gmcm.registered"), LogLevel.Trace);
            return true;
        }
        catch (Exception ex)
        {
            log(
                translate("gmcm.registration_failed").Replace("{{Error}}", ex.Message),
                LogLevel.Warn);
            return false;
        }
    }
}