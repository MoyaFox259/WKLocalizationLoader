using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using HarmonyLib;
using UnityEngine;
using TMPro;

namespace WKLocalizationLoader.Modules
{
    [HarmonyPatch]
    public class GameplayTextPatch : TextTranslator<GameplayTextPatch>
    {
        [JsonProperty]
        public static Dictionary<string, string> RoachCounterTemplates;
        [JsonProperty]
        public static Dictionary<string, string> BadgeTitles;
        [JsonProperty]
        public static Dictionary<string, string> InteractionHints;
        [JsonProperty]
        public static Dictionary<string, string> RadioInactiveTexts;
        [JsonProperty]
        public static Dictionary<string, string> RadioStationNames;
        [JsonProperty]
        public static Dictionary<string, string> RadioTrackNames;
        [JsonProperty]
        public static Dictionary<string, string> CoreEraserSequenceTexts;
        [JsonProperty]
        public static string ScoreTrackerTemplate;
        [JsonProperty]
        public static string HighScoreTrackerTemplate;
        [JsonProperty]
        public static string DistanceTrackerTemplate;
        [JsonProperty]
        public static string SpeedTrackerTemplate;
        [JsonProperty]
        public static string VendorUnavailableText;
        [JsonProperty]
        public static string VendorCostTemplate;
        [JsonProperty]
        public static string VendorPurchasedText;
        [JsonProperty]
        public static string RadioPlayingStationTemplate;
        [JsonProperty]
        public static string RadioPlayingTrackTemplate;
        [JsonProperty]
        public static string ForlornGatewayDoorPoweredText;

