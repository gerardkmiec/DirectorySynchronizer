using DirectorySynchronizer;
using DiretorySynchronizer;

var inputDirectory = AskPath("Provide input directory: ");
var outputDirectory = AskPath("Provide output directory: ");
var logDirectory = AskPath("Provide log file directory: ");
var logger = new Logger(Path.Combine(logDirectory, "logs.log"));

Console.Write("Provide execution frequency in seconds: ");
var frequencyInput = Console.ReadLine();

if (!int.TryParse(frequencyInput, out var frequencySeconds) || frequencySeconds <= 0)
{
    Console.WriteLine("Invalid frequency");
}

var fileOperations = new FileOperations(logger);

while (true)
{
    fileOperations.CopyFiles(inputDirectory, outputDirectory);
    fileOperations.DeleteFiles(inputDirectory, outputDirectory);
    Thread.Sleep(frequencySeconds * 1000);
}
string AskPath(string message)
{
    while (true)
    {
        Console.Write(message);
        var path = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(path))
        {
            return path;
        }
        
        Console.WriteLine("Invalid path");
    }
}