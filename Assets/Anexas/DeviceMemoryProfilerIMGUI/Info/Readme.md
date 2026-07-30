# Device Memory Profiler IMGUI

**Version:** 1.2.0
**Unity Compatibility:** Unity 2021.3 LTS or higher

## Overview

Shows a list of all Unity Objects and how much memory they consume on the target device.

## Features

* See list of either all Unity objects type in one list or specific Unity Object,
  such as Texture, Texture2D, Mesh, Renderer, SkinnedMeshRenderer, Material, 
  Shader, ComputeShader, Component, MonoBehaviour, or any custom object in the project extending from Unity Object.
* The lists are by default sorted by their memory size. You may optionally sort them by name. The list view is scrollable. Use scrollbars to see beyond the visible window.
* Navigate through multiple pages using arrow keys or type in the desired page number.

## Getting Started

1.  **Importing the Package:**
    *   Open your Unity project.
    *   Go to `Window > Package Manager`.
    *   Navigate to "My Assets," find "Device Memory Profiler IMGUI," and click "Download" then "Import."
2.  **Initial Setup:**
    *   To see the list set the flag Anexas.DeviceToolsIMGUI.DeviceMemoryProfilerIMGUI.Instance.Show to true anywhere in the project;
    *   To remove the list set the flag Anexas.DeviceToolsIMGUI.DeviceMemoryProfilerIMGUI.Instance.Show to false anywhere in the project;

3.  **Basic Usage:**
    *   By default on clicking Check button you will see all unity objects in the scene sorted by memory

## Advanced Usage / Customization
    *   You can see any particular type of unity object by specifying its name (with package such as UnityEngine.Texture2D) in the first TextBox, 
        and its module name in the second text box. The module name for most common unity objects is "UnityEngine.CoreModule". 
        For monobehaviour classes written by you, you may enter "Assembly-CSharp" for the module.

## Requirements

*   Unity 2021.3+
*   Edit > Project Settings > Player > Other Settings > Active Input Handling should be set to 'Input Manager (Old)' or 'Both' and not 'Input System Package (New)'.

## Troubleshooting

*   **[Table Headers dont scroll horizontally with the columns.]:** [Scroll back to column 0]

## Support

For any questions, issues, or feature requests, documentation update, please contact me at nihits@yahoo.com.

## Release Notes

### Version 1.2.0 - Jul 30, 2026
    Renamed to DeviceMemoryProfilerIMGUI

### Version 1.1.15 - Jul 30, 2026
    Upgrade to Unity 6.5.6f1

### Version 1.1.14 - Jul 13, 2026
    Upgrade to Unity 6.5.3f1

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
### Version 1.1.6 - Mar 20, 2026
    Upgrade to Unity 6.4.0f1

### Version 1.1.5 - Mar 20, 2026
    Upgrade to Unity 6.3.11f1

### Version 1.1.4 - Mar 20, 2026
    Upgrade to Unity 6.3.10f1

### Version 1.1.3 - Feb 22, 2026
    Upgrade to Unity 6.3.9f1

### Version 1.1.2 - Feb 12, 2026
    Upgrade to Unity 6.3.8f1

### Version 1.1.1 - Feb 09, 2026
    Upgrade to Unity 6.3.7f1

### Version 1.1.0 - Feb 06, 2026
    Initial release.

## Legal / Licensing

See Unity Asset Store End User License Agreement (EULA)

---

**Thank you for choosing Device Memory Profiler IMGUI. We hope it enhances your Unity projects.**