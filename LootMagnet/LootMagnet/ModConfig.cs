
using Localize;
using LootMagnet.Utils;
using System.Collections.Generic;
using System.Linq;

namespace LootMagnet
{

    public enum Rep
    {
        LOATHED,
        HATED,
        DISLIKED,
        INDIFFERENT,
        LIKED,
        FRIENDLY,
        HONORED,
        ALLIED
    }
    public enum FullUnitComponentRollupType
    {
        None, AvgCost, UpToThreshold, UpToThresholdSame, FlatModifier, Zero
    }

    public class RepCfg
    {
        public Rep Reputation = Rep.INDIFFERENT;
        public float RollupMultiComponent = 0f;
        public float RollupMultiMech = 0f;
        public float HoldbackTrigger = 0f;
        public float HoldbackValueCapMulti = 0f;
        public float RollupFullUnitComponent = 0f;
        public float RollupFullUnitMech = 0f;
        public int RollupFullUnitMaxComponents = 0;
    }

    public class HoldbackCfg
    {

        public bool Enabled = true;

        public int[] MechParts = [1, 6];

        public int[] ReputationRange = [2, 6];

        public int[] DisputePicks = [1, 6];

        // The base % success rate for a dispute
        public float DisputeSuccessBase = 50.0f;

        // How much your MRB rating (from 0-5) impacts your dispute success
        public float DisputeMRBSuccessFactor = 10.0f;

        // The factor that randomly modifies your success
        public float DisputeSuccessRandomBound = 0.2f;

        // How much of a fee you have to pay to dispute a contract
        public float DisputeMRBFeeFactor = -0.1f;

    }

    public class ModConfig
    {

        // If true, many logs will be printed

        public bool DeveloperMode = false;

        // The values used to define the base amounts for rollup
        public float[] RollupMRBValue = [40000f, 60000f, 90000f, 130000f, 180000f, 240000f];

        public List<string> RollupBlacklist = [];
        public List<string> RollupBlacklistTags = [];

        public int CompensationMaxRollupQuantity = 10;

        public List<RepCfg> Reputation = [];

        public HoldbackCfg Holdback = new();

        public FullUnitComponentRollupType RollupComponentsInsideMechStrategy = FullUnitComponentRollupType.UpToThreshold;
        public bool RollupPartsInsideMechUsePartCost = false;
        public bool RollupPartsInsideMechUseRestStructure = true;
        public Dictionary<int, int> FullUnitChassisTonnageMod = new() {
            { 35, 0 }, 
            { 55, 2 }, 
            { 75, 4 }, 
            { 100, 6 }, 
            { 101, 8 }
        };
        public void InitDefaultReputation()
        {
            if (Reputation.Count == 0)
            {
                Reputation = [
                    new RepCfg{ Reputation = Rep.LOATHED, RollupMultiComponent = 0f, RollupMultiMech = 0f, HoldbackTrigger = 60f, HoldbackValueCapMulti = 0.2f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.HATED, RollupMultiComponent = 0f, RollupMultiMech = 0f, HoldbackTrigger = 48f, HoldbackValueCapMulti = 0.3f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.DISLIKED, RollupMultiComponent = 0f, RollupMultiMech = 0f, HoldbackTrigger = 32f, HoldbackValueCapMulti = 0.4f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.INDIFFERENT, RollupMultiComponent = 1f, RollupMultiMech = 0f, HoldbackTrigger = 16f, HoldbackValueCapMulti = 0.6f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.LIKED, RollupMultiComponent = 5f, RollupMultiMech = 0f, HoldbackTrigger = 8f, HoldbackValueCapMulti = 0.8f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.FRIENDLY, RollupMultiComponent = 9f, RollupMultiMech = 20f, HoldbackTrigger = 4f, HoldbackValueCapMulti = 1f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.HONORED, RollupMultiComponent = 13f, RollupMultiMech = 30f, HoldbackTrigger = 2f, HoldbackValueCapMulti = 1.25f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                    new RepCfg{ Reputation = Rep.ALLIED, RollupMultiComponent = 21f, RollupMultiMech = 180f, HoldbackTrigger = 1f, HoldbackValueCapMulti = 2f, RollupFullUnitComponent=0f, RollupFullUnitMech=0f, RollupFullUnitMaxComponents = 0 },
                ];
            }
        }

        [GameplaySafe]
        [CustomSettings.LocalSettingName(Strings.Culture.CULTURE_EN_US, "Improved quick sell UI")]
        [CustomSettings.LocalSettingName(Strings.Culture.CULTURE_RU_RU, "Улучшенный интерфейс быстрой продажи")]
        [CustomSettings.IsLocalSetting(false)]
        [CustomSettings.LocalSettingDescription(Strings.Culture.CULTURE_EN_US, "Use improved quick sell UI. Allows to sell items from reward UI, salvage UI including units parts. Disables old 'shift+click' UI. To sell item from reward and salvage screen click item icon (if sell is possible icon will be changed on cursor hover). To sell one item from mechlab double-click item icon, to sell all items shift+double-click item icon")]
        [CustomSettings.LocalSettingDescription(Strings.Culture.CULTURE_RU_RU, "Улучшенный интерфейс продажи. Позволяет продавать предметы из интерфеса лутбоксов, сальваги, так же позволяет продавать части юнитов. Отключает старый интерфейс продажи по shift+click. Для продажи предметов из интерфейсов лутбоксов и слаьваги шелкните по иконке премета в его слоте (если продажа таким образом возможна, при наведении иконка изменит форму). Для продажи одного предмета из интерфейса мехлаба - двойной клик по иконке, что бы продать всю пачку shift+двойной клик")]
        [CustomSettings.LocalSettingValues(true, false)]
        [CustomSettings.LocalSettingValuesNames(Strings.Culture.CULTURE_EN_US, "Yes", "No")]
        [CustomSettings.LocalSettingValuesNames(Strings.Culture.CULTURE_RU_RU, "Да", "Нет")]
        public bool UseImprovedSellUI { get; set; } = false;

        public string SellIcon = "sell-item";

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD CONFIG BEGIN ===");

            string rollupMRBVal = string.Join(", ", RollupMRBValue.Select(v => v.ToString("0.00")).ToArray());
            Mod.Log.Info?.Log($"  MRB Rollup Values: {rollupMRBVal}");
            string rollupBlacklistS = string.Join(", ", RollupBlacklist.ToArray<string>());
            Mod.Log.Info?.Log($"  Rollup Blacklists: {rollupBlacklistS}");
            string rollupBlacklistTagsS = string.Join(", ", RollupBlacklistTags.ToArray<string>());
            Mod.Log.Info?.Log($"  Rollup Blacklist Tags: {rollupBlacklistTagsS}");

            Mod.Log.Info?.Log($"  Compensation Max Rollup Quantity: {CompensationMaxRollupQuantity}");

            Mod.Log.Info?.Log($"FACTION REPUTATION VALUES");
            foreach (RepCfg factionCfg in Reputation)
            {
                Mod.Log.Info?.Log($"  Reputation:{factionCfg.Reputation} ComponentRollup:{factionCfg.RollupMultiComponent} MechRollup:{factionCfg.RollupMultiMech} HoldbackTrigger:{factionCfg.HoldbackTrigger}%");
            }

            Mod.Log.Info?.Log($"HOLDBACK - enabled? {Holdback.Enabled}");
            Mod.Log.Info?.Log($"  Holdback Picks: {Holdback.MechParts[0]} to {Holdback.MechParts[1]}");
            Mod.Log.Info?.Log($"  Rep Range: {Holdback.ReputationRange[0]} to {Holdback.ReputationRange[1]}");
            Mod.Log.Info?.Log($"  Dispute Picks: {Holdback.DisputePicks[0]} to {Holdback.DisputePicks[1]}");
            Mod.Log.Info?.Log($"  Dispute SuccessBase:{Holdback.DisputeSuccessBase} MRBSuccessFactor:{Holdback.DisputeMRBSuccessFactor} " +
                $"SuccessRandomBound:{Holdback.DisputeSuccessRandomBound} MRBFeeFactor:{Holdback.DisputeMRBFeeFactor}");

            Mod.Log.Info?.Log("=== MOD CONFIG END ===");
        }
    }
}
