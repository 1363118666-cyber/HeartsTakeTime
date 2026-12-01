using GenericModConfigMenu;
using HeartsTakeTime.Core.Config;
using HeartsTakeTime.Integrations.Game;
using HeartsTakeTime.Integrations.GenericModConfigMenu;
using HeartsTakeTime.Modules.FriendshipScaling;
using StardewModdingAPI;

namespace HeartsTakeTime;

public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        ModConfig config = helper.ReadConfig<ModConfig>();
        var configWarnings = ModConfigNormalizer.Normalize(config);
        if (configWarnings.Count > 0)
        {
            foreach (var warning in configWarnings)
                this.Monitor.Log(warning, LogLevel.Warn);

            helper.WriteConfig(config);
        }

        var friendshipScaling = new FriendshipScalingModule(config, this.Monitor);
        FriendshipScalingPatches.Apply(
            this.ModManifest.UniqueID,
            friendshipScaling.Runtime,
            this.Monitor);

        helper.Events.GameLoop.GameLaunched += (_, _) =>
        {
            GmcmIntegration.TryRegister(
                () => helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(GmcmIntegration.ModId),
                this.ModManifest,
                config,
                savedConfig => helper.WriteConfig(savedConfig),
                key => helper.Translation.Get(key).ToString(),
                (message, level) => this.Monitor.Log(message, level));
        };

        this.Monitor.Log(
            helper.Translation.Get(
                "mod.loaded",
                new
                {
                    ModName = this.ModManifest.Name,
                    Version = this.ModManifest.Version
                }),
            LogLevel.Info);

        if (config.DebugLogging)
            this.Monitor.Log(helper.Translation.Get("mod.debug_enabled"), LogLevel.Info);
    }
}