# Darkwater Push To Talk

A BepInEx mod for Darkwater that changes the voice chat system from voice activation to push-to-talk. The key used for push-to-talk is fully configurable via the mod's config file.

## Features
- Replaces voice activation with push-to-talk for voice chat.
- Allows users to configure which key/button activates voice chat.
- Uses Unity's Input System for flexible key binding.

## Installation
1. Install [BepInEx](https://github.com/BepInEx/BepInEx) for Darkwater.
2. Download this mod's DLL from the releases.
3. Place the DLL in your `BepInEx/plugins` folder.

## Configuration
After first launch, a config file will be generated in `BepInEx/config`. You can set the push-to-talk key there. The default is the `V` key on your keyboard.

To choose a different key or button, refer to the Unity Input System documentation for valid key strings:
[Unity Input System Key Documentation](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.0/api/UnityEngine.InputSystem.Key.html)

Examples:
- `<Keyboard>/v` (default)
- `<Mouse>/forwardButton`

## Usage
Hold the configured key to transmit your voice. Release the key to stop transmitting.

## Support
For issues or suggestions, open an issue on [GitHub](https://github.com/PuszkaPotato/Darkwater-PTT/issues).

---
