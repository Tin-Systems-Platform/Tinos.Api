using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Common.FS.IO
{
    public class FileManager
    {
        /// <summary>
        /// Delete a file
        /// </summary>
        /// <param name="path">The path of the file to delete. No need to include the mount point if the path is relative to the main mount point.</param>
        public static void DeleteFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No file specified.");
                return;
            }
            string fullPath = DirectoryManager.ResolvePath(path);
            try
            {
                System.IO.File.Delete(fullPath);
                Console.WriteLine($"File '{path}' removed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to remove file '{path}': {ex.Message}");
            }
        }
        /// <summary>
        /// Moves a file from source to destination
        /// </summary>
        /// <param name="source">The path of the file to move. No need to include the mount point if the path is relative to the main mount point.</param>
        /// <param name="destination">The path of the destination file. No need to include the mount point if the path is relative to the main mount point.</param>
        public static void MoveFile(string source, string destination)
        {
            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(destination))
            {
                Console.WriteLine("No source or destination specified.");
                return;
            }
            string sourcePath = DirectoryManager.ResolvePath(source);
            string destinationPath = DirectoryManager.ResolvePath(destination);
            if (!System.IO.File.Exists(sourcePath))
            {
                Console.WriteLine($"Source file '{source}' doesn't exist.");
                return;
            }
            try
            {
                System.IO.File.Move(sourcePath, destinationPath);
                Console.WriteLine($"Moved '{source}' to '{destination}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Move failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Rename a file. Can also be used to move a file to a different location by providing a new path in the newName parameter.
        /// </summary>
        /// <param name="source">The path of the file to rename. No need to include the mount point if the path is relative to the main mount point.</param>
        /// <param name="newName">The new name for the file. Also can act as a path to move the file to a different location.</param>
        public static void RenameFile(string source, string newName)
        {
            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("No source or new name specified.");
                return;
            }
            string sourcePath = DirectoryManager.ResolvePath(source);
            string destinationPath = Path.Combine(Path.GetDirectoryName(sourcePath) ?? "", newName);
            if (!System.IO.File.Exists(sourcePath))
            {
                Console.WriteLine($"Source file '{source}' doesn't exist.");
                return;
            }
            try
            {
                System.IO.File.Move(sourcePath, destinationPath);
                Console.WriteLine($"Renamed '{source}' to '{newName}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Rename failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a file
        /// </summary>
        /// <param name="path">Path to the file and include the file name</param>
        public static void MakeFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("No file specified.");
                return;
            }
            string fullPath = DirectoryManager.ResolvePath(path);
            try
            {
                using (System.IO.File.Create(fullPath)) { }
                Console.WriteLine($"File '{path}' created.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to create file '{path}': {ex.Message}");
            }
        }
    }
}
