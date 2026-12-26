using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Common.FS.Mounting
{
    /// <summary>
    /// Manages the mounting and unmounting of partitions on disks.
    /// Also provides functionality to list currently mounted partitions.
    /// </summary>
    public class MountManager
    {
        /// <summary>
        /// Mounts a partition from a specified disk to a given mount point with the provided name and flags.
        /// </summary>
        /// <param name="diskIndex">Index of the disk containing the partition to mount.</param>
        /// <param name="partitionIndex">Index of the partition to mount.</param>
        /// <param name="mountPoint">The mount point where the partition will be mounted.</param>
        /// <param name="name">The name of the partition.</param>
        /// <param name="flags">The flags to use when mounting the partition.</param>
        /// <exception cref="ArgumentException">if the disk or partition index is invalid.</exception>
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

        /// <summary>
        /// Unmount a partition
        /// </summary>
        /// <param name="mountPoint">where partition is mounted</param>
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

        /// <summary>
        /// Lists all currently mounted partitions
        /// </summary>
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