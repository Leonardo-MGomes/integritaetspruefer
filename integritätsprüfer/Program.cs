// See https://aka.ms/new-console-template for more information

using System.Text;
using System.Text.Unicode;

namespace integritätsprüfer;

public static class Program
{
    public static void Main(string[] args) {
        string? path = Console.ReadLine();
        if (path == null) {
            throw new Exception("May not be null");
        }

        DateTime timeStart = DateTime.UtcNow;
        JsonFileHandler.FileData[] fileDatas = HashHandler.HashFolder(path, true);
        DateTime timeEnd = DateTime.UtcNow;
        foreach (JsonFileHandler.FileData fileData in fileDatas) {
            Console.WriteLine($"{fileData.FileName}\n{fileData.Hash}\n");
            JsonFileHandler jfh = new JsonFileHandler(@"C:\Users\leona\Documents\hashes.json");
            jfh.Write(fileDatas);
        }
        Console.WriteLine($"Took {(timeEnd - timeStart).TotalSeconds} Seconds.");
    }
}