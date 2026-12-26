using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Common.FS.Mounting
{
    public class MountManager
    {
        public static void MountPartition(int diskIndex, int partitionIndex, string mountPoint, string name, MountFlags flags)
        {
            IBlockDevice? disk = StorageManager.GetDevice(diskIndex);
            if (disk == null)
            {
                throw new ArgumentException($"No disk found at index {diskIndex}.");
            }
            var partitions = StorageManager.GetPartitions(disk);
            if (partitionIndex < 0 || partitionIndex >= partitions.Count)
            {
                throw new ArgumentException($"Invalid partition index {partitionIndex}.");
            }
            var partition = partitions[partitionIndex];

            if (VfsManager.TryMount(name, partition, flags, mountPoint, out VfsMount? mount))
            {
                Console.WriteLine($"Successfully mounted partition {partitionIndex} of disk {diskIndex} to {mountPoint}.");
            }
            else
            {
                Console.WriteLine($"Failed to mount partition {partitionIndex} of disk {diskIndex} to {mountPoint}.");
            }

            Console.WriteLine($"Mounting partition {partitionIndex} of disk {diskIndex} to {mountPoint}.");
        }

        public static void UnmountPartition(string mountPoint)
        {
            if (VfsManager.TryUnmount(mountPoint))
            {
                Console.WriteLine($"Successfully unmounted partition from {mountPoint}.");
            }
            else
            {
                Console.WriteLine($"Failed to unmount partition from {mountPoint}.");
            }
        }

        public static void ListMountedPartitions()
        {
            var mounts = VfsManager.Mounts;
            Console.WriteLine("Mounted Partitions:");
            foreach (var mount in mounts)
            {
                Console.WriteLine($"Mount Point: {mount.MountPoint}, Flags: {mount.Flags}");
            }
        }


    }
}