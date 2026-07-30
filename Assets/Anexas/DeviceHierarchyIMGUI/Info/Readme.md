# Device Hierarchy IMGUI

**Version:** 1.2.0
**Unity Compatibility:** Unity 2021.3 LTS or higher

## Overview

Shows the game hierarchy on device without needing to connect to Unity Editor.

## Features

* Shows the game hierarchy on device without needing to connect to Unity Editor to see the game's internal state. 
* Allows modifying game objects (and behaviors) being active, their transform, and temporarily allows removing materials on renderers.
* May be used to test performance of the game on device by disabling selected game objects one by one.

## Getting Started

1.  **Importing the Package:**
    *   Open your Unity project.
    *   Go to `Window > Package Manager`.
    *   Navigate to "My Assets," find "Device Hierarchy IMGUI," and click "Download" then "Import."
2.  **Initial Setup:**
    *   To see the list set the flag Anexas.DeviceToolsIMGUI.DeviceHierarchyIMGUI.Instance.Show to true anywhere in the project;
    *   To remove the list set the flag Anexas.DeviceToolsIMGUI.DeviceHierarchyIMGUI.Instance.Show to false anywhere in the project;

3.  **Basic Usage:**
    *   Navigate through the hierarchy panel by clicking on arrow buttons.

## Advanced Usage / Customization
    *   Modify certain values such as game objects, behaviours being active, transform values, testing impact of temporarily removing materials from renderers.
    *   To see details of a component added by your code, or a unity component that is not currently supported in existing version of DeviceHeirarchy to show its details,
        add a static class in your project named DeviceHierarchyIMGUIComponentHandlerExternal
        and add a function with signature public static void HandleComponent(this YourComponent _currentComponent)
        write IMGUI code in the function to display details of the component.
        See example file in the package at Examples/Scripts/DeviceHierarchyIMGUIComponentHandlerExternal.cs

## Requirements

*   Unity 2021.3+
*   Edit > Project Settings > Player > Other Settings > Active Input Handling should be set to 'Input Manager (Old)' or 'Both'

## Troubleshooting

*   Not all components/behaviors show their details.

## Support

For any questions, issues, or feature requests, documentation update, please contact me at nihits@yahoo.com.

## Release Notes

### Version 1.2.0 - Jul 30, 2026
    Renamed to DeviceHierarchyIMGUI

### Version 1.1.15 - Jul 30, 2026
    Upgrade to Unity 6.5.6f1
    Group Particle Systems and Volumes
    UI cleanup
    Fixed a selection issue

### Version 1.1.14 - Jul 13, 2026
    Upgrade to Unity 6.5.3f1
    Open only one VolumeComponent and ParticleSystemModule at a time to avoid clutter

### Version 1.1.13 - Jun 26, 2026
    Upgrade to Unity 6.5.1f1

### Version 1.1.12 - Jun 20, 2026
    Upgrade to Unity 6.5.0f1

### Version 1.1.11 - Mar 10, 2026
    Upgrade to Unity 6.4.6f1

### Version 1.1.10 - Apr 26, 2026
    Upgrade to Unity 6.4.4f1

### Version 1.1.9 - Apr 12, 2026
    Upgrade to Unity 6.4.2f1

### Version 1.1.8 - Apr 02, 2026
    Upgrade to Unity 6.4.1f1

### Version 1.1.7 - Mar 28, 2026
    * on Minimize, allow showing FPS

### Version 1.1.6 - Mar 20, 2026
    Upgrade to Unity 6.4.0f1

### Version 1.1.5 - Mar 20, 2026
    Upgrade to Unity 6.3.11f1
    * Adding Colors to FPS Counter.
    * Making FPS Colors a range.

### Version 1.1.4 - Mar 20, 2026
    Upgrade to Unity 6.3.10f1
    * Make FPS depend on GPU Time as well.
    * Resetting _showUntilRecursion on resetting component.

### Version 1.1.3 - Feb 22, 2026
    Upgrade to Unity 6.3.9f1

### Version 1.1.2 - Feb 12, 2026
    Upgrade to Unity 6.3.8f1

### Version 1.1.1 - Feb 09, 2026
    Upgrade to Unity 6.3.7f1

### Version 1.1.0 - Feb 06, 2026
    Upgrade to Unity 6.3.6f1

### Version 1.0.0 - Jan 23, 2026
    Initial release.

## Legal / Licensing

See Unity Asset Store End User License Agreement (EULA)

---

**Thank you for choosing Device Hierarchy IMGUI. We hope it enhances your Unity projects.**