using System.Numerics;
using SharpHook.Data;

namespace HUDO.Core;

public class ButtonsKeys
{
    public Dictionary<string, KeyCode> directions = [];
    public Dictionary<ButtonType, ButtonKeys> buttons = [];
}

public class Configs
{
    public int default_monitor;
    public int default_gamepad;
    public List<int> window_size = [];

    public Vector2 gamepad_position;
    public int gamepad_radius;
    public int buttons_radius;

    public Dictionary<ButtonType, Vector2> buttons_position = [];
    public ButtonsKeys keys = new();
}
