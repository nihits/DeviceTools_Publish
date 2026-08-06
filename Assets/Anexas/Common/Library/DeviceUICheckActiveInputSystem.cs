using System;

namespace Anexas.DeviceTools
{
    public class DeviceUICheckActiveInputSystem
    {
        public static bool IsNewInputSystemActive()
        {
#if ENABLE_INPUT_SYSTEM
            return true;
#else
            return false;
#endif
        }
    }
}
