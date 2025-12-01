namespace integritätsprüfer;
using static JsonFileHandler;
using static HashHandler;

public class ReportObject
    {
        public int FilesChecked { get; set; }
        public int FilesFound { get; set; }
        public int FilesNotFound { get; set; } // Files that were on the specified Path but could not be found anymore
        public int FilesModified { get; set; }
        public int UnknownFiles { get; set; } // Files that are on the specified Path but not on the Baseline
        public List<string> NotFoundPathList { get; set; } = new();
        public List<string> ModifiedPathList { get; set; } = new();
        public List<string> UnknownFilesPathList { get; set; } = new();
    }

public class CheckHandler(JsonFileHandler jsonFileHandler)
{
    private readonly FileData[] _fileData = jsonFileHandler.Read();
    
    public ReportObject CheckFile(string path, ReportObject? report = null) {
        if (!File.Exists(path)) { throw new FileNotFoundException("Not a File or File not Found"); }
        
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
        
        FileData fileData = HashFile(path, hashType, digestFormat);
        EvaluateCheck(fileData, indexOfData, report);
        
        return report;
    }

    public ReportObject CheckFolder(string path, bool recursive = false) {
        if (!Directory.Exists(path)) { throw new DirectoryNotFoundException("Not a Directory"); }
        
        ReportObject report = new();
        
        // Add all Files in Baseline to this list and later remove every item we find, until there are only the missing ones left.
        List<string> filesNotFoundList = _fileData
            .Where(f =>
                    recursive
                        ? f.FilePath.StartsWith(path, StringComparison.OrdinalIgnoreCase)  // include subfolders
                        : string.Equals(Path.GetDirectoryName(f.FilePath)?.TrimEnd('\\','/'),
                            path.TrimEnd('\\','/'),
                            StringComparison.OrdinalIgnoreCase)                // exact directory only
            )
            .Select(f => f.FilePath)
            .ToList();

        
        foreach (string file in Directory.EnumerateFiles(path, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)) {
            CheckFile(file, report);
            filesNotFoundList.Remove(file);
        }

        // Add the files that were not found.
        report.FilesNotFound = filesNotFoundList.Count;
        report.NotFoundPathList = filesNotFoundList;
        return report;
    }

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
    
    private int FindDataIndexFromPath(string path) {
        for (int i = 0; i < _fileData.Length; i++)
        {
            if (_fileData[i].FilePath == path) {
                return i;
            }
        }

        return -1;
    }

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