using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

public class InstallerService
{
    private readonly string _url;
    private readonly string _fileName;

    public InstallerService(string url, string fileName)
    {
        _url = url;
        _fileName = fileName;
    }

    public async Task DownloadInstaller()
    {
        if (File.Exists(_fileName))
        {
            Console.WriteLine("Installer already exists, skipping download");
            return;
        }

        Console.WriteLine("Downloading installer. . . ");

        using var client = new HttpClient();
        var bytes = await client.GetByteArrayAsync(_url);
        await File.WriteAllBytesAsync(_fileName, bytes);

        Console.WriteLine("Download complete. ");

    }

    public async Task RunInstaller()
    {
        Console.WriteLine("Running installer silently. . . ");

        string args = "/S"; //7zip silent flag
    
        var psi = new ProcessStartInfo
        {
            FileName = _fileName,
            Arguments = args,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process { StartInfo = psi };

        process.Start();

        string output = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();

        process.WaitForExit();

        Console.WriteLine(output);

        if (!string.IsNullOrWhiteSpace(error))
        {
            Console.WriteLine("Installer errors:");
            Console.WriteLine(error);

        }
    }
}
