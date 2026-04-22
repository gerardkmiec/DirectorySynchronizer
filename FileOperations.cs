using System.Security.Cryptography;
using DirectorySynchronizer;

namespace DiretorySynchronizer;

public class FileOperations(Logger logger)
{
    public void CopyFiles(string inputDirectory, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);

        using var md5 = MD5.Create();

        foreach (var file in Directory.GetFiles(inputDirectory))
        {
            var fileName = Path.GetFileName(file);
            var destPath = Path.Combine(outputDirectory, fileName);

            var hashInput = md5.ComputeHash(File.ReadAllBytes(file));

            if (File.Exists(destPath))
            {
                var hashOutput = md5.ComputeHash(File.ReadAllBytes(destPath));

                if (!hashInput.SequenceEqual(hashOutput))
                {
                    File.Copy(file, destPath, true);
                    logger.Log($"Updated: {destPath}");
                }
            }
            else
            {
                File.Copy(file, destPath);
                logger.Log($"Copied: {destPath}");
            }
        }

        foreach (var dir in Directory.GetDirectories(inputDirectory))
        {
            var dirName = Path.GetFileName(dir);
            var newTargetDir = Path.Combine(outputDirectory, dirName);

            CopyFiles(dir, newTargetDir);
        }
    }
    
    public void DeleteFiles(string inputDirectory, string outputDirectory)
    {
        foreach (var file in Directory.GetFiles(outputDirectory))
        {
            var fileName = Path.GetFileName(file);
            var sourcePath = Path.Combine(inputDirectory, fileName);

            if (!File.Exists(sourcePath))
            {
                File.Delete(file);
                logger.Log($"Deleted: {file}");
            }
        }

        foreach (var dir in Directory.GetDirectories(outputDirectory))
        {
            var dirName = Path.GetFileName(dir);
            var sourceSubDir = Path.Combine(inputDirectory, dirName);

            if (!Directory.Exists(sourceSubDir))
            {
                Directory.Delete(dir, true);
                logger.Log($"Deleted dir: {dir}");
            }
            else
            {
                DeleteFiles(sourceSubDir, dir);
            }
        }
    }
}