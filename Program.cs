using OpenTK.Windowing.Desktop;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;

class Program
{
    static void Main(string[] args)
    {
        var nativeWindowSettings = new NativeWindowSettings()
        {
            Size = new Vector2i(800, 600),
            Title = "OpenTK Rectangle",
        };

        using (var window = new RectangleWindow(GameWindowSettings.Default, nativeWindowSettings))
        {
            window.Run();
        }
    }
}
