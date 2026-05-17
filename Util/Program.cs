using Shared.Util;
using System.Text.Json;
using Util;

const string DataPath = "C:\\Users\\vipfe\\Desktop\\Documents\\Projects\\blazor-deploy\\Util\\data.json";

// Passive
static bool SaveData(ref RunModel run)
{
    string json = JsonSerializer.Serialize(run);
    File.WriteAllText(DataPath, json);
    return true;
}

// Active
static bool FindPreviousRun(ref RunModel currentRun)
{
    string json = File.ReadAllText(DataPath);
    var run = JsonSerializer.Deserialize<RunModel>(json, JsonOptions.Options);

    if (run != null && run.IsCorrect())
    {
        Console.WriteLine($"Previous run detected: \n{run}\n Do you want to use it? [y/n] (Default: y)");
        if (CheckYes('y'))
        {
            currentRun = run;
        }
    }
    return true;
}
static bool AddPaths(ref RunModel run)
{
    Console.WriteLine("Write relative path: ");
    if (CheckPath(out string relative) == false) return false;


    Console.WriteLine("Write path to images: ");
    if (CheckPath(out string path) == false) return false;

    var dir = Directory.GetFiles(path);

    Console.WriteLine($"Found {dir.Length} files. Output them? [y/n] (default: n)");

    if (CheckYes('n'))
    {
        Array.ForEach(dir, f => Console.WriteLine(Path.GetFileName(f)));
    }

    run.RelativePath = relative;
    run.ImagesPath = path;
    return true;
}

static string GenerateJson(ref RunModel run, int count)
{
    string result = "\"data\": [\n";
    Random rnd = new();
    string[] dir = Directory.GetFiles(run.ImagesPath);
    var imgs = dir.Where(FileExtension.IsImage);
    var resultImgs = imgs.Shuffle().Take(count < 0 ? imgs.Count() : count);

    foreach (var img in resultImgs)
    {
        result += "\t\"";
        result += Path.GetRelativePath(run.RelativePath, img).Replace("\\", "\\\\");
        result += "\",\n";
    }

    result = result.Remove(result.Length - 2, 1);
    result += "]";

    return result;
}

// Checks
static bool ProcessAllChecks(ref RunModel run, out int count)
{
    count = 0;
    if (FindPreviousRun(ref run) == false) return false;
    if (run.IsCorrect() == false && AddPaths(ref run) == false) return false;

    Console.WriteLine("\nWrite images count: ");
    string countStr = Console.ReadLine() ?? "";
    if (int.TryParse(countStr, out count) == false) return false;
    return true;
}
static bool CheckPath(out string path)
{
    var output = Console.ReadLine();

    if(output == null || Directory.Exists(output) == false)
    {
        path = "";
        return false;
    }

    path = output;
    return true;
}
static bool CheckYes(char defaultChar)
{
    var k = char.MinValue;
    while (k == char.MinValue)
    {
        k = Console.ReadKey().KeyChar;
    }

    if (k != 'y' && k != 'n') k = defaultChar;
    Console.WriteLine();
    return k == 'y';
}


RunModel currentRun = new();

if (ProcessAllChecks(ref currentRun, out int count) == false) return;

string output = GenerateJson(ref currentRun, count);

Console.WriteLine("\nOUTPUT:\n");
Console.WriteLine(output);
Console.WriteLine("\n(Press enter to close)");

if (SaveData(ref currentRun) == false) return;

Console.ReadLine();