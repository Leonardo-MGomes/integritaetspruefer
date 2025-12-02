using System.Text.Json;
using static integritätsprüfer.HashHandler;

namespace integritätsprüfer;

public class FileHandler
{
    private readonly string _filePath;

    /// <summary>
    ///     Initialize a new instance of the FileHandler class with the specified file path.
    /// </summary>
    /// <param name="filePath">Required unless using static methods. The absolute file path.</param>
    protected FileHandler(string filePath) {
        if (!File.Exists(filePath)) throw new FileNotFoundException("File not found");
        _filePath = filePath;
    }

    /// <returns>A byte[] representing the given file</returns>
    protected byte[] ReadFile() {
        return ReadFile(_filePath);
    }

    /// <summary>
    ///     Reads a file from the given file path.
    /// </summary>
    /// <param name="filePath">Required. The absolute file path.</param>
    /// <returns>A byte[] representing the given file</returns>
    private static byte[] ReadFile(string filePath) {
        if (!File.Exists(filePath)) throw new FileNotFoundException("File not found");
        using FileStream fileStream = new(filePath, FileMode.Open);
        byte[] buffer = new byte[fileStream.Length];
        fileStream.ReadExactly(buffer, 0, (int)fileStream.Length);
        return buffer;
    }

    /// <summary>
    ///     Creating a FileStream for the given filePath.
    /// </summary>
    /// <param name="filePath">absolute file path</param>
    /// <returns>stream for the file path</returns>
    public static Stream ReadFileStream(string filePath) {
        try {
            return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        catch (Exception e) {
            throw new Exception("Failed to write file. Try running as administrator.", e);
        }
    }

    // WARNING: Possible Data loss when running 2 instances (as in, both read the same file but one writes faster)
    /// <param name="data">Required. The raw data (in bytes) to write to file.</param>
    protected void WriteFile(byte[] data) {
        using FileStream fileStream = new(_filePath, FileMode.Create);
        try {
            fileStream.Write(data, 0, data.Length);
        }
        catch (Exception e) {
            throw new Exception("Failed to write file. Try running as administrator.", e);
        }
    }
}

/// <summary>A subclass of FileHandler made specifically for JSON.</summary>
/// <param name="filePath">Required. The filePath of the JSON file.</param>
public class JsonFileHandler(string filePath = "") : FileHandler(CheckPath(filePath))
{
    /// <summary>
    ///     Checks if the given filePath is a valid JSON file.
    /// </summary>
    /// <param name="filePath">Required. The absolute file path.</param>
    /// <returns>
    ///     The absolute file path. If input is empty, returns the default path, which is the current directory +
    ///     "hashes.json".
    /// </returns>
    private static string CheckPath(string filePath) {
        if (!filePath.EndsWith(".json") && filePath != "") throw new Exception("Not a json file");

        // If no file path is given, use the default path.
        if (filePath == "") filePath = Path.GetDirectoryName(Environment.ProcessPath) + "\\hashes.json";

        if (File.Exists(filePath)) return filePath;
        if (filePath.EndsWith(".json")) { // Assume a new file is wanted.
            Console.WriteLine("Json file created.");
            File.Create(filePath).Close();
        }
        else {
            throw new Exception("File not found");
        }

        return filePath;
    }

    /// <summary>
    ///     Write the given FileData[] to the JSON file, using the WriteFile method of the FileHandler class.
    /// </summary>
    /// <param name="source">JSON file as FileData[]</param>
    public void Write(FileData[] source) {
        WriteFile(JsonSerializer.SerializeToUtf8Bytes(source));
    }

    /// <summary>
    ///     Append (add) input to existing JSON file.
    /// </summary>
    /// <param name="source">JSON file as FileData[]</param>
    public void Append(FileData[] source) {
        List<FileData> existingFileData = ReadAsList();
        existingFileData.AddRange(source);
        WriteFile(JsonSerializer.SerializeToUtf8Bytes(existingFileData));
    }

    /// <summary>
    ///     Read the JSON file or create a new one if none exists and return it in FileData Class.
    /// </summary>
    /// <returns>Deserialized File-data of JSON file.</returns>
    public FileData[] Read() {
        FileData[]? rObj;
        try {
            rObj = JsonSerializer.Deserialize<FileData[]>(ReadFile());
        }
        catch (Exception e) {
            Write([]);
            rObj = JsonSerializer.Deserialize<FileData[]>(ReadFile());
        }

        return rObj ?? throw new Exception("Json Object is null.");
    }

    /// <summary>
    ///     Read the existing JSON file and return it in FileData-List Class.
    /// </summary>
    public List<FileData> ReadAsList() {
        List<FileData> fileData;
        try {
            fileData = Read().ToList();
        }
        catch {
            fileData = new List<FileData>();
        }

        return fileData;
    }

    /// <summary>
    ///     Class for managing JSON-FileData.
    /// </summary>
    /// <param name="filePath">Full path of the file</param>
    /// <param name="fileName">Only the name of the file</param>
    /// <param name="hash">Hash data of file</param>
    /// <param name="hashType">Used hash-algorithm (Sha1, Sha256, Md5)</param>
    /// <param name="digestFormat">Used digest-format (HexLower, HexUpper, Base64)</param>
    /// <param name="size">Size of the file</param>
    public class FileData(
        string filePath,
        string fileName,
        string hash,
        HashType hashType,
        DigestFormat digestFormat,
        long size)
    {
        public string FilePath { get; set; } = filePath;
        public string FileName { get; set; } = fileName;
        public string Hash { get; set; } = hash;
        public HashType HashType { get; set; } = hashType;
        public DigestFormat DigestFormat { get; set; } = digestFormat;
        public long Size { get; set; } = size;
        public DateTime LastChecked { get; set; } = DateTime.UtcNow;
    }
}