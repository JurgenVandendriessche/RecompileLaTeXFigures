using System.Diagnostics;
using System.IO;

namespace RecompileLaTeXFigures
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter folder path with tex files");

            // Get the path to the files
            string? path = Console.ReadLine();

            // Check if the entered value is a valid path
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                // Stop if the path is not valid
                return;

            // Get a list of files
            var files = GetLaTexFileList(path);

            // For each file in teh directory
            foreach (var file in files)
            {
                // If the file is not a latex draw file...
                if (!IsDrawingFile(file))
                    // GO to the next file
                    continue;

                // If compilation fails...
                if (CompileLaTeXFile(file))
                {
                    // Save the color
                    var color = Console.ForegroundColor;

                    // Change the color to green
                    Console.ForegroundColor = ConsoleColor.Green;

                    // Ask if the program should stop
                    Console.WriteLine($"Failed to compile {file}, do you want to stop?");

                    // Change the color back
                    Console.ForegroundColor = color;

                    // Get the response
                    string? response = Console.ReadLine();

                    // If the answer is yes
                    if (response?.ToLower() == "y" || response?.ToLower() == "yes")
                        // Stop
                        break;
                }
            }
        }

        private static string[] GetLaTexFileList(string path)
            => Directory.GetFiles(path, "*.tex", SearchOption.AllDirectories);

        private static bool IsDrawingFile(string filePath)
        {
            // Open the file
            using (var reader = File.OpenText(filePath))
            {
                // Declare string for saving the line
                string? line;

                // Get the next line from the file
                while ((line = reader.ReadLine()) != null)
                {
                    // Skip empty lines and lines that start with a comment with comments
                    if (string.IsNullOrWhiteSpace(line) || line.TrimStart()[0] == '%')
                        continue;

                    // Return true if the line starts with document class and contains standalone, otherwise return false
                    // All latex files start with this
                    return line.StartsWith("\\documentclass") && line.Contains("standalone");
                }
            }

            // Return false
            return false;
        }

        private static bool CompileLaTeXFile(string filePath)
        {
            var process = new Process()
            {
                StartInfo = new ProcessStartInfo()
                {
                    WorkingDirectory = Path.GetDirectoryName(filePath),
                    FileName = "pdflatex.exe",
                    Arguments = $"-interaction=nonstopmode -file-line-error {filePath}",
                }
            };
            process.Start();
            process.WaitForExit();


            return process.ExitCode != 0;
        }
    }
}