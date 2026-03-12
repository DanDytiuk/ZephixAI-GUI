using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AI_Companion_GUI
{
    // The enumeration of system`s directories
    public enum SystemDirectories
    {
        WindowsDirectory,        // C:\Windows
        ProgramFiles,            // C:\Program Files
        ProgramFilesx86,         // C:\Program Files (x86)
        System32,                // C:\Windows\System32
        TempDirectory,           // C:\Users\{user}\AppData\Local\Temp
        HomeDirectory,           // /home/{user}
        BinDirectory,            // /bin
        SbinDirectory,           // /sbin
        VarDirectory,            // /var
        EtcDirectory,            // /etc
        TmpDirectory             // /tmp
    }
    // Class that has methods to find files by their names or extensions
    public class FindFiles
    {
        List<string> diskNames = DiskInfo.GetDiskNames(); // all disks in the current device
        private DirectoryInfo directoryInfo = null; // the info about the certain direct

        static private HashSet<string> systemPaths = new HashSet<string>(
    Enum.GetValues(typeof(SystemDirectories))
    .Cast<SystemDirectories>()
    .Select(dir =>
    {
        string path;

        switch (dir)
        {
            case SystemDirectories.WindowsDirectory:
                path = @"C:\Windows";
                break;

            case SystemDirectories.ProgramFiles:
                path = @"C:\Program Files";
                break;

            case SystemDirectories.ProgramFilesx86:
                path = @"C:\Program Files (x86)";
                break;

            case SystemDirectories.System32:
                path = @"C:\Windows\System32";
                break;

            case SystemDirectories.TempDirectory:
                path = Path.GetTempPath();
                break;

            case SystemDirectories.HomeDirectory:
                path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "home");
                break;

            case SystemDirectories.BinDirectory:
                path = "/bin";
                break;

            case SystemDirectories.SbinDirectory:
                path = "/sbin";
                break;

            case SystemDirectories.VarDirectory:
                path = "/var";
                break;

            case SystemDirectories.EtcDirectory:
                path = "/etc";
                break;

            case SystemDirectories.TmpDirectory:
                path = "/tmp";
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(dir), dir, null);
        }

        return Path.GetFullPath(path);
    })
);
        // Search by name
        private static void Search(DirectoryInfo dr, string name)
        {
            try
            {
                // Check all files in the current direct
                FileInfo[] fi = dr.GetFiles();
                foreach (FileInfo info in fi)
                {
                    if (string.Equals(Path.GetFileNameWithoutExtension(info.Name), name, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(info.FullName); 
                    }
                }
            }
            catch (UnauthorizedAccessException) { return; }
            catch (DirectoryNotFoundException) { return; }

            try
            {
                DirectoryInfo[] dirs = dr.GetDirectories();
                // Check next direct if it is not system
                foreach (DirectoryInfo directoryInfo in dirs)
                {
                    if (!systemPaths.Contains(Path.GetFullPath(directoryInfo.FullName)))
                    {
                        Search(directoryInfo, name);
                    }
                }
            }
            catch (UnauthorizedAccessException) { return; }
        }
        private static void Search(DirectoryInfo dr, Regex file)
        {
            try
            {
                // Check all files in the current direct
                FileInfo[] fi = dr.GetFiles();
                foreach (FileInfo info in fi)
                {
                    if (file.IsMatch(info.Name))
                    {
                        Console.WriteLine(info.FullName);
                    }
                }
            }
            catch (UnauthorizedAccessException) { return; }
            catch (DirectoryNotFoundException) { return; }

            try
            {
                DirectoryInfo[] dirs = dr.GetDirectories();
                // Check next direct if it is not system
                foreach (DirectoryInfo directoryInfo in dirs)
                {
                    if (!systemPaths.Contains(Path.GetFullPath(directoryInfo.FullName)))
                    {
                        Search(directoryInfo, file);
                    }
                }
            }
            catch (UnauthorizedAccessException) { return; }
        }
        //public delegate void FindFile(string name);
        static public void FindFilesByType(string type)
        {
            Regex file = new Regex($@".*{Regex.Escape(type)}$"); // pattern that only provides an extension of a file
            // Check for all disks in the current device
            foreach (string diskName in DiskInfo.GetDiskNames())
            {
                Console.WriteLine(diskName);
                DirectoryInfo dr = new DirectoryInfo($@"{diskName}");
                Search(dr, file);
            }
            
        }
        static public void FindFilesByName(string name)
        {
            // Check for all disks in the current device
            foreach (string diskName in DiskInfo.GetDiskNames())
            {
                Console.WriteLine(diskName);
                DirectoryInfo dr = new DirectoryInfo($@"{diskName}");
                Search(dr, name);
            }

        }

    }
}