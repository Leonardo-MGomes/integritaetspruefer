using System.Text.Json;
using static integritätsprüfer.HashHandler;

namespace integritätsprüfer;

public class FileHandler
{
    private readonly string _filePath;
    
/// <param name="filePath">Required unless using static methods. The absolute file path.</param>
    public FileHandler(string filePath) {
        if (!File.Exists(filePath)) { 
            throw new Exception("File not found");
        }
        _filePath = filePath;
    }
    
    // TODO: Exception Handling
    // TODO: Check if the buffer- and file size are the same
    /**
     * <returns>A byte[] representing the given file</returns>
     */
    public byte[] ReadFile() { 
        return ReadFile(_filePath);
    }

    /**
     * <param name="filePath">Required. The absolute file path.</param>
     * <returns>A byte[] representing the given file</returns>
     */
    public static byte[] ReadFile(string filePath) {
        using FileStream fileStream = new(filePath, FileMode.Open);
        byte[] buffer = new byte[fileStream.Length];
        fileStream.ReadExactly(buffer, 0, (int)fileStream.Length);
        return buffer;
    }
    
    public static Stream ReadFileStream(string filePath)
    {
        return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
    }


    // WARNING: Possible Data loss when running 2 instances (as in, both read the same file but one writes faster)
    // TODO: Possible race condition, see warning above
    // TODO: Check the _filePath
    // TODO: Exception Handling
    /**
     * <param name="data">Required. The raw data (in bytes) to write to file.</param>
     */
    public void WriteFile(byte[] data) {
        using FileStream fileStream = new(_filePath, FileMode.Create);
        fileStream.Write(data, 0, data.Length);
    }
}

/**
 * <summary>A subclass of FileHandler made specifically for Json.</summary>
 * <param name="filePath">Required. The filePath of the Json file.</param>
 */
public class JsonFileHandler(string filePath) : FileHandler(CheckPath(filePath))
{
    private static string CheckPath(string filePath) {
        if (!filePath.EndsWith(".json") && filePath != "") {
            throw new Exception("Not a json file");
        }

        if (!File.Exists(filePath)) {
            throw new Exception("File not found");
        }

        if (filePath == "") {
            return Environment.CurrentDirectory + "\\hashes.json";
        }
        return filePath;
    }

    public class FileData(string filePath, string fileName, string hash, HashType hashType, long size)
    {
        public string FilePath { get; set; } = filePath;
        public string FileName { get; set; } = fileName;
        public string Hash { get; set; } = hash;
        public HashType HashType { get; set; } = hashType;
        public long Size { get; set; } = size;
        public DateTime LastChecked { get; set; } = DateTime.UtcNow;
    }

    public void Write(FileData[] source) {
        WriteFile(JsonSerializer.SerializeToUtf8Bytes(source));
    }

    /**
     * <summary>Read the Json file and return it in RootObject Class.</summary>
     * <returns>RootObject.</returns>
     */
    public FileData Read() {
        FileData? rObj = JsonSerializer.Deserialize<FileData>(ReadFile());
        if (rObj == null) {
            throw new Exception("Json Object is null.");
        }
        return rObj; // We could technically write a binary representation of the object "RootObject" and read that instead of serializing and unserializing the whole time.
    }
}
