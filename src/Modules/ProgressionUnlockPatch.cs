using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Collections.Generic;
using Newtonsoft.Json;
using HarmonyLib;

namespace WKLocalizationLoader.Modules
{
    [HarmonyPatch]
    public class ProgressionUnlockPatch
        : TextTranslator<ProgressionUnlockPatch>, IScriptableObjectPatch
    {
        [JsonProperty]
        public static Dictionary<string, string> LogbookLockedTitles;
        [JsonProperty]
        public static Dictionary<string, string> LogbookUnlockedTitles;
        [JsonProperty]
        public static Dictionary<string, string> LogbookUnlockedDescriptions;
        [JsonProperty]
        public static Dictionary<string, string> UnlockPopupTitles;
        [JsonProperty]
        public static Dictionary<string, string> UnlockPopupDescriptions;
        [JsonProperty]
        public static Dictionary<string, string> UnlockHints;
        [JsonProperty]
        public static Dictionary<string, string> UnlockProgressTextTemplates;

        [JsonIgnore]
        public static ProgressionUnlockPatchSettings ModuleSettings;

        public static void PatchScriptableObjects()
        {
            if (!IsEnabled) return;
            CL_ProgressionManager
                .GetUnlockList()
                ?.ForEach(i => PatchProgressionUnlock(i));
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(UI_ProgressionLog),
            nameof(UI_ProgressionLog.Initialize)
        )]
        public static void Postfix_ProgressionLog_Initialize(
            UI_ProgressionLog __instance
        )
        {
            if (!IsEnabled) return;
            var unlock = __instance.unlock;
            var prerequisiteUnlock = __instance.prerequisite;
            var isLocked = !unlock.CheckUnlock();
            isLocked |= prerequisiteUnlock != null
                && !prerequisiteUnlock.CheckUnlock();
            if (
                isLocked
                && unlock.showProgression
                && unlock.GetProgress() > 0f
            )
            {
                var popup = __instance.popup;
                var title = unlock.showDetailsIfLocked
                    ? unlock.unlockLogDescription
                    : unlock.isLockedDesc;
                popup.UpdateInformation(
                    popup.icon.sprite,
                    title,
                    GetTranslatedProgressText(unlock)
                );
            }
        }

        [HarmonyTranspiler]
        [HarmonyPatch(
            typeof(CL_ProgressionManager),
            nameof(CL_ProgressionManager.UpdateUnlocks)
        )]
        public static IEnumerable<CodeInstruction>
        Transpiler_ProgressionManager_UpdateUnlocks(
            IEnumerable<CodeInstruction> codeInstructions
        )
        {
            if (!IsEnabled) return codeInstructions;
            var codeMatcher = new CodeMatcher(codeInstructions);
            codeMatcher.MatchForward(
                false,
                new CodeMatch(OpCodes.Ldstr, "Progress: ")
            );
            if (!codeMatcher.IsValid) return codeInstructions;
            var startInstructionIndex = codeMatcher.Pos;
            codeMatcher.MatchForward(
                false,
                new CodeMatch(
                    OpCodes.Call,
                    typeof(string).GetMethod(
                        "Concat",
                        new Type[] {
                            typeof(string),
                            typeof(string),
                            typeof(string),
                            typeof(string)
                        }
                    )
                )
            );
            if (!codeMatcher.IsValid) return codeInstructions;
            var endInstructionIndex = codeMatcher.Pos;
            var getTranslatedProgressText = typeof(ProgressionUnlockPatch)
                .GetMethod("GetTranslatedProgressText");
            codeMatcher.RemoveInstructionsInRange(
                startInstructionIndex,
                endInstructionIndex
            );
            codeMatcher.Start().Advance(startInstructionIndex);
            codeMatcher.Insert(
                new CodeInstruction[]
                {
                    new CodeInstruction(OpCodes.Ldloc_1),
                    new CodeInstruction(
                        OpCodes.Call,
                        getTranslatedProgressText
                    )
                }
            );
            return codeMatcher.InstructionEnumeration();
        }

        public static void PatchProgressionUnlock(ProgressionUnlock unlock)
        {
            if (!IsEnabled || unlock is null) return;
            unlock.isLockedDesc = GetTextTranslation(
                LogbookLockedTitles,
                unlock.isLockedDesc
            );
            unlock.unlockLogDescription = GetTextTranslation(
                LogbookUnlockedTitles,
                unlock.unlockLogDescription
            );
            unlock.isUnlockedDesc = GetTextTranslation(
                LogbookUnlockedDescriptions,
                unlock.isUnlockedDesc
            );
            unlock.unlockTitle = GetTextTranslation(
                UnlockPopupTitles,
                unlock.unlockTitle
            );
            unlock.unlockDescription = GetTextTranslation(
                UnlockPopupDescriptions,
                unlock.unlockDescription
            );
            unlock.unlockHint = GetTextTranslation(
                UnlockHints,
                unlock.unlockHint
            );
        }

        public static string GetTranslatedProgressText(
            ProgressionUnlock unlock
        )
        {
            var progress = unlock.GetProgressString();
            var progressSegments = progress.Split(new char[] { '/' }, 2);
            if (
                progressSegments.Length == 2
                && UnlockProgressTextTemplates != null
                && UnlockProgressTextTemplates.TryGetValue(
                    unlock.id,
                    out string progressTextTemplate
                )
                && progressTextTemplate != null
            )
            {
                var current = progressSegments[0];
                var required = progressSegments[1];
                return progressTextTemplate
                    .Replace("{current}", current)
                    .Replace("{required}", required);
            }
            return "Progress: " + progress + " " + unlock.progressionString;
        }
    }
}

