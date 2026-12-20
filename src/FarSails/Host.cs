using System;
using System.Runtime.InteropServices;

namespace FarSails;

internal static class Host
{
    // Whether the game runs under Wine on a Mac. Windows' own ntdll has no such export.
    public static bool IsMac()
    {
        try
        {
            wine_get_host_version(out var system, out _);
            return Marshal.PtrToStringAnsi(system) == "Darwin";
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }

    [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void wine_get_host_version(out IntPtr system, out IntPtr release);
}
