using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

namespace TorrentFree.Services;

// Capture identity from the exclusive creator's handle. Never claim a legacy path by
// looking it up on first use: it might already point at somebody else's file.
internal static class PayloadIdentity
{
    public static string? Read(SafeFileHandle handle)
    {
        if (OperatingSystem.IsWindows())
        {
            if (!GetFileInformationByHandle(handle, out var info) ||
                (info.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0 ||
                (info.IndexHigh | info.IndexLow) == 0) return null;
            return $"win-{info.Volume:x8}-{info.IndexHigh:x8}{info.IndexLow:x8}-{info.CreatedHigh:x8}{info.CreatedLow:x8}";
        }
        if (OperatingSystem.IsLinux() || OperatingSystem.IsAndroid())
        {
            try
            {
                const int atEmptyPath = 0x1000;
                const uint identityFields = 0x100 | 0x800; // STATX_INO | STATX_BTIME
                if (statx(handle, "", atEmptyPath, identityFields, out var stat) == 0 &&
                    (stat.Mask & identityFields) == identityFields && stat.Inode != 0)
                    return $"unix-{stat.DeviceMajor:x}-{stat.DeviceMinor:x}-{stat.Inode:x}-{stat.BirthSeconds:x}-{stat.BirthNanos:x}";
            }
            catch (EntryPointNotFoundException) { } // Older Android libc
            catch (DllNotFoundException) { }
        }
        return null;
    }

    public static bool DeleteIfUnchanged(string path, string? expected)
    {
        if (string.IsNullOrEmpty(expected)) return false;
        if (OperatingSystem.IsWindows())
        {
            // Request DELETE | FILE_READ_ATTRIBUTES on the entry itself, and mark the
            // very same handle for deletion. No second pathname lookup or ACL change.
            using var handle = CreateFileW(Path.GetFullPath(path), 0x10080, FileShare.Read,
                IntPtr.Zero, FileMode.Open, 0x00200000, IntPtr.Zero);
            if (handle.IsInvalid || Read(handle) != expected) return false;
            int delete = 1;
            return SetFileInformationByHandle(handle, 4, ref delete, sizeof(int));
        }
        using var file = File.OpenHandle(path);
        if (Read(file) != expected) return false;
        File.Delete(path);
        return true;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileInformation
    {
        public FileAttributes Attributes;
        public uint CreatedLow, CreatedHigh, AccessLow, AccessHigh, WriteLow, WriteHigh;
        public uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
    }

    [StructLayout(LayoutKind.Explicit, Size = 256)]
    private struct LinuxStat
    {
        [FieldOffset(0)] public uint Mask;
        [FieldOffset(32)] public ulong Inode;
        [FieldOffset(80)] public long BirthSeconds;
        [FieldOffset(88)] public uint BirthNanos;
        [FieldOffset(136)] public uint DeviceMajor;
        [FieldOffset(140)] public uint DeviceMinor;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GetFileInformationByHandle(SafeFileHandle file, out FileInformation info);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern SafeFileHandle CreateFileW(string path, uint access, FileShare share,
        IntPtr security, FileMode mode, uint flags, IntPtr template);

    [DllImport("kernel32.dll")]
    private static extern bool SetFileInformationByHandle(SafeFileHandle file, int type, ref int value, int size);

    [DllImport("libc")]
    private static extern int statx(SafeFileHandle fd, string path, int flags, uint mask, out LinuxStat result);
}
