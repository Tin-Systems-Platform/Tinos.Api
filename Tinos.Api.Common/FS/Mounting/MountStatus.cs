using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Common.FS.Mounting
{
    /// <summary>
    /// Status for mounts
    /// </summary>
    public enum MountStatus
    {
        /// <summary>
        /// The partition is mounted
        /// </summary>
        Mounted,

        /// <summary>
        /// Partition is not mounted
        /// </summary>
        Unmounted
    }
}
