using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FileNameShortener
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // If command line arguments are provided, use console mode
            if (args.Length > 0)
            {
                RunConsoleMode(args);
                return;
            }

            // Otherwise, launch GUI
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        static void RunConsoleMode(string[] args)
        {
            Console.WriteLine("File Name Shortener Tool");
            Console.WriteLine("========================");
            
            string directory = args.Length > 1 ? args[1] : Directory.GetCurrentDirectory();
            
            if (!Directory.Exists(directory))
            {
                Console.WriteLine($"Directory not found: {directory}");
                return;
            }
            
            switch (args[0].ToLower())
            {
                case "truncate":
                    int maxLength = args.Length > 2 ? int.Parse(args[2]) : 50;
                    TruncateFileNames(directory, maxLength);
                    break;
                case "remove-spaces":
                    RemoveSpaces(directory);
                    break;
                case "remove-special":
                    RemoveSpecialCharacters(directory);
                    break;
                case "number":
                    NumberFiles(directory);
                    break;
                case "clean":
                    CleanFileNames(directory);
                    break;
                default:
                    ShowHelp();
                    break;
            }
        }
        
        static void ShowHelp()
        {
            Console.WriteLine("Usage: FileNameShortener.exe <command> [directory] [options]");
            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("  truncate [maxLength]  - Truncate file names to specified length (default: 50)");
            Console.WriteLine("  remove-spaces        - Replace spaces with underscores");
            Console.WriteLine("  remove-special       - Remove special characters");
            Console.WriteLine("  number              - Add sequential numbers to file names");
            Console.WriteLine("  clean               - Apply all cleaning operations");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  FileNameShortener.exe truncate C:\\MyFiles 30");
            Console.WriteLine("  FileNameShortener.exe remove-spaces");
            Console.WriteLine("  FileNameShortener.exe clean C:\\Documents");
        }  
      
        static void TruncateFileNames(string directory, int maxLength)
        {
            Console.WriteLine($"Truncating file names to {maxLength} characters in: {directory}");
            
            var files = Directory.GetFiles(directory);
            int renamed = 0;
            
            foreach (string filePath in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string extension = Path.GetExtension(filePath);
                string directoryPath = Path.GetDirectoryName(filePath);
                
                if (fileName.Length > maxLength)
                {
                    string newFileName = fileName.Substring(0, maxLength);
                    string newFilePath = Path.Combine(directoryPath, newFileName + extension);
                    
                    // Handle duplicates
                    int counter = 1;
                    while (File.Exists(newFilePath))
                    {
                        string numberedName = $"{newFileName}_{counter}";
                        newFilePath = Path.Combine(directoryPath, numberedName + extension);
                        counter++;
                    }
                    
                    try
                    {
                        File.Move(filePath, newFilePath);
                        Console.WriteLine($"Renamed: {Path.GetFileName(filePath)} -> {Path.GetFileName(newFilePath)}");
                        renamed++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error renaming {filePath}: {ex.Message}");
                    }
                }
            }
            
            Console.WriteLine($"Renamed {renamed} files.");
        }
        
        static void RemoveSpaces(string directory)
        {
            Console.WriteLine($"Removing spaces from file names in: {directory}");
            
            var files = Directory.GetFiles(directory);
            int renamed = 0;
            
            foreach (string filePath in files)
            {
                string fileName = Path.GetFileName(filePath);
                string newFileName = fileName.Replace(" ", "_");
                
                if (fileName != newFileName)
                {
                    string newFilePath = Path.Combine(Path.GetDirectoryName(filePath), newFileName);
                    
                    try
                    {
                        File.Move(filePath, newFilePath);
                        Console.WriteLine($"Renamed: {fileName} -> {newFileName}");
                        renamed++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error renaming {filePath}: {ex.Message}");
                    }
                }
            }
            
            Console.WriteLine($"Renamed {renamed} files.");
        }   
     
        static void RemoveSpecialCharacters(string directory)
        {
            Console.WriteLine($"Removing special characters from file names in: {directory}");
            
            var files = Directory.GetFiles(directory);
            int renamed = 0;
            
            foreach (string filePath in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string extension = Path.GetExtension(filePath);
                string directoryPath = Path.GetDirectoryName(filePath);
                
                // Keep only alphanumeric, spaces, dots, hyphens, and underscores
                string newFileName = Regex.Replace(fileName, @"[^a-zA-Z0-9\s\.\-_]", "");
                
                if (fileName != newFileName)
                {
                    string newFilePath = Path.Combine(directoryPath, newFileName + extension);
                    
                    // Handle duplicates
                    int counter = 1;
                    while (File.Exists(newFilePath))
                    {
                        string numberedName = $"{newFileName}_{counter}";
                        newFilePath = Path.Combine(directoryPath, numberedName + extension);
                        counter++;
                    }
                    
                    try
                    {
                        File.Move(filePath, newFilePath);
                        Console.WriteLine($"Renamed: {Path.GetFileName(filePath)} -> {Path.GetFileName(newFilePath)}");
                        renamed++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error renaming {filePath}: {ex.Message}");
                    }
                }
            }
            
            Console.WriteLine($"Renamed {renamed} files.");
        }
        
        static void NumberFiles(string directory)
        {
            Console.WriteLine($"Adding sequential numbers to file names in: {directory}");
            
            var files = Directory.GetFiles(directory).OrderBy(f => f).ToArray();
            int renamed = 0;
            
            for (int i = 0; i < files.Length; i++)
            {
                string filePath = files[i];
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string extension = Path.GetExtension(filePath);
                string directoryPath = Path.GetDirectoryName(filePath);
                
                string newFileName = $"{(i + 1):D3}_{fileName}";
                string newFilePath = Path.Combine(directoryPath, newFileName + extension);
                
                if (filePath != newFilePath)
                {
                    try
                    {
                        File.Move(filePath, newFilePath);
                        Console.WriteLine($"Renamed: {Path.GetFileName(filePath)} -> {Path.GetFileName(newFilePath)}");
                        renamed++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error renaming {filePath}: {ex.Message}");
                    }
                }
            }
            
            Console.WriteLine($"Renamed {renamed} files.");
        }        

        static void CleanFileNames(string directory)
        {
            Console.WriteLine($"Cleaning all file names in: {directory}");
            
            var files = Directory.GetFiles(directory);
            int renamed = 0;
            
            foreach (string filePath in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string extension = Path.GetExtension(filePath);
                string directoryPath = Path.GetDirectoryName(filePath);
                
                // Apply all cleaning operations
                string cleanFileName = fileName;
                
                // Remove special characters
                cleanFileName = Regex.Replace(cleanFileName, @"[^a-zA-Z0-9\s\.\-_]", "");
                
                // Replace spaces with underscores
                cleanFileName = cleanFileName.Replace(" ", "_");
                
                // Remove multiple consecutive underscores
                cleanFileName = Regex.Replace(cleanFileName, @"_{2,}", "_");
                
                // Trim underscores from start and end
                cleanFileName = cleanFileName.Trim('_');
                
                // Truncate if too long (keeping it reasonable)
                if (cleanFileName.Length > 50)
                {
                    cleanFileName = cleanFileName.Substring(0, 50);
                }
                
                if (fileName != cleanFileName)
                {
                    string newFilePath = Path.Combine(directoryPath, cleanFileName + extension);
                    
                    // Handle duplicates
                    int counter = 1;
                    while (File.Exists(newFilePath))
                    {
                        string numberedName = $"{cleanFileName}_{counter}";
                        newFilePath = Path.Combine(directoryPath, numberedName + extension);
                        counter++;
                    }
                    
                    try
                    {
                        File.Move(filePath, newFilePath);
                        Console.WriteLine($"Renamed: {Path.GetFileName(filePath)} -> {Path.GetFileName(newFilePath)}");
                        renamed++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error renaming {filePath}: {ex.Message}");
                    }
                }
            }
            
            Console.WriteLine($"Cleaned {renamed} files.");
        }
    }
}