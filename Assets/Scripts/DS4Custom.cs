using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class DS4Custom
{
    // Gyroscope
    public static ButtonControl gyroX = null;
    public static ButtonControl gyroY = null;
    public static ButtonControl gyroZ = null;

    public static Gamepad m_Controller = null;

    public static Gamepad GetController(string layoutFile = null)
    {
        /* Read layout from JSON file */
        string layout = File.ReadAllText(layoutFile == null ? "Assets/DS4.json" : layoutFile);

        /* Overwrite the default layout */
        InputSystem.RegisterLayoutOverride(layout, "DualShock4GamepadHIDCUSTOM");

        var ds4 = Gamepad.current;
        m_Controller = ds4;
        BindControls(m_Controller);

        return m_Controller;
    }

    /// <summary>Assigns controls from JSON layout file to static variables.</summary>
    /// <param name="ds4">: Gamepad to get buttons from.</param>
    private static void BindControls(Gamepad ds4)
    {
        gyroX = ds4.GetChildControl<ButtonControl>("gyro X 20");
        gyroY = ds4.GetChildControl<ButtonControl>("gyro Y 22");
        gyroZ = ds4.GetChildControl<ButtonControl>("gyro Z 24");
    }

    /// <summary>Transforms gyroscope rotation to quaternion rotation.</summary>
    /// <param name="scale">Scale factor of the gyroscope</param>
    /// <returns></returns>
    public static Quaternion GetRotation(float scale = 1)
    {
        float x = ProcessRawData(gyroX.ReadValue()) * scale;
        float y = ProcessRawData(gyroY.ReadValue()) * scale;
        float z = -ProcessRawData(gyroZ.ReadValue()) * scale;
        return Quaternion.Euler(x, y, z);
    }

    /// <summary>Wraps data in range [-0.5, 0.5].</summary>
    /// <param name="data">Data to wrap</param>
    /// <returns>Wrapped data</returns>
    private static float ProcessRawData(float data)
    {
        return data > 0.5 ? 1 - data : -data;
    }
}
