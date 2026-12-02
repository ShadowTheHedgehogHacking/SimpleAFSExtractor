using AFSLib;
using VGAudio.Containers.Adx;
using VGAudio.Containers.Wave;

public class Program
{
    static int Main(string[] args)
    {
        Console.WriteLine("SimpleAFSExtractor - github.com/shadowthehedgehoghacking");
        Console.WriteLine("Usage: SimpleAFSExtractor [--wav] [--no-index] <filenames of AFS>");
        Console.WriteLine("Example: \"SimpleAFSExtractor PJS.afs\" extracts to \"PJS_extracted\"");

        var wav = args.Contains("--wav");
        var index = !args.Contains("--no-index");
        var files = args.Where(x => x != "--wav" && x != "--no-index").ToArray();

        if (files.Length == 0)
        {
            Console.WriteLine("Invalid arguments");
            return 1;
        }

        var failed = false;
        foreach (var file in files)
        {
            try
            {
                if (!Extract(Path.GetFullPath(file), wav, index))
                    failed = true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed to extract " + file);
                Console.WriteLine(e);
                failed = true;
            }
        }

        Console.WriteLine(failed ? "Finished with errors" : "Finished");
        return failed ? 1 : 0;
    }

    static bool Extract(string file, bool wav, bool index)
    {
        if (!File.Exists(file) || !AfsArchive.TryFromFile(File.ReadAllBytes(file), out var afs))
        {
            Console.WriteLine(file + " AFS file not found");
            return false;
        }

        var folder = Path.ChangeExtension(file, null) + "_extracted";
        Directory.CreateDirectory(folder);

        var success = true;
        for (int i = 0; i < afs.Files.Count; i++)
        {
            var data = afs.Files[i].Data;
            var name = string.Join('_', (afs.Files[i].Name ?? "").Split(Path.GetInvalidFileNameChars()));
            if (index || name == "")
                name = i + "_" + name;

            if (wav && name.EndsWith(".adx", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    data = new WaveWriter().GetFile(new AdxReader().Read(data));
                    name = Path.ChangeExtension(name, ".wav");
                }
                catch (Exception e)
                {
                    Console.WriteLine("Failed to convert " + name + ": " + e.Message);
                    success = false;
                }
            }
            File.WriteAllBytes(Path.Combine(folder, name), data);
        }
        return success;
    }
}
