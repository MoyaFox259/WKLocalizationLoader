using System;
using System.Linq;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using HarmonyLib;

namespace WKLocalizationLoader.Modules
{
    [HarmonyPatch]
    public class CommandConsolePatch : TemplateTranslator<CommandConsolePatch>
    {
        [JsonProperty]
        public static TemplateTranslations LogMessageTemplates;
        [JsonProperty]
        public static Dictionary<string, string> CommandDescriptions;
        [JsonProperty]
        public static Dictionary<string, string> AutocompleteDescriptions;
        [JsonProperty]
        public static TemplateTranslations AutocompleteValueTemplates;
        [JsonProperty]
        public static string HelpMessageTemplate;
        [JsonProperty]
        public static string HelpMessageCommandTemplate;
        [JsonProperty]
        public static string AutocompleteWithValueTemplate;
        [JsonProperty]
        public static string AutocompleteWithDescriptionTemplate;
        [JsonProperty]
        public static string AutocompleteWithDescriptionAndValueTemplate;

        [JsonIgnore]
        public static CommandConsolePatchSettings ModuleSettings;

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(CommandConsole),
            nameof(CommandConsole.Log)
        )]
        public static void Prefix_CommandConsole_Log(ref string message)
        {
            if (!IsEnabled || CommandConsole.instance != null) return;
            message = GetTemplateTranslation(LogMessageTemplates, message);
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(CommandConsole),
            nameof(CommandConsole.AddMessageToHistory)
        )]
        public static void Prefix_CommandConsole_AddMessageToHistory(
            ref string message
        )
        {
            if (!IsEnabled) return;
            message = GetTemplateTranslation(LogMessageTemplates, message);
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(CommandConsole.CommandBuilder),
            nameof(CommandConsole.CommandBuilder.Description)
        )]
        public static void Postfix_CommandBuilder_Description(
            CommandConsole.CommandBuilder __instance
        )
        {
            if (!IsEnabled) return;
            __instance.command.description = GetTextTranslation(
                CommandDescriptions,
                __instance.command.description
            );
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(CommandConsole),
            nameof(CommandConsole.HelpCommand)
        )]
        public static bool Prefix_CommandBuilder_Description(
            CommandConsole __instance
        )
        {
            if (!IsEnabled) return true;
            var commands = __instance.states.Peek().commandList;
            var isCheatsEnabled = CommandConsole.cheatsEnabled
                && CL_GameManager.gamemode.allowCheats;
            var commandTemplate = HelpMessageCommandTemplate
                ?? "{command}: <color=grey>{description}</color>";
            var stringBuilder = new StringBuilder();
            foreach (var command in commands)
            {
                if (command.cheat && !isCheatsEnabled)
                {
                    continue;
                }
                var commandText = command.name;
                if (!string.IsNullOrEmpty(command.description))
                {
                    commandText = commandTemplate
                        .Replace("{command}", command.name)
                        .Replace("{description}", command.description);
                }
                stringBuilder.Append(commandText);
                stringBuilder.Append("\n");
            }
            var messageTemplate = HelpMessageTemplate
                ?? "---\nAvailable commands:\n{commands}";
            var message = messageTemplate
                .Replace("{commands}", stringBuilder.ToString());
            __instance.AddMessageToHistory(message);
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(
            typeof(CommandConsole),
            nameof(CommandConsole.UpdateAutocomplete)
        )]
        public static bool Prefix_CommandConsole_UpdateAutocomplete(
            CommandConsole __instance,
            bool updateAutocompleteEntries
        )
        {
            if (!IsEnabled) return true;
            var inputField = __instance.inputField;
            if (
                inputField.text != __instance.lastTextField
                || inputField.caretPosition != __instance.lastCaret
            )
            {
                var autocompleteBuilt = __instance.BuildAutocompleteEntries(
                    __instance.RemoveTags(inputField.text),
                    inputField.caretPosition,
                    __instance.states.Peek()
                );
                UpdateInputField(__instance, autocompleteBuilt);
                if (updateAutocompleteEntries)
                {
                    UpdateAutocompletes(__instance, autocompleteBuilt);
                }
                TranslateAutocompleteText(__instance);
            }
            else if (__instance.autocompleteAnyWrapping)
            {
                TranslateAutocompleteText(__instance);
            }
            return false;
        }

        public static void UpdateInputField(
            CommandConsole console,
            CommandConsole.AutocompleteBuilt autocompleteBuilt
        )
        {
            if (console is null) return;
            var inputField = console.inputField;
            var selectionStringAnchorPosition =
                inputField.selectionStringAnchorPosition;
            var selectionAnchorPosition = inputField.selectionAnchorPosition;
            var selectionFocusPosition = inputField.selectionFocusPosition;
            var selectionStringFocusPosition =
                inputField.selectionStringFocusPosition;
            var inputTokens = autocompleteBuilt.inputFieldContent;
            var stringBuilder = new StringBuilder();
            for (
                var tokenIndex = 0;
                tokenIndex < inputTokens.Count;
                tokenIndex++
            )
            {
                var inputToken = inputTokens[tokenIndex];
                var tokenText = inputToken.line;
                if (inputToken.isRejected)
                {
                    tokenText =
                        console.redTag + tokenText + console.colorEndTag;
                }
                if (tokenIndex == autocompleteBuilt.focusedLine)
                {
                    tokenText = string.IsNullOrWhiteSpace(inputToken.line)
                        ? tokenText + console.linkStart + console.linkEnd
                        : console.linkStart + tokenText + console.linkEnd;
                }
                stringBuilder.Append(tokenText);
            }
            if (autocompleteBuilt.focusedLine == -1)
            {
                stringBuilder.Append(console.linkStart);
                stringBuilder.Append(console.linkEnd);
            }
            console.lastTextField = stringBuilder.ToString();
            console.lastCaret = autocompleteBuilt.caretPosition;
            inputField.text = console.lastTextField;
            inputField.caretPosition = console.lastCaret;
            inputField.selectionStringAnchorPosition =
                selectionStringAnchorPosition;
            inputField.selectionAnchorPosition = selectionAnchorPosition;
            inputField.selectionFocusPosition = selectionFocusPosition;
            inputField.selectionStringFocusPosition =
                selectionStringFocusPosition;
        }

        public static void UpdateAutocompletes(
            CommandConsole console,
            CommandConsole.AutocompleteBuilt autocompleteBuilt
        )
        {
            if (console is null) return;
            var matches1 = new List<CommandConsole.AutocompleteEntry>();
            var matches2 = new List<CommandConsole.AutocompleteEntry>();
            var stringOptions = StringComparison.OrdinalIgnoreCase;
            var input = autocompleteBuilt.autocompleteCurrent;
            var autocompletes = autocompleteBuilt.autocompleteSuggestions;
            foreach (var autocomplete in autocompletes)
            {
                var name = autocomplete.name;
                if (name.StartsWith(input, stringOptions))
                {
                    matches1.Add(autocomplete);
                }
                else if (name.Contains(input, stringOptions))
                {
                    matches2.Add(autocomplete);
                }
            }
            console.autocompleteEntries = matches1.Concat(matches2).ToList();
            console.autocompleteAnyWrapping = console.autocompleteEntries
                .Any(e => e.wrapping != null);
        }

        public static void TranslateAutocompleteText(CommandConsole console)
        {
            if (console is null) return;
            var baseTemplate = "{autocomplete}<color=#d3d3d3>; ";
            var valueTemplate = AutocompleteWithValueTemplate
                ?? baseTemplate + "Value: {value}</color>";
            var descriptionTemplate = AutocompleteWithDescriptionTemplate
                ?? baseTemplate + "{description}</color>";
            var fullTemplate = AutocompleteWithDescriptionAndValueTemplate
                ?? baseTemplate + "{description}. Value: {value}</color>";
            var stringBuilder = new StringBuilder();
            foreach (var autocomplete in console.autocompleteEntries)
            {
                stringBuilder.Append(console.linkStart);
                var autocompleteText = autocomplete.name;
                var includeDescription = autocomplete.desc != null;
                var includeValue = autocomplete.wrapping != null;
                if (!includeDescription && includeValue)
                {
                    var value = GetValue(autocomplete.wrapping);
                    autocompleteText = valueTemplate
                        .Replace("{autocomplete}", autocomplete.name)
                        .Replace("{value}", value);
                }
                else if (includeDescription && !includeValue)
                {
                    var description = GetDescription(autocomplete.desc);
                    autocompleteText = descriptionTemplate
                        .Replace("{autocomplete}", autocomplete.name)
                        .Replace("{description}", description);
                }
                else if (includeDescription && includeValue)
                {
                    var description = GetDescription(autocomplete.desc);
                    var value = GetValue(autocomplete.wrapping);
                    autocompleteText = fullTemplate
                        .Replace("{autocomplete}", autocomplete.name)
                        .Replace("{description}", description)
                        .Replace("{value}", value);
                }
                stringBuilder.Append(autocompleteText);
                stringBuilder.Append(console.linkEnd);
                stringBuilder.AppendLine();
            }
            console.autocomplete.text = stringBuilder.ToString();
            string GetDescription(string description) => GetTextTranslation(
                AutocompleteDescriptions,
                console.CloseTags(description)
            );
            string GetValue(Func<object> valueGetter)
            {
                var value = valueGetter.Invoke();
                if (
                    value is IEnumerable e
                    && value.GetType() != typeof(string)
                )
                {
                    var values = e
                        .Cast<object>()
                        .Select(
                            i => GetTemplateTranslation(
                                AutocompleteValueTemplates,
                                i?.ToString()
                            )
                        );
                    return "[" + string.Join(", ", values) + "]";
                }
                return GetTemplateTranslation(
                    AutocompleteValueTemplates,
                    value?.ToString()
                );
            }
        }
    }
}

