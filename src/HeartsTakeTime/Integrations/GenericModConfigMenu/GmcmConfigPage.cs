using System;
using System.Collections.Generic;
using GenericModConfigMenu;
using HeartsTakeTime.Core.Config;
using StardewModdingAPI;

namespace HeartsTakeTime.Integrations.GenericModConfigMenu;

internal sealed class GmcmConfigPage
{
    private const float MinimumMultiplier = 0.01f;
    private const float MaximumMultiplier = 1f;
    private const float MultiplierInterval = 0.01f;

    private readonly IGenericModConfigMenuApi api;
    private readonly IManifest manifest;
    private readonly ModConfig config;
    private readonly Action<ModConfig> saveConfig;
    private readonly Func<string, string> translate;
    private readonly Action<string> log;

    public GmcmConfigPage(
        IGenericModConfigMenuApi api,
        IManifest manifest,
        ModConfig config,
        Action<ModConfig> saveConfig,
        Func<string, string> translate,
        Action<string> log)
    {
        this.api = api;
        this.manifest = manifest;
        this.config = config;
        this.saveConfig = saveConfig;
        this.translate = translate;
        this.log = log;
    }

    public void Register()
    {
        this.api.Register(this.manifest, this.Reset, this.Save);

        this.api.AddSectionTitle(this.manifest, this.Text("gmcm.section.general"));
        this.api.AddBoolOption(
            this.manifest,
            () => this.config.Enabled,
            value => this.config.Enabled = value,
            this.Name("enabled"),
            this.Tooltip("enabled"),
            fieldId: "enabled");

        this.api.AddSectionTitle(this.manifest, this.Text("gmcm.section.heart_growth"));
        this.AddMultiplier(
            "multiplier_hearts_0_to_3",
            () => this.config.MultiplierHearts0To3,
            value => this.config.MultiplierHearts0To3 = value);
        this.AddMultiplier(
            "multiplier_heart_4",
            () => this.config.MultiplierHeart4,
            value => this.config.MultiplierHeart4 = value);
        this.AddMultiplier(
            "multiplier_heart_5",
            () => this.config.MultiplierHeart5,
            value => this.config.MultiplierHeart5 = value);
        this.AddMultiplier(
            "multiplier_heart_6",
            () => this.config.MultiplierHeart6,
            value => this.config.MultiplierHeart6 = value);
        this.AddMultiplier(
            "multiplier_heart_7",
            () => this.config.MultiplierHeart7,
            value => this.config.MultiplierHeart7 = value);
        this.AddMultiplier(
            "multiplier_heart_8",
            () => this.config.MultiplierHeart8,
            value => this.config.MultiplierHeart8 = value);
        this.AddMultiplier(
            "multiplier_heart_9",
            () => this.config.MultiplierHeart9,
            value => this.config.MultiplierHeart9 = value);
        this.AddMultiplier(
            "multiplier_heart_10",
            () => this.config.MultiplierHeart10,
            value => this.config.MultiplierHeart10 = value);
        this.AddMultiplier(
            "multiplier_heart_11",
            () => this.config.MultiplierHeart11,
            value => this.config.MultiplierHeart11 = value);
        this.AddMultiplier(
            "multiplier_heart_12",
            () => this.config.MultiplierHeart12,
            value => this.config.MultiplierHeart12 = value);
        this.AddMultiplier(
            "multiplier_heart_13",
            () => this.config.MultiplierHeart13,
            value => this.config.MultiplierHeart13 = value);
        this.AddMultiplier(
            "multiplier_heart_14_and_above",
            () => this.config.MultiplierHeart14AndAbove,
            value => this.config.MultiplierHeart14AndAbove = value);

        this.api.AddSectionTitle(this.manifest, this.Text("gmcm.section.negative_changes"));
        this.AddMultiplier(
            "daily_decay",
            () => this.config.DailyDecayMultiplier,
            value => this.config.DailyDecayMultiplier = value);
        this.AddMultiplier(
            "other_negative",
            () => this.config.OtherNegativeMultiplier,
            value => this.config.OtherNegativeMultiplier = value);

        this.api.AddSectionTitle(this.manifest, this.Text("gmcm.section.advanced"));
        this.api.AddNumberOption(
            this.manifest,
            () => this.config.MinimumPositiveGain,
            value => this.config.MinimumPositiveGain = value,
            this.Name("minimum_positive_gain"),
            this.Tooltip("minimum_positive_gain"),
            min: 1,
            interval: 1,
            formatValue: value => value.ToString(),
            fieldId: "minimum_positive_gain");
        this.api.AddNumberOption(
            this.manifest,
            () => this.config.MinimumNegativeLoss,
            value => this.config.MinimumNegativeLoss = value,
            this.Name("minimum_negative_loss"),
            this.Tooltip("minimum_negative_loss"),
            min: 1,
            interval: 1,
            formatValue: value => value.ToString(),
            fieldId: "minimum_negative_loss");
        this.api.AddBoolOption(
            this.manifest,
            () => this.config.DebugLogging,
            value => this.config.DebugLogging = value,
            this.Name("debug_logging"),
            this.Tooltip("debug_logging"),
            fieldId: "debug_logging");
    }

    private void AddMultiplier(
        string fieldId,
        Func<float> getValue,
        Action<float> setValue)
    {
        this.api.AddNumberOption(
            this.manifest,
            getValue,
            setValue,
            this.Name(fieldId),
            this.Tooltip(fieldId),
            min: MinimumMultiplier,
            max: MaximumMultiplier,
            interval: MultiplierInterval,
            formatValue: value => $"{value:0.##}x",
            fieldId: fieldId);
    }

    private void Reset()
    {
        CopyConfig(new ModConfig(), this.config);
    }

    private void Save()
    {
        IReadOnlyList<string> warnings = ModConfigNormalizer.Normalize(this.config);
        foreach (var warning in warnings)
            this.log(warning);

        this.saveConfig(this.config);
    }

    private Func<string> Text(string key) => () => this.translate(key);

    private Func<string> Name(string fieldKey) => this.Text($"gmcm.option.{fieldKey}.name");

    private Func<string> Tooltip(string fieldKey) => this.Text($"gmcm.option.{fieldKey}.tooltip");

    private static void CopyConfig(ModConfig source, ModConfig target)
    {
        target.Enabled = source.Enabled;
        target.MultiplierHearts0To3 = source.MultiplierHearts0To3;
        target.MultiplierHeart4 = source.MultiplierHeart4;
        target.MultiplierHeart5 = source.MultiplierHeart5;
        target.MultiplierHeart6 = source.MultiplierHeart6;
        target.MultiplierHeart7 = source.MultiplierHeart7;
        target.MultiplierHeart8 = source.MultiplierHeart8;
        target.MultiplierHeart9 = source.MultiplierHeart9;
        target.MultiplierHeart10 = source.MultiplierHeart10;
        target.MultiplierHeart11 = source.MultiplierHeart11;
        target.MultiplierHeart12 = source.MultiplierHeart12;
        target.MultiplierHeart13 = source.MultiplierHeart13;
        target.MultiplierHeart14AndAbove = source.MultiplierHeart14AndAbove;
        target.DailyDecayMultiplier = source.DailyDecayMultiplier;
        target.OtherNegativeMultiplier = source.OtherNegativeMultiplier;
        target.MinimumPositiveGain = source.MinimumPositiveGain;
        target.MinimumNegativeLoss = source.MinimumNegativeLoss;
        target.DebugLogging = source.DebugLogging;
    }
}