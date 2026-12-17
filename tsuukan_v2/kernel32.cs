
using System.Runtime.InteropServices;

public static class kernel32
{
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    private static extern int GetPrivateProfileInt(
        string lpAppName,
        string lpKeyName,
        int nDefault,
        string lpFileName
    );

    public static int IniReadKeyInt(
        string filePath,
        string section,
        string key,
        int defaultValue)
    {
        return GetPrivateProfileInt(
            section,
            key,
            defaultValue,
            filePath
        );
    }
}
