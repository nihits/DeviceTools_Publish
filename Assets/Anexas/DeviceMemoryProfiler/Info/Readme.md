# Device Memory Profiler PRO

**Version:** 2.0.4
**Unity Compatibility:** Unity 2022.3 LTS or higher

## Overview

Shows a list of all Unity Objects and how much memory they consume on the target device.
Works with both new and old input systems.

## Features

* See list of all Unity objects in a list or specific type of Unity Objects,
  such as Texture, Texture2D, Mesh, Renderer, SkinnedMeshRenderer, Material, 
  Shader, ComputeShader, Component, MonoBehaviour, or any custom object in the project extending from Unity Object.
* The lists are by default sorted by their memory size. You may optionally sort them by name. The list view is scrollable.
  Use scrollbars to see beyond the visible window.
* Navigate through multiple pages using arrow keys or type in the desired page number.

## Getting Started

1.  **Importing the Package:**
    *   Open your Unity project.
    *   Go to `Window > Package Manager`.
    *   Navigate to "My Assets," find "Device Memory Profiler PRO," and click "Download" then "Import."

2.  **Initial Setup:**
    *   To see the list set the boolean Anexas.DeviceTools.DeviceMemoryProfiler.Instance.Show to true on any event in the project.
    *   To see an example open the /Anexas/DeviceMemoryProfiler/Examples/Pipelines/URP/ScenesTestDeviceMemoryProfilerSceneURP scene and tap on the Sphere.

3.  **Basic Usage:**
    *   A panel will open up showing the memory profiler setup. If you click on Check button you will see in a list all unity objects in the scene sorted by memory.
    *   To remove the window click on the red button in the top left corner of the window or set the flag Anexas.DeviceTools.DeviceMemoryProfiler.Instance.Show to false anywhere in the project.
    *   You may also minimize the panel by pressing yellow button.

## Advanced Usage / Customization
    *   You can see any particular type of unity object by specifying its name (with package such as UnityEngine.Texture2D) in the first TextBox, 
        and its module name in the second text box. The module name for most common unity objects is "UnityEngine.CoreModule". 
        For monobehaviour classes written by you, you may enter "Assembly-CSharp" for the module.

## Requirements
    *   Unity 2022.3+
    *   Works with New as well as old Input System.
    *   At this time the product is meant to be used as is and customization or editing is not available.

## Troubleshooting
    *   When New Input System is downloaded but PlayerSettings->OtherSettings->ActiveInputHandling is set to Input Manager (Old), you may need to restart the editor more than once. 
    *   When entering text in the text boxes, you may have to press enter and complete the edit before pressing the Check button for the list to update.
    *   For best usage use only pagesize of upto 100 items in the list.

## Known Issues
    *   Table Headers dont scroll horizontally with the columns.

## Support
For any questions, issues, feature requests, please contact me at nihits@yahoo.com.

## Release Notes

### Version 2.0.4 - Dec 05, 2026
    Upgrade to Unity 6.6.12f1
### Version 2.0.3 - Nov 06, 2026
    Upgrade to Unity 6.6.8f1
### Version 2.0.2 - Oct 01, 2026
    Upgrade to Unity 6.6.4f1
### Version 2.0.1 - Sep 25, 2026
    Upgrade to Unity 6.6.3f1
### Version 2.0.0 - Sep 19, 2026
    Initial release.

## Legal / Licensing

See Unity Asset Store End User License Agreement (EULA)

---

**Thank you for choosing Device Memory Profiler PRO. We hope it enhances your Unity projects.**