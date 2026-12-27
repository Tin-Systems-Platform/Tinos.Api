using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Common.FS.Disk
{
    /// <summary>
    /// Information about a disk drive.
    /// 
    /// <br/>
    /// This class provides information about a disk drive, such as its size, available space, and other details.
    /// </summary>
    public class DiskInfo
    {
        /// <summary>
        /// Gets the type of the disk at the specified index.
        /// For example, it can return "GPT" for GUID Partition Table disks or "MBR" for Master Boot Record disks.
        /// </summary>
        /// <param name="diskIndex">The index of the disk to retrieve the type for.</param>
        /// <returns>A string representing the type of the disk.</returns>
        /// <exception cref="ArgumentException">Exception thrown when the disk index is invalid.</exception>
        public string GetDiskType(int diskIndex)
        {
            IBlockDevice? disk = StorageManager.GetDevice(diskIndex);

            if (disk == null)
            {
                throw new ArgumentException($"No disk found at index {diskIndex} or disk index is invalid.");
            }

            return $"{(Gpt.IsGpt(disk) ? "GPT" : Mbr.IsMbr(disk) ? "MBR" : "Unknown")}";

        }

        /// <summary>
        /// Gets the disk size in MegaBytes
        /// </summary>
        /// <param name="diskIndex">The disk index. e.g 0</param>
        /// <returns> The disk size in MegaBytes. </returns>
        /// <exception cref="ArgumentException">Exception thrown when the disk index is invalid.</exception>
        public string GetDiskSize(int diskIndex)
        {
            IBlockDevice? disk = StorageManager.GetDevice(diskIndex);

            if (disk == null)
            {
                throw new ArgumentException($"No disk found at index {diskIndex} or disk index is invalid.");
            }

            ulong sizeBytes = checked(disk.BlockCount * disk.BlockSize);

            int sizeInMB = (int)(sizeBytes / (1024 * 1024));

            return $"{sizeInMB} MB";
        }

        /// <summary>
        /// Gets disk number of all disks in the system. This method returns the total number of disks available in the system.
        /// </summary>
        /// <returns>The number of disks in the system.</returns>
        public int GetDiskCount()
        {
            return StorageManager.DeviceCount;
        }
    }
}
