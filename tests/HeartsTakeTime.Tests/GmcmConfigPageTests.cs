using System;
using System.Collections.Generic;
using GenericModConfigMenu;
using HeartsTakeTime.Core.Config;
using HeartsTakeTime.Integrations.GenericModConfigMenu;
using HeartsTakeTime.Modules.FriendshipScaling;
using StardewModdingAPI;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class GmcmConfigPageTests
{
    [Fact]
    public void Register_exposes_every_confirmed_configuration_option()
    {
        var api = new FakeGmcmApi();
        var page = CreatePage(api, new ModConfig());

        page.Register();

        Assert.True(api.IsRegistered);
        Assert.Equal(
            new[]
            {
                "gmcm.option.enabled.name",
                "gmcm.option.multiplier_hearts_0_to_3.name",
                "gmcm.option.multiplier_heart_4.name",
                "gmcm.option.multiplier_heart_5.name",
                "gmcm.option.multiplier_heart_6.name",
                "gmcm.option.multiplier_heart_7.name",
                "gmcm.option.multiplier_heart_8.name",
                "gmcm.option.multiplier_heart_9.name",
                "gmcm.option.multiplier_heart_10.name",
                "gmcm.option.multiplier_heart_11.name",
                "gmcm.option.multiplier_heart_12.name",
                "gmcm.option.multiplier_heart_13.name",
                "gmcm.option.multiplier_heart_14_and_above.name",
                "gmcm.option.daily_decay.name",
                "gmcm.option.other_negative.name",
                "gmcm.option.minimum_positive_gain.name",
                "gmcm.option.minimum_negative_loss.name",
                "gmcm.option.debug_logging.name"
            },
            api.OptionNames);
        Assert.All(api.OptionTooltips, tooltip => Assert.False(string.IsNullOrWhiteSpace(tooltip)));
    }

    [Fact]
    public void Save_normalizes_and_persists_the_runtime_config_instance()
    {
        var config = new ModConfig
        {
            MultiplierHeart7 = 2f,
            MinimumPositiveGain = 0
        };
        var api = new FakeGmcmApi();
        ModConfig? savedConfig = null;
        var logs = new List<string>();
        var page = CreatePage(api, config, value => savedConfig = value, logs.Add);

        page.Register();
        api.Save!.Invoke();

        Assert.Same(config, savedConfig);
        Assert.Equal(1f, config.MultiplierHeart7);
        Assert.Equal(1, config.MinimumPositiveGain);
        Assert.NotEmpty(logs);
    }

    [Fact]
    public void Reset_mutates_the_existing_config_instance_used_by_the_runtime()
    {
        var config = new ModConfig
        {
            MultiplierHeart7 = 0.1f,
            Enabled = false,
            DebugLogging = true
        };
        var runtime = new FriendshipScalingRuntime(config);
        var api = new FakeGmcmApi();
        var page = CreatePage(api, config);

        page.Register();
        api.Reset!.Invoke();

        Assert.Equal(0.45f, config.MultiplierHeart7);
        Assert.True(config.Enabled);
        Assert.False(config.DebugLogging);
        Assert.Equal(9, runtime.Scale(1750, 20, "Abigail"));
    }

    [Fact]
    public void Optional_registration_keeps_config_json_flow_when_gmcm_is_absent()
    {
        var config = new ModConfig();
        var logs = new List<string>();

        var registered = GmcmIntegration.TryRegister(
            () => null,
            null!,
            config,
            _ => { },
            key => key,
            (message, _) => logs.Add(message));

        Assert.False(registered);
        Assert.Single(logs);
    }

    private static GmcmConfigPage CreatePage(
        FakeGmcmApi api,
        ModConfig config,
        Action<ModConfig>? saveConfig = null,
        Action<string>? log = null)
    {
        return new GmcmConfigPage(
            api,
            null!,
            config,
            saveConfig ?? (_ => { }),
            key => key,
            log ?? (_ => { }));
    }

    private sealed class FakeGmcmApi : IGenericModConfigMenuApi
    {
        public bool IsRegistered { get; private set; }

        public Action? Reset { get; private set; }

        public Action? Save { get; private set; }

        public List<string> OptionNames { get; } = new();

        public List<string> OptionTooltips { get; } = new();

        public void Register(
            IManifest mod,
            Action reset,
            Action save,
            bool titleScreenOnly = false)
        {
            this.IsRegistered = true;
            this.Reset = reset;
            this.Save = save;
        }

        public void AddSectionTitle(
            IManifest mod,
            Func<string> text,
            Func<string>? tooltip = null)
        {
            Assert.False(string.IsNullOrWhiteSpace(text()));
        }

        public void AddBoolOption(
            IManifest mod,
            Func<bool> getValue,
            Action<bool> setValue,
            Func<string> name,
            Func<string>? tooltip = null,
            string? fieldId = null)
        {
            this.RecordOption(name, tooltip);
        }

        public void AddNumberOption(
            IManifest mod,
            Func<int> getValue,
            Action<int> setValue,
            Func<string> name,
            Func<string>? tooltip = null,
            int? min = null,
            int? max = null,
            int? interval = null,
            Func<int, string>? formatValue = null,
            string? fieldId = null)
        {
            this.RecordOption(name, tooltip);
        }

        public void AddNumberOption(
            IManifest mod,
            Func<float> getValue,
            Action<float> setValue,
            Func<string> name,
            Func<string>? tooltip = null,
            float? min = null,
            float? max = null,
            float? interval = null,
            Func<float, string>? formatValue = null,
            string? fieldId = null)
        {
            this.RecordOption(name, tooltip);
        }

        private void RecordOption(Func<string> name, Func<string>? tooltip)
        {
            this.OptionNames.Add(name());
            this.OptionTooltips.Add(tooltip?.Invoke() ?? "");
        }
    }
}