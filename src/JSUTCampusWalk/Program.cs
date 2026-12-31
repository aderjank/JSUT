using JSUTCampusWalk; 
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

var gameSettings = GameWindowSettings.Default;
var nativeSettings = new NativeWindowSettings
{
    Title = "JSUT Campus Walk",
    ClientSize = new Vector2i(1280, 720),
    APIVersion = new Version(3, 3),
    Profile = ContextProfile.Core,
    Flags = ContextFlags.ForwardCompatible
};

using var window = new CampusWalkWindow(gameSettings, nativeSettings);
window.Run();
