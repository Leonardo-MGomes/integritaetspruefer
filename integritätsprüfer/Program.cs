using System;
using DotMake.CommandLine;
using static integritätsprüfer.HashHandler;
using static integritätsprüfer.JsonFileHandler;

namespace integritätsprüfer;

public static class Program
{
    static void ReportForLater() {
        return;
    }
    
    public static void Main(string[] args) {
        Cli.Run<RootCliCommand>(args);
    }

    [CliCommand(Description = "Ein simpler Integritätsprüfer")]
    public class RootCliCommand
    {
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
                context.ShowValues();
                Console.WriteLine(fullPath);
                if (File.Exists(fullPath)) {
                   fileData = [HashFile(fullPath, HashTyp, DigestFormat)];
                }
                else {
                    fileData = HashFolder(fullPath, Rekursiv, HashTyp, DigestFormat);
                }

                ReportForLater();
            }
        }

        [CliCommand(Description = "Integrität von Dateien oder Ordner prüfen")]
        public class Check
        {
            [CliArgument(Description = "Datei- oder Ordnerpfad zu Hashen.")]
            public string Pfad { get; set; } = Environment.CurrentDirectory;
            
            [CliOption(Description = "Unterordner auch Hashen; Nur nutzen falls es ein Ordner ist.")]
            public bool Rekursiv { get; set; } = false;
            
            public void Run(CliContext context) { // DA WEITER
                string fullPath = Path.GetFullPath(Pfad);
                
            } 
        }
    }
}