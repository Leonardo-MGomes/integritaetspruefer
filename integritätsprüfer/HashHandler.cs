using System.Security.Cryptography;
using static integritätsprüfer.JsonFileHandler;

namespace integritätsprüfer;

public static class HashHandler
{
    public enum DigestFormat
    {
        HexLower,
        HexUpper,
        Base64
    }

    public enum HashType
    {
        Sha1,
        Sha256,
        Md5
    }

    /// <summary>
    ///     Converts a byte array to a digest string.
    /// </summary>
    /// <param name="source">Required. The byte array to convert.</param>
    /// <param name="digestFormat">Optional. The digest format to use. Default is HexUpper.</param>
    /// <returns>A string representing the digest.</returns>
    public static string ConvertDigest(byte[] source, DigestFormat digestFormat = DigestFormat.HexUpper) {
        string digest = digestFormat switch {
            DigestFormat.HexUpper => Convert.ToHexString(source),
            DigestFormat.HexLower => Convert.ToHexStringLower(source),
            DigestFormat.Base64 => Convert.ToBase64String(source),
            _ => throw new NotImplementedException("Unknown digest format")
        };
        return digest;
    }

    /// <summary>
    ///     Reads file using Stream and generates the hash-data for it, using the specified hash-type and digest-format. Saves
    ///     it into a FileData object.
    /// </summary>
    /// <param name="filePath">Required. The file path to hash.</param>
    /// <param name="hashType">Optional. The hash type to use. Default is Sha256.</param>
    /// <param name="digestFormat">Optional. The digest format to use. Default is HexUpper.</param>
    /// <returns>A FileData object representing the hashed file.</returns>
    public static FileData HashFile(string filePath, HashType hashType = HashType.Sha256,
        DigestFormat digestFormat = DigestFormat.HexUpper) {
        using Stream content = FileHandler.ReadFileStream(filePath);
        byte[] hashedData = hashType switch {
            HashType.Sha1 => SHA1.HashData(content),
            HashType.Sha256 => SHA256.HashData(content),
            HashType.Md5 => MD5.HashData(content),
            _ => throw new NotImplementedException("Unknown hash type")
        };

        string fileName = filePath.Split("\\").Last();
        string digest = ConvertDigest(hashedData, digestFormat);
        long size = content.Length;
        FileData fileData = new(filePath, fileName, digest, hashType, digestFormat, size);
        return fileData;
    }

    /// <summary>
    ///     Reads all files in a folder using Stream and generates the hash-data for it, using the specified hash-type and
    ///     digest-format. Saves it into a FileData[] object.
    /// </summary>
    /// <param name="path">Required. The folder path to hash.</param>
    /// <param name="includeSubfolder">Optional. Whether to include subfolders. Default is false.</param>
    /// <param name="hashType">Optional. The hash type to use. Default is Sha256.</param>
    /// <param name="digestFormat">Optional. The digest format to use. Default is HexUpper.</param>
    /// <returns>A FileData[] object representing all files in the folder.</returns>
    public static FileData[] HashFolder(string path, bool includeSubfolder, HashType hashType = HashType.Sha256,
        DigestFormat digestFormat = DigestFormat.HexUpper) {
        var fileDataArray = new List<FileData>();
        foreach (string file in Directory.EnumerateFiles(path, "*.*",
                     includeSubfolder ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)) {
            fileDataArray.Add(HashFile(file, hashType, digestFormat));
            DrawProgressBar(fileDataArray.Count,
                Directory.EnumerateFiles(path, "*.*",
                    includeSubfolder ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly).Count());
        }

        return fileDataArray.ToArray();
    }

    private static void DrawProgressBar(int current, int total, int barLength = 40) {
        double percent = (double)current / total;
        int filled = (int)(percent * barLength);
        int empty = barLength - filled;

        string bar = new string('█', filled) + new string('░', empty);

        Console.Write($"\r[{bar}] {percent:P0} ({current}/{total})");
    }

}