using System.Runtime.CompilerServices;

namespace Tinos.Api.Common.FS.IO
{
    /// <summary>
    /// Directory manager class for handling directory operations. This class is intended to provide functionality for managing directories in the file system.
    /// </summary>
    public class DirectoryManager
    {
        /// <summary>
        /// Default mount point to use
        /// </summary>
        public static string MountPoint { get; set; }

        /// <summary>
        /// Sets the mount point for the directory manager. This method allows you to specify the mount point where directories will be managed.
        /// </summary>
        /// <param name="mountPoint">The mount point to use for the directory manager.</param>
        public void SetMountPoint(string mountPoint)
        {
            MountPoint = mountPoint;
        }

        /// <summary>
        /// Gets the current mount point used by the directory manager. This method returns the mount point that has been set for managing directories.
        /// </summary>
        /// <returns>The current mount point used by the directory manager.</returns>
        public string GetMountPoint()
        {
            return MountPoint;
        }

        /// <summary>
        /// Lists files and directories in the specified path.
        /// Relative paths are resolved under the path specified by the mount point.
        /// </summary>
        public static void ListFiles(string path, bool hasColor = false)
        {
            if (string.IsNullOrWhiteSpace(path))
                path = ".";

            string fullPath = MountPoint + "/" + path;

            if (!Directory.Exists(fullPath))
            {
                Console.WriteLine($"Directory not found: {fullPath}");
                return;
            }

            try
            {
                string[] directories = Directory.GetDirectories(fullPath);
                string[] files = Directory.GetFiles(fullPath);

                ConsoleColor previousColor = Console.ForegroundColor;

                try
                {
                    if (hasColor)
                        Console.ForegroundColor = ConsoleColor.DarkBlue;

                    foreach (string dir in directories)
                    {
                        Console.Write(Path.GetFileName(dir));
                        Console.Write("  ");
                    }

                    if (hasColor)
                        Console.ForegroundColor = ConsoleColor.White;

                    foreach (string file in files)
                    {
                        Console.Write(Path.GetFileName(file));
                        Console.Write("  ");
                    }

                    Console.WriteLine();
                }
                finally
                {
                    Console.ForegroundColor = previousColor;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to list directory: {ex.Message}");
            }
        }

        /// <summary>
        /// Prints the contents of a file, similar to the Unix cat command.
        /// Relative paths are resolved under /mnt.
        /// </summary>
        public static void ReadFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No file specified.");
                return;
            }

            string fullPath = ResolvePath(path);

            if (!System.IO.File.Exists(fullPath))
            {
                Console.WriteLine($"File '{path}' doesn't exist.");
                return;
            }

            try
            {
                Console.Write(System.IO.File.ReadAllText(fullPath));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to read file '{path}': {ex.Message}");
            }
        }

        /// <summary>
        /// Resolves a path to its full path.
        /// </summary>
        public static string ResolvePath(string path)
        {
            return Path.GetFullPath(
                Path.IsPathRooted(path)
                    ? path
                    : Path.Combine(MountPoint, path));
        }

        /// <summary>
        /// Creates a directory
        /// </summary>
        /// <param name="path">The path of the directory to create. No need to include the mount point if the path is relative to the main mount point.</param>
        public static void MakeDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No directory specified.");
                return;
            }
            string fullPath = ResolvePath(path);
            try
            {
                Directory.CreateDirectory(fullPath);
                Console.WriteLine($"Directory '{path}' created.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to create directory '{path}': {ex.Message}");
            }
        }

        /// <summary>
        /// Remove directory and all its contents
        /// </summary>
        /// <param name="path">The path of the directory to remove. No need to include the mount point if the path is relative to the main mount point.</param>
        public static void RemoveDirectory(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No directory specified.");
                return;
            }
            string fullPath = ResolvePath(path);
            try
            {
                Directory.Delete(fullPath, true);
                Console.WriteLine($"Directory '{path}' removed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to remove directory '{path}': {ex.Message}");
            }
        }

        /// <summary>
        /// Moves a directory from source to destination
        /// </summary>
        /// <param name="source">The path of the directory to move. No need to include the mount point if the path is relative to the main mount point.</param>
        /// <param name="destination">The path of the destination directory. No need to include the mount point if the path is relative to the main mount point.</param>
        public static void MoveDirectory(string source, string destination)
        {
            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(destination))
            {
                Console.WriteLine("No source or destination specified.");
                return;
            }
            string sourcePath = ResolvePath(source);
            string destinationPath = ResolvePath(destination);
            if (!Directory.Exists(sourcePath))
            {
                Console.WriteLine($"Source directory '{source}' doesn't exist.");
                return;
            }
            try
            {
                Directory.Move(sourcePath, destinationPath);
                Console.WriteLine($"Moved '{source}' to '{destination}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Move failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Renames a directory from source to newName
        /// </summary>
        /// <param name="source">The path of the directory to rename. No need to include the mount point if the path is relative to the main mount point.</param>
        /// <param name="newName">The new name for the directory. Also can act as a path to move the directory to a different location.</param>
        public static void RenameDirectory(string source, string newName)
        {
            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("No source or new name specified.");
                return;
            }
            string sourcePath = ResolvePath(source);
            string destinationPath = Path.Combine(Path.GetDirectoryName(sourcePath) ?? "", newName);
            if (!Directory.Exists(sourcePath))
            {
                Console.WriteLine($"Source directory '{source}' doesn't exist.");
                return;
            }
            try
            {
                Directory.Move(sourcePath, destinationPath);
                Console.WriteLine($"Renamed '{source}' to '{newName}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Rename failed: {ex.Message}");
            }
        }
    }
}
