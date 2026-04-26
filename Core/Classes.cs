using System.Numerics;
using Raylib_cs;
using SharpHook.Data;

namespace HUDO.Core;

public class ButtonKeys
{
    public KeyCode key;
    public GamepadButton btn;
}

public class Button(Vector2 postition, ButtonKeys keys, ButtonType type)
{
    public ButtonKeys keys = keys;
    public Vector2 position = postition;
    public ButtonType type = type;
    public bool active = false;
}

public class Device
{
    public DeviceType t_device = DeviceType.Keyboard;
    public List<Button> buttons = [];
    public Vector2 joystick = new();
}
