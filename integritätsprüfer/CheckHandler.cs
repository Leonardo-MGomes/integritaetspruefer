namespace integritätsprüfer;

using static JsonFileHandler;
using static HashHandler;

public class ReportObject
{
    public int FilesChecked { get; set; }
    public int FilesFound { get; set; }

    /// <summary>Number of files were on the specified path but could not be found anymore. </summary>
    public int FilesNotFound { get; set; }

    public int FilesModified { get; set; }

    /// <summary>Number of files were on the specified path but not on the Baseline. </summary>
    public int UnknownFiles { get; set; }

    public List<string> NotFoundPathList { get; set; } = new();
    public List<string> ModifiedPathList { get; set; } = new();
    public List<string> UnknownFilesPathList { get; set; } = new();
}

public class CheckHandler(JsonFileHandler jsonFileHandler)
{
    private readonly FileData[] _fileData = jsonFileHandler.Read();

    /// <summary>
    ///     Get hashes of a file and compare to hashes in JSON file. Write the results into a ReportObject.
    /// </summary>
    /// <param name="path">Path of file that shall be checked.</param>
    /// <param name="report">Optional. ReportObject for appending.</param>
    /// <returns>An evaluated ReportObject of the file</returns>
    public ReportObject CheckFile(string path, ReportObject? report = null) {
        // Check if file exists
        if (!File.Exists(path)) throw new FileNotFoundException("Not a File or File not Found");

        // If report is null create a new one
        report ??= new ReportObject();
        int indexOfData = FindDataIndexFromPath(path);

        // Default Values
        HashType hashType = HashType.Sha256;
        DigestFormat digestFormat = DigestFormat.HexUpper;
        // Use original Values if they exist
        if (indexOfData != -1) {
            hashType = _fileData[indexOfData].HashType;
            digestFormat = _fileData[indexOfData].DigestFormat;
        }

        // Hash the file at input path
        FileData fileData = HashFile(path, hashType, digestFormat);
        EvaluateCheck(fileData, indexOfData, report);

        return report;
    }

    /// <summary>
    ///     Get hashes of all files in a folder and compare to hashes in JSON file. Write the results into a ReportObject.
    /// </summary>
    /// <param name="path">Path of folder that shall be checked</param>
    /// <param name="recursive">Include subfolders</param>
    /// <returns>An evaluated ReportObject of files in the folder</returns>
    public ReportObject CheckFolder(string path, bool recursive = false) {
        if (!Directory.Exists(path)) throw new DirectoryNotFoundException("Not a Directory");

        ReportObject report = new();

        // Add all Files in Baseline to this list and later remove every item we find, until there are only the missing ones left.var fullBasePath = Path.GetFullPath(path).TrimEnd('\\', '/') 
        string fullBasePath = Path.GetFullPath(path).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;

        List<string> filesNotFoundList = _fileData
            .Where(f =>
                recursive
                    ? Path.GetFullPath(f.FilePath).StartsWith(fullBasePath, StringComparison.OrdinalIgnoreCase)
                    : string.Equals(
                        Path.GetDirectoryName(Path.GetFullPath(f.FilePath))?.TrimEnd('\\', '/'),
                        Path.GetFullPath(path).TrimEnd('\\', '/'),
                        StringComparison.OrdinalIgnoreCase)
            )
            .Select(f => f.FilePath)
            .ToList();




        foreach (string file in Directory.EnumerateFiles(path, "*.*",
                     recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)) {
            CheckFile(file, report);
            filesNotFoundList.Remove(file);
        }

        // Add the files that were not found.
        report.FilesNotFound = filesNotFoundList.Count;
        report.NotFoundPathList = filesNotFoundList;
        return report;
    }

    /// <summary>
    ///     Appends values to input ReportObject.
    /// </summary>
    /// <param name="fileData">JSON file-data</param>
    /// <param name="report">Report to be modified</param>
    private void EvaluateCheck(FileData fileData, int indexOfData, ReportObject report) {
        report.FilesChecked++;
        if (indexOfData == -1) {
            report.UnknownFiles++;
            report.UnknownFilesPathList.Add(fileData.FilePath);
            return;
        }

        report.FilesFound++;
        if (_fileData[indexOfData].Hash != fileData.Hash) {
            report.FilesModified++;
            report.ModifiedPathList.Add(fileData.FilePath);
        }
    }

    public bool DoesFileHaveExistingEntry(string path) {
        return FindDataIndexFromPath(path) != -1;
    }

    /// <summary>
    ///     Looping through the JSON file searching for the matching path
    /// </summary>
    /// <returns>Index of matching path. If is -1 then there was no match found</returns>
    private int FindDataIndexFromPath(string path) {
        // Search for matching path in JSON file
        for (int i = 0; i < _fileData.Length; i++)
            if (_fileData[i].FilePath == path)
                return i;

        // No matching path
        return -1;
    }

    /// <summary>
    ///     Static output-string for the report
    /// </summary>
    public static string ReportAsString(ReportObject report) {
        return $"""
                Files Checked   : {report.FilesChecked}
                Files Found     : {report.FilesFound}
                Files not Found : {report.FilesNotFound}

                Files Modified  : {report.FilesModified}
                Unknown Files   : {report.UnknownFilesPathList.Count}
                """;
    }
}