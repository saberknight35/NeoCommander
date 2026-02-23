using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using NeoCommander.Models;

namespace NeoCommander.Services
{
    /// <summary>
    /// Service for calculating folder sizes recursively
    /// </summary>
    public class FolderSizeCalculator
    {
        private long _foldersScanned;
        private long _filesScanned;
        private long _totalSize;

        public event EventHandler<ProgressEventArgs>? ProgressChanged;

        /// <summary>
        /// Scans a folder and all its subfolders recursively
        /// </summary>
        public FolderInfo? ScanFolder(string path, CancellationToken cancellationToken)
        {
            _foldersScanned = 0;
            _filesScanned = 0;
            _totalSize = 0;

            try
            {
                return ScanFolderRecursive(path, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }

        private FolderInfo? ScanFolderRecursive(string path, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var folderInfo = new FolderInfo
            {
                FullPath = path,
                Name = Path.GetFileName(path) ?? path,
                SubFolders = new ObservableCollection<FolderInfo>()
            };

            if (string.IsNullOrEmpty(folderInfo.Name))
            {
                folderInfo.Name = path; // For root drives like C:\
            }

            long totalSize = 0;
            int totalFiles = 0;
            int totalFolders = 0;

            try
            {
                // Get all files in current directory
                var files = Directory.GetFiles(path);
                totalFiles = files.Length;

                foreach (var file in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        totalSize += fileInfo.Length;
                        _filesScanned++;
                        _totalSize += fileInfo.Length;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Skip files we can't access
                    }
                    catch (FileNotFoundException)
                    {
                        // File might have been deleted during scan
                    }
                }

                // Get all subdirectories
                var directories = Directory.GetDirectories(path);
                totalFolders = directories.Length;

                foreach (var directory in directories)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    
                    try
                    {
                        var subFolderInfo = ScanFolderRecursive(directory, cancellationToken);
                        
                        if (subFolderInfo != null)
                        {
                            folderInfo.SubFolders.Add(subFolderInfo);
                            totalSize += subFolderInfo.Size;
                            totalFiles += subFolderInfo.FileCount;
                            totalFolders += subFolderInfo.FolderCount;
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Skip directories we can't access
                        var inaccessibleFolder = new FolderInfo
                        {
                            FullPath = directory,
                            Name = Path.GetFileName(directory) + " [Access Denied]",
                            Size = 0,
                            FileCount = 0,
                            FolderCount = 0
                        };
                        folderInfo.SubFolders.Add(inaccessibleFolder);
                    }
                    catch (DirectoryNotFoundException)
                    {
                        // Directory might have been deleted during scan
                    }
                }

                _foldersScanned++;
                
                // Report progress every 100 folders
                if (_foldersScanned % 100 == 0)
                {
                    ReportProgress();
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Can't access this directory
                folderInfo.Name += " [Access Denied]";
            }
            catch (DirectoryNotFoundException)
            {
                // Directory was deleted during scan
                return null;
            }

            folderInfo.Size = totalSize;
            folderInfo.FileCount = totalFiles;
            folderInfo.FolderCount = totalFolders;

            return folderInfo;
        }

        private void ReportProgress()
        {
            ProgressChanged?.Invoke(this, new ProgressEventArgs
            {
                FoldersScanned = _foldersScanned,
                FilesScanned = _filesScanned,
                TotalSize = _totalSize
            });
        }
    }

    public class ProgressEventArgs : EventArgs
    {
        public long FoldersScanned { get; set; }
        public long FilesScanned { get; set; }
        public long TotalSize { get; set; }
    }
}
