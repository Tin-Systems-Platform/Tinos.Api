using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using Cosmos.Kernel.System.FileSystem.Iso9660;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.Graphics;
using Tinos.Api.Common.Graphics.Windows;
using Tinos.Api.Examples.Graphics.Graphics;
using Sys = Cosmos.Kernel.System;

namespace Tinos.Api.Examples.Graphics;

/// <summary>
/// Main kernel class - inherits from Cosmos.Kernel.System.Kernel.
/// </summary>
public class Kernel : Sys.Kernel
{
    private readonly WindowManager windowManager = new WindowManager(screenWidth: 800, screenHeight: 600);
    private Canvas screenCanvas = new Canvas(800, 600);

    protected override void BeforeRun()
    {
        var window = new Window(
            x: 100,
            y: 80,
            width: 240,
            height: 190,
            title: "Example",
            windowContent: new ExampleWindowContent());

        windowManager.OpenWindow(window);
    }

    protected override void Run()
    {
        ConsoleKeyInfo keyInfo = new ConsoleKeyInfo();
        windowManager.HandleInput();
        windowManager.HandleKeyInput(keyInfo); // when a key event is available
        windowManager.RenderAll(screenCanvas);
    }

    private static void mountIso()
    {
        IBlockDevice cdrom = null;

            foreach(IBlockDevice device in StorageManager.Devices)
            {
                if (device is IRemovableMedia { IsReadOnly: true})
                {
                    cdrom = device;
                    break;
                }
            }

            Iso9660FileSystemType iso = new(cdrom);

        if (!VfsManager.RegisterFileSystem("iso", iso)
    || !VfsManager.TryMount("iso", "", MountFlags.None, "/cd", out VfsMount? cd))
            {
                Console.WriteLine("No ISO 9660 volume there.");
                return;
            }

    }
}
