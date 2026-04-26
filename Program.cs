using Newtonsoft.Json;
using System.Numerics;
using SharpHook.Data;
using SharpHook;
using Raylib_cs;

using HUDO.Core;
namespace HUDO;

internal static class Program
{
    static readonly string HomePath = Environment.GetEnvironmentVariable("HOME") ?? ".";
    static readonly string DefaultPath = $"{HomePath}/HUDO.json";

    static readonly EventLoopGlobalHook hook = new();
    static readonly HashSet<KeyCode> lastkeys = [];
    static readonly Device device = new();
    static Configs configs = new();

    static void ReadConfig()
    {
        if (!File.Exists(DefaultPath))
            File.Copy("assets/default.json", DefaultPath);

        configs = JsonConvert.DeserializeObject<Configs>(File.ReadAllText(DefaultPath)) ?? throw new Exception("Can't read the config file...");
    }

    public static void InitOverlay()
    {
        ReadConfig();
        Raylib.SetConfigFlags(ConfigFlags.TransparentWindow | ConfigFlags.UndecoratedWindow | ConfigFlags.TopmostWindow);
        Raylib.InitWindow(configs.window_size[0], configs.window_size[1], "HUDOverlay");
        Raylib.SetTargetFPS(60);

        Raylib.SetWindowPosition(
            Raylib.GetMonitorWidth(0) - configs.window_size[0],
            Raylib.GetMonitorHeight(0) - configs.window_size[1]
        );
        hook.KeyReleased += (s, e) => lastkeys.Remove(e.Data.KeyCode);
        hook.KeyPressed += (s, e) => lastkeys.Add(e.Data.KeyCode);
        hook.RunAsync();

        foreach (ButtonType b_type in Enum.GetValues(typeof(ButtonType)))
        {
            device.buttons.Add(new(
                configs.buttons_position[b_type],
                configs.keys.buttons[b_type],
                b_type
            ));
        }
    }

    public static void UpdateOverlay()
    {
        device.t_device = Raylib.IsGamepadAvailable(configs.default_gamepad) ? DeviceType.Joystick : DeviceType.Keyboard;
        switch (device.t_device)
        {
            case DeviceType.Joystick:
                device.joystick = new(
                    Raylib.GetGamepadAxisMovement(0, GamepadAxis.RightX),
                    Raylib.GetGamepadAxisMovement(0, GamepadAxis.RightY)
                );

                foreach (var btn in device.buttons)
                {
                    if (Raylib.IsGamepadButtonDown(0, btn.keys.btn))
                    {
                        btn.active = true;
                        continue;
                    }
                    btn.active = false;
                }
                break;

            case DeviceType.Keyboard:
                device.joystick = Vector2.Zero;
                if (lastkeys.Contains(configs.keys.directions["up"]))
                    device.joystick.Y = -1;

                if (lastkeys.Contains(configs.keys.directions["down"]))
                    device.joystick.Y = 1;

                if (lastkeys.Contains(configs.keys.directions["left"]))
                    device.joystick.X = -1;

                if (lastkeys.Contains(configs.keys.directions["right"]))
                    device.joystick.X = 1;

                foreach (Button btn in device.buttons)
                {
                    if (lastkeys.Contains(btn.keys.key))
                    {
                        btn.active = true;
                        continue;
                    }
                    btn.active = false;
                }
                break;
        }
    }

    public static void DrawOverlay()
    {
        Vector2 end_v = new(
            configs.gamepad_position.X + device.joystick.X * configs.gamepad_radius,
            configs.gamepad_position.Y + device.joystick.Y * configs.gamepad_radius);

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Blank);

        Raylib.DrawCircleLinesV(configs.gamepad_position, configs.gamepad_radius, Color.White);
        Raylib.DrawCircleV(end_v, configs.gamepad_radius / 2, Color.White);

        foreach (var btn in device.buttons)
        {
            Color text_color = btn.active ? Color.Black : Color.White;
            int m_label = Raylib.MeasureText($"{btn.type}", 20);

            Raylib.DrawCircleLinesV(btn.position, configs.buttons_radius, Color.White);
            if (btn.active)
                Raylib.DrawCircleV(btn.position, configs.buttons_radius - 5, Color.White);

            Raylib.DrawText(
                $"{btn.type}",
                (int)(btn.position.X - m_label / 2),
                (int)(btn.position.Y - m_label / 2.5),
                20, text_color
            );
        }

        Raylib.EndDrawing();
    }

    [STAThread]
    public static void Main()
    {
        InitOverlay();
        while (!Raylib.WindowShouldClose())
        {
            UpdateOverlay();
            DrawOverlay();
        }

        Raylib.CloseWindow();
        hook.Dispose();
    }
}
