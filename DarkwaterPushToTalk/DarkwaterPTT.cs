using BepInEx;
using BepInEx.Configuration; // For config file keybinds
using BepInEx.Logging;
using HarmonyLib;
using Photon.Voice.Unity;
using System.Text;
using System.Collections;
using TMPro; // For TextMeshProUGUI
using UnityEngine.InputSystem; // For InputAction
using UnityEngine;
using JetBrains.Annotations;

namespace DarkwaterPushToTalk
{
    [BepInPlugin("eu.puszkapotato.pushToTalk", "Darkwater Push To Talk", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        internal static InputAction pttAction; // Push-to-talk input action

        private void Awake()
        {
            // --- CONFIGURATION SETUP ---
            // Create a config entry for the push-to-talk keybind. Default is V key.
            var pttKey = Config.Bind(
                "1. General",                       // Config section
                "PushToTalkKey",                    // Config key name
                "<Keyboard>/v",                     // Default keybind
                "The button to press for push-to-talk. Examples: <Keyboard>/v, <Mouse>/forwardButton" // Description
            );

            // Create and enable the InputAction for push-to-talk
            pttAction = new InputAction(binding: pttKey.Value);
            pttAction.Enable();

            Log = Logger;
            Log.LogInfo("Darkwater Push To Talk Plugin Loaded");
            Log.LogInfo($"Push to talk key is set to: {pttKey.Value}");

            // Patch the player controller for push-to-talk functionality
            Harmony.CreateAndPatchAll(typeof(PushToTalkPatch));
        }
    }

    [HarmonyPatch]
    class PushToTalkPatch
    {
        private static bool wasTransmitting = false; // Tracks previous transmission state

        // Patch: Disable voice transmission on player start
        [HarmonyPatch(typeof(C_Controller_Player), "Start")]
        [HarmonyPostfix]
        public static void DisableVoiceOnStart(C_Controller_Player __instance)
        {
            if (__instance.source_VoiceSpeaker == null) return; // No voice speaker component

            var voiceComponent = __instance.source_VoiceSpeaker.RecorderInUse;
            if (voiceComponent != null)
            {
                voiceComponent.TransmitEnabled = false; // Disable voice by default
            }
        }

        // Patch: Enable/disable voice transmission based on push-to-talk key
        [HarmonyPatch(typeof(C_Controller_Player), "Update")]
        [HarmonyPostfix]
        public static void CheckForPttKey(C_Controller_Player __instance)
        {
            if (__instance.source_VoiceSpeaker == null) return;

            var voiceComponent = __instance.source_VoiceSpeaker.RecorderInUse;
            if (voiceComponent != null)
            {
                // Check if push-to-talk action is pressed
                bool isPressed = Plugin.pttAction.IsPressed();

                // Only update if state changed
                if (isPressed != voiceComponent.TransmitEnabled)
                {
                    voiceComponent.TransmitEnabled = isPressed;
                }

                // Log when transmission is enabled
                if (isPressed && !wasTransmitting)
                {
                    Plugin.Log.LogInfo("Voice transmission enabled");
                }

                wasTransmitting = isPressed;
            }
        }
    }
}
