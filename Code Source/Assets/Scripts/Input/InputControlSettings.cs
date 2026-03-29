using System;
using System.Collections.Generic;

[Serializable]
public class InputControlSettings
{
    public float mouseSensitivityX = 0.15f;
    public float mouseSensitivityY = 0.15f;
    public float gamepadSensitivityX = 4f;
    public float gamepadSensitivityY = 4f;
    public bool  invertX = false;
    public bool  invertY = false;
    public float deadzone = 0.1f;

    public string preferredControlScheme = "Keyboard&Mouse";

    public List<BindingOverrideEntry> bindingOverrides = new List<BindingOverrideEntry>();

    [Serializable]
    public class BindingOverrideEntry
    {
        public string key;
        public string effectivePath;
    }
}
