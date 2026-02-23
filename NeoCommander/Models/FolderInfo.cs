using System.Collections.ObjectModel;

namespace NeoCommander.Models
{
    /// <summary>
    /// Represents information about a folder including its size and subfolders
    /// </summary>
    public class FolderInfo
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public long Size { get; set; }
        public int FileCount { get; set; }
        public int FolderCount { get; set; }
        public ObservableCollection<FolderInfo> SubFolders { get; set; } = new();

        /// <summary>
        /// Formatted size display (e.g., "1.5 GB")
        /// </summary>
        public string SizeDisplay
        {
            get
            {
                return FormatSize(Size);
            }
        }

        /// <summary>
        /// Item count display
        /// </summary>
        public string ItemCountDisplay
        {
            get
            {
                return $"{FileCount:N0} files, {FolderCount:N0} folders";
            }
        }

        private static string FormatSize(long bytes)
        {
            if (bytes == 0) return "0 B";

            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int order = 0;

            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }

            return $"{size:0.##} {sizes[order]}";
        }
    }
}