        [JsonIgnore]
        public static GameplayTextPatchSettings ModuleSettings;

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(CL_GameManager),
            nameof(CL_GameManager.Update)
        )]
        public static void Postfix_GameManager_Update(
            CL_GameManager __instance
        )
        {
            if (!IsEnabled || CL_GameManager.runHasEnded) return;
            var uiManager = __instance.uiMan;
            if (uiManager is null || uiManager.scoreTracker is null) return;
            var scoreText = uiManager.scoreTracker.text;
            if (
                scoreText.StartsWith("Score: ")
                && ScoreTrackerTemplate != null
            )
            {
                var score = scoreText.Substring(7);
                uiManager.scoreTracker.text = ScoreTrackerTemplate
                    .Replace("{score}", score);
            }
            var highScoreText = uiManager.highScoreTracker.text;
            if (
                highScoreText.StartsWith("High Score: ")
                && HighScoreTrackerTemplate != null
            )
            {
                var highScore = highScoreText.Substring(12);
                uiManager.highScoreTracker.text = HighScoreTrackerTemplate
                    .Replace("{highScore}", highScore);
            }
            var distanceText = uiManager.ascentTracker.text;
            if (
                distanceText.StartsWith("Climb Distance: ")
                && DistanceTrackerTemplate != null
            )
            {
                var distance = distanceText.Substring(16);
                uiManager.ascentTracker.text = DistanceTrackerTemplate
                    .Replace("{distance}", distance);
            }
            var speedText = uiManager.ascentRateTracker.text;
            if (
                speedText.StartsWith("Climb Speed: ")
                && SpeedTrackerTemplate != null
            )
            {
                var speed = speedText.Substring(13);
                uiManager.ascentRateTracker.text = SpeedTrackerTemplate
                    .Replace("{speed}", speed);
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(UT_RoachTextCounter),
            nameof(UT_RoachTextCounter.UpdateText)
        )]
        public static void Prefix_RoachTextCounter_UpdateText(
            UT_RoachTextCounter __instance
        )
        {
            if (!IsEnabled) return;
            __instance.textFormat = GetTextTranslation(
                RoachCounterTemplates,
                __instance.textFormat
            );
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(UI_Badge),
            nameof(UI_Badge.ShowBadge)
        )]
        public static void Prefix_Badge_ShowBadge(
            Sprite sprite,
            ref string title
        )
        {
            if (!IsEnabled) return;
            title = GetTextTranslation(BadgeTitles, title);
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(UT_HoverInfo),
            nameof(UT_HoverInfo.OnHover)
        )]
        public static bool Prefix_HoverInfo_OnHover(
            UT_HoverInfo __instance
        )
        {
            if (!IsEnabled) return true;
            var infoText = GetTextTranslation(
                InteractionHints,
                __instance.infoText
            );
            CL_UIManager.instance.SetDescription(infoText);
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Disk),
            nameof(ENV_Vendor_Disk.CheckBlock)
        )]
        public static void Prefix_DiskVendor_CheckBlock(
            ENV_Vendor_Disk __instance
        )
        {
            if (
                !IsEnabled
                || VendorUnavailableText is null
                || __instance.isBlocked
                || __instance.hasBeenBought
                || !CL_GameManager.HasActiveFlag("blockshops")
            )
            {
                return;
            }
            __instance.isBlocked = true;
            __instance.purchaseButton.SetInteractable(false);
            __instance.costText.text = VendorUnavailableText;
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Disk),
            nameof(ENV_Vendor_Disk.CheckRoaches)
        )]
        public static void Prefix_DiskVendor_CheckRoaches(
            ENV_Vendor_Disk __instance
        )
        {
            if (
                !IsEnabled
                || VendorPurchasedText is null
                || !__instance.allowPurchases
                || __instance.isBlocked
                || __instance.hasBeenBought
                || __instance.id == ""
            )
            {
                return;
            }
            var gameFlag = CL_GameManager
                .GetGameFlag("boughtdisk-" + __instance.id + "-station");
            if (gameFlag != null && gameFlag.state)
            {
                __instance.hasBeenBought = true;
                __instance.costText.text = VendorPurchasedText;
                __instance.purchaseSprite.gameObject.SetActive(false);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Disk),
            nameof(ENV_Vendor_Disk.CheckRoaches)
        )]
        public static void Postfix_DiskVendor_CheckRoaches(
            ENV_Vendor_Disk __instance
        )
        {
            if (
                !IsEnabled
                || VendorCostTemplate is null
                || !__instance.allowPurchases
                || __instance.isBlocked
                || __instance.hasBeenBought
            )
            {
                return;
            }
            var cost = __instance.cost;
            var balance = CL_GameManager.GetRoaches();
            __instance.costText.text = VendorCostTemplate
                .Replace("{cost}", cost.ToString())
                .Replace("{balance}", balance.ToString());
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Disk),
            nameof(ENV_Vendor_Disk.Purchase)
        )]
        public static void Postfix_DiskVendor_Purchase(
            ENV_Vendor_Disk __instance
        )
        {
            if (
                !IsEnabled
                || __instance.isBlocked
                || __instance.purchaseSprite.gameObject.activeInHierarchy
                || VendorPurchasedText is null
            )
            {
                return;
            }
            __instance.costText.text = VendorPurchasedText;
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Event),
            nameof(ENV_Vendor_Event.CheckRoaches)
        )]
        public static void Prefix_EventVendor_CheckRoaches(
            ENV_Vendor_Event __instance
        )
        {
            if (
                !IsEnabled
                || VendorPurchasedText is null
                || !__instance.allowPurchases
                || __instance.hasBeenBought
                || __instance.id == ""
            )
            {
                return;
            }
            var gameFlag = CL_GameManager
                .GetGameFlag("usedstation-" + __instance.id + "-station");
            if (gameFlag != null && gameFlag.state)
            {
                __instance.hasBeenBought = true;
                __instance.costText.text = VendorPurchasedText;
                __instance.purchaseSprite.gameObject.SetActive(false);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Event),
            nameof(ENV_Vendor_Event.CheckRoaches)
        )]
        public static void Postfix_EventVendor_CheckRoaches(
            ENV_Vendor_Event __instance
        )
        {
            if (
                !IsEnabled
                || VendorCostTemplate is null
                || !__instance.allowPurchases
                || __instance.hasBeenBought
            )
            {
                return;
            }
            var cost = __instance.cost;
            var balance = CL_GameManager.GetRoaches();
            __instance.costText.text = VendorCostTemplate
                .Replace("{cost}", cost.ToString())
                .Replace("{balance}", balance.ToString());
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(ENV_Vendor_Event),
            nameof(ENV_Vendor_Event.Purchase)
        )]
        public static void Postfix_EventVendor_Purchase(
            ENV_Vendor_Event __instance
        )
        {
            if (
                !IsEnabled
                || __instance.purchaseSprite.gameObject.activeInHierarchy
                || VendorPurchasedText is null
            )
            {
                return;
            }
            __instance.costText.text = VendorPurchasedText;
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(ItemExecutionModule_Radio),
            nameof(ItemExecutionModule_Radio.ShowText)
        )]
        public static void Prefix_RadioItemExecutionModule_ShowText(
            ref string text
        )
        {
            if (!IsEnabled) return;
            if (
                RadioInactiveTexts != null
                && RadioInactiveTexts.TryGetValue(
                    text,
                    out string translatedText
                )
                && translatedText != null
            )
            {
                text = translatedText;
                return;
            }
            var textSegments = text.Split(
                new string[] { " - " },
                2,
                StringSplitOptions.None
            );
            if (textSegments.Length < 2) return;
            var frequency = textSegments[0];
            var stationName = textSegments[1];
            stationName = GetTextTranslation(RadioStationNames, stationName);
            var textTemplate = RadioPlayingStationTemplate
                ?? "{frequency} - {stationName}";
            if (textSegments.Length == 2)
            {
                text = textTemplate
                    .Replace("{frequency}", frequency)
                    .Replace("{stationName}", stationName);
                return;
            }
            var trackName = textSegments[2];
            trackName = GetTextTranslation(RadioTrackNames, trackName);
            textTemplate = RadioPlayingTrackTemplate
                ?? "{frequency} - {stationName} - {trackName}";
            text = textTemplate
                .Replace("{frequency}", frequency)
                .Replace("{stationName}", stationName)
                .Replace("{trackName}", trackName);
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(UT_CheckFlag),
            nameof(UT_CheckFlag.CheckFlag)
        )]
        public static void Postfix_CheckFlag_CheckFlag(
            UT_CheckFlag __instance
        )
        {
            if (!IsEnabled || ForlornGatewayDoorPoweredText is null) return;
            var flagName = __instance.flagName;
            if (
                flagName != "habentrywaypowered"
                && flagName != "habentryunlocked"
            )
            {
                return;
            }
            var flag = CL_GameManager.GetGameFlag(flagName);
            if (flag is null || !flag.state) return;
            var tmpTexts = __instance.transform.parent
                .GetComponentsInChildren<TMP_Text>();
            if (tmpTexts is null || tmpTexts.Length == 0) return;
            for (var tmpIndex = 0; tmpIndex < tmpTexts.Length; tmpIndex++)
            {
                var tmpText = tmpTexts[tmpIndex];
                if (tmpText.text == "POWERED")
                {
                    tmpText.text = ForlornGatewayDoorPoweredText;
                    return;
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(Sequence_Core_Eraser),
            nameof(Sequence_Core_Eraser.Start)
        )]
        public static void Prefix_CoreEraserSequence_Start(
            Sequence_Core_Eraser __instance
        )
        {
            if (!IsEnabled) return;
            foreach (var progressEvent in __instance.progressEvents)
            {
                progressEvent.screenText = GetTextTranslation(
                    CoreEraserSequenceTexts,
                    progressEvent.screenText
                );
            }
        }
    }
}

