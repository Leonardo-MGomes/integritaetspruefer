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

    public static string ConvertDigest(byte[] source, DigestFormat digestFormat = DigestFormat.HexUpper) {
        string digest = digestFormat switch {
            DigestFormat.HexUpper => Convert.ToHexString(source),
            DigestFormat.HexLower => Convert.ToHexStringLower(source),
            DigestFormat.Base64 => Convert.ToBase64String(source),
            _ => throw new NotImplementedException("Unknown digest format")
        };
        return digest;
    }
    
    public static FileData HashFile(string filePath, HashType hashType = HashType.Sha256, DigestFormat digestFormat = DigestFormat.HexUpper) {
        using Stream content = FileHandler.ReadFileStream(filePath);
        //byte[] content = FileHandler.ReadFile(filePath);
        byte[] hashedData = hashType switch {
            HashType.Sha1 => SHA1.HashData(content),
            HashType.Sha256 => SHA256.HashData(content),
            HashType.Md5 => MD5.HashData(content),
            _ => throw new NotImplementedException("Unknown hash type")
        };

        string fileName = filePath.Split("\\").Last();
        string digest = ConvertDigest(hashedData, digestFormat);
        long size = content.Length;
        FileData fileData = new(filePath, fileName, digest, hashType, size);
        return fileData;
    }
    
    public static FileData[] HashFolder(string path, bool includeSubfolder, HashType hashType = HashType.Sha256, DigestFormat digestFormat = DigestFormat.HexUpper) {
        // This solution is kinda ugly but well, if it works, it works.
        if (Directory.Exists(path)) {throw new DirectoryNotFoundException("Not a directory or it does not exist.");}
        SearchOption searchOption = SearchOption.TopDirectoryOnly;
        if (includeSubfolder)
        {
            searchOption = SearchOption.AllDirectories;
        }
        List<FileData> fileDataArray = new List<FileData>();
        foreach (string file in Directory.EnumerateFiles(path, "*.*", searchOption)) {
            fileDataArray.Add(HashFile(file, hashType, digestFormat));
        }
        return fileDataArray.ToArray();
    }
}