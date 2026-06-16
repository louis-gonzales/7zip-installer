using System;
using System.Threading.Tasks;

namespace Installer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("===7zip auto installer===");

            var service = new InstallerService(
                "https://www.7-zip.org/a/7z2408-x64.exe",
                "7zip-installer.exe"
            );

            await service.DownloadInstaller();
            await service.RunInstaller();

            Console.WriteLine("Done. ");
        }
    }
}