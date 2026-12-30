using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using HarmonyLib;

namespace WKLocalizationLoader.Modules
{
    [HarmonyPatch]
    public class ItemPatch : TextTranslator<ItemPatch>
    {
        [JsonProperty]
        public static Dictionary<string, string> ItemDescriptions;
        [JsonProperty]
        public static Dictionary<string, string> PrinterCardTitles;
        [JsonProperty]
        public static Dictionary<string, string> PrinterCardSnippets;
        [JsonProperty]
        public static Dictionary<string, string> PrinterCardDescriptions;
        [JsonProperty]
        public static Dictionary<string, string> PrinterCardUnlockDescriptions;
        [JsonProperty]
        public static string PrinterCraftCounterTemplate;
        [JsonProperty]
        public static string PrinterCardLockedTooltipTemplate;

        [JsonIgnore]
        public static ItemPatchSettings ModuleSettings;

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(CL_LocalizationManager.Localization),
            nameof(CL_LocalizationManager.Localization.GetLine)
        )]
        public static string Postfix_Localization_GetLine(
            string __result,
            string group,
            string key
        )
        {
            if (
                !IsEnabled
                || group != "items"
                || ItemDescriptions is null
                || !ItemDescriptions.ContainsKey(key)
            )
            {
                return __result;
            }
            return ItemDescriptions[key] ?? __result;
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(App_ItemPrinter),
            nameof(App_ItemPrinter.UpdateCraftCount)
        )]
        public static void Postfix_PrinterApp_UpdateCraftCount(
            App_ItemPrinter __instance
        )
        {
            if (!IsEnabled) return;
            if (PrinterCraftCounterTemplate != null)
            {
                var printer = __instance.itemPrinter;
                __instance.craftCountText.text = PrinterCraftCounterTemplate
                    .Replace("{current}", printer.curCrafts.ToString())
                    .Replace("{total}", printer.maxCrafts.ToString());
            }
            if (PrinterCardLockedTooltipTemplate is null) return;
            foreach (var card in __instance.currentPage.upgradeCards)
            {
                if (card.lockedObject.activeInHierarchy)
                {
                    var recipe = card.itemRecipe;
                    card.tooltip.tip = PrinterCardLockedTooltipTemplate
                        .Replace("{unlockDescription}", recipe.unlockDesc)
                        .Replace("{description}", recipe.description);
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(App_ItemPrinter_Card),
            nameof(App_ItemPrinter_Card.Initialize)
        )]
        public static void Prefix_PrinterAppCard_Initialize(
            ref ItemPrinterRecipe up
        )
        {
            if (!IsEnabled) return;
            up.cardName = GetTextTranslation(
                PrinterCardTitles,
                up.cardName
            );
            up.panelSnippet = GetTextTranslation(
                PrinterCardSnippets,
                up.panelSnippet
            );
            up.description = GetTextTranslation(
                PrinterCardDescriptions,
                up.description
            );
            up.unlockDesc = GetTextTranslation(
                PrinterCardUnlockDescriptions,
                up.unlockDesc
            );
        }
    }
}

