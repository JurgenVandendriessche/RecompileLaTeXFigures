using System.Diagnostics;

namespace RecompileLaTeXFiguresVsCode
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Get a list of files based on current folder
            var files = GetLaTexFileList(args[args.Length - 1]);

            // For each file in teh directory
            foreach (var file in files)
            {
                // If the file is not a latex draw file...
                if (!IsDrawingFile(file))
                    // Go to the next file
                    continue;

                // Compile the latex file
                CompileLaTeXFile(file);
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

        private static void CompileLaTeXFile(string filePath)
        {
            var process = new Process()
            {
                StartInfo = new ProcessStartInfo()
                {
                    WorkingDirectory = Path.GetDirectoryName(filePath),
                    FileName = "pdflatex.exe",
                    Arguments = $"--max-print-line=10000 -synctex=1 -interaction=nonstopmode -file-line-error {filePath}",
                },
            };
            process.Start();
            process.WaitForExit();
        }
    }
}