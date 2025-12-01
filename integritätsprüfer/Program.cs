using System;
using DotMake.CommandLine;
using static integritätsprüfer.HashHandler;
using static integritätsprüfer.JsonFileHandler;
using static integritätsprüfer.CheckHandler;

namespace integritätsprüfer;

public class Program
{
    public static void Main(string[] args) {
        Cli.Run<RootCliCommand>(args);
    }

    [CliCommand(Description = "Ein simpler Integritätsprüfer")]
    public class RootCliCommand
    {
        private static JsonFileHandler _jsonFileHandler = new(@"C:\Users\Leonardo\Documents\Hashes.json");
        private static CheckHandler _checkHandler = new(_jsonFileHandler);
        
        [CliCommand(Description = "Command um ein oder mehreren Dateien zu Hashen")]
        public class Hash
        {
            [CliArgument(Description = "Datei- oder Ordnerpfad zu Hashen.")]
            public string Pfad { get; set; } = Environment.CurrentDirectory;

            [CliOption(Description = "Typ für das Hashen")]
            public HashType HashTyp { get; set; } = HashType.Sha256;

            [CliOption(Description = "Format für das Hashen")]
            public DigestFormat DigestFormat { get; set; } = DigestFormat.HexUpper;
            
            [CliOption(Description = "Unterordner auch Hashen; Nur nutzen falls es ein Ordner ist.")]
            public bool Rekursiv { get; set; } = false;

            public void Run(CliContext context) {
                string fullPath = Path.GetFullPath(Pfad);
                FileData[] fileData;
                if (File.Exists(fullPath)) {
                   fileData = [HashFile(fullPath, HashTyp, DigestFormat)];
                }
                else {
                    fileData = HashFolder(fullPath, Rekursiv, HashTyp, DigestFormat);
                }

                // This could be its own method...
                // Nested loops... Fu*k me
                List<FileData> existingFileData = _jsonFileHandler.ReadAsList();
                foreach (FileData file in fileData) {
                    if (_checkHandler.DoesFileHaveExistingEntry(file.FilePath)) {
                        for (int i = 0; i < existingFileData.Count; i++) {
                            if (existingFileData[i].FilePath == file.FilePath) {
                                existingFileData[i] = file; 
                            }
                        }
                    }
                    else {
                        existingFileData.Add(file);
                    }
                }
                _jsonFileHandler.Write(existingFileData.ToArray());
                
                Console.WriteLine($"{fileData.Length} Files Hashed.");
            }
        }

        [CliCommand(Description = "Integrität von Dateien oder Ordner prüfen")]
        public class Check
        {
            [CliArgument(Description = "Datei- oder Ordnerpfad zu Hashen.")]
            public string Pfad { get; set; } = Environment.CurrentDirectory;
            
            [CliOption(Description = "Unterordner auch Hashen; Nur nutzen falls es ein Ordner ist.")]
            public bool Rekursiv { get; set; } = false;
            
            public void Run(CliContext context) { 
                string fullPath = Path.GetFullPath(Pfad);
                ReportObject report;

                report = File.Exists(fullPath)
                    ? _checkHandler.CheckFile(fullPath)
                    : _checkHandler.CheckFolder(fullPath, Rekursiv);

                Console.WriteLine(ReportAsString(report)); // Prints it directly onto the console
            } 
        }
    }
}