//Switch.cs
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SwitchPro : InputDevice
{
    public static Gamepad m_Controller = null;

    public static Gamepad getController(string layoutFile = null)
    {
        // Read layout from JSON file
        string layout = File.ReadAllText(layoutFile == null ? "Assets/SwitchPro.json" : layoutFile);

        // Overwrite the default layout
        InputSystem.RegisterLayoutOverride(layout, "SwitchProControllerHIDCUSTOM");

        var swpro = Gamepad.current;
        SwitchPro.m_Controller = swpro;
        return swpro;
    }
}
