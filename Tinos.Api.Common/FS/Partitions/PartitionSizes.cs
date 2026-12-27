using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Common.FS.Partitions
{
    /// <summary>
    /// A class to fetch partition sizes. This class is intended to provide functionality for retrieving the sizes of partitions on a disk.
    /// </summary>
    public class PartitionSizes
    {
        /// <summary>
        /// Gets the size of a partition in MegaBytes.
        /// </summary>
        /// <param name="partitionIndex">The index of the partition to retrieve the size for.</param>
        /// <param name="diskIndex">The index of the disk containing the partition.</param>
        /// <param name="showGB">A boolean indicating whether to show the size in GB instead of MB.</param>
        /// <returns>The size of the partition in MegaBytes.</returns>
        /// <exception cref="ArgumentException">Exception thrown when the partition index is invalid.</exception>
        /// <exception cref="ArgumentException">Exception thrown when the disk index is invalid.</exception>
        public string GetPartitionSize(int partitionIndex, int diskIndex, bool showGB)
        {
            IBlockDevice? disk = StorageManager.GetDevice(diskIndex);

            if (disk == null)
            {
                throw new ArgumentException(
                    $"No disk found at index {diskIndex}.");
            }

            var partitions = StorageManager.GetPartitions(disk);

            if (partitionIndex < 0 || partitionIndex >= partitions.Count || partitionIndex == null)
            {
                throw new ArgumentException(
                    $"Invalid partition index {partitionIndex}.");
            }

            var partition = partitions[partitionIndex];


            ulong sizeBytes = checked(partition.BlockCount * partition.BlockSize);
            int sizeInMB = (int)(sizeBytes / (1024 * 1024));

            if (showGB)
            {
                double sizeInGB = (double)sizeBytes / (1024 * 1024 * 1024);
                return $"{sizeInGB:F2} GB";
            }

            return $"{sizeInMB} MB";
        }
    }
}
