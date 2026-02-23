using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using NeoCommander.Models;
using NeoCommander.Services;
using MessageBox = System.Windows.MessageBox;

namespace NeoCommander
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource? _cancellationTokenSource;
        private FolderSizeCalculator _calculator;

        public MainWindow()
        {
            InitializeComponent();
            _calculator = new FolderSizeCalculator();
            _calculator.ProgressChanged += OnProgressChanged;
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Pilih folder untuk di-scan",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false
            };

            if (!string.IsNullOrEmpty(PathTextBox.Text) && Directory.Exists(PathTextBox.Text))
            {
                dialog.SelectedPath = PathTextBox.Text;
            }

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                PathTextBox.Text = dialog.SelectedPath;
            }
        }

        private async void ScanButton_Click(object sender, RoutedEventArgs e)
        {
            string path = PathTextBox.Text.Trim();

            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Silakan masukkan path folder.", "Path Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!Directory.Exists(path))
            {
                MessageBox.Show("Folder tidak ditemukan.", "Invalid Path", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            await ScanFolderAsync(path);
        }

        private async Task ScanFolderAsync(string path)
        {
            try
            {
                // Show loading overlay
                LoadingOverlay.Visibility = Visibility.Visible;
                ScanButton.IsEnabled = false;
                BrowseButton.IsEnabled = false;
                PathTextBox.IsEnabled = false;
                FolderTreeView.Items.Clear();
                
                StatusText.Text = $"Scanning: {path}";
                
                // Create cancellation token
                _cancellationTokenSource = new CancellationTokenSource();

                // Scan folder in background
                var folderInfo = await Task.Run(() => 
                    _calculator.ScanFolder(path, _cancellationTokenSource.Token));

                if (folderInfo != null)
                {
                    // Display results
                    FolderTreeView.Items.Add(folderInfo);
                    
                    StatusText.Text = $"Scan completed: {path}";
                    TotalSizeText.Text = $"Total Size: {FormatSize(folderInfo.Size)}";
                }
                else
                {
                    StatusText.Text = "Scan cancelled.";
                    TotalSizeText.Text = "";
                }
            }
            catch (OperationCanceledException)
            {
                StatusText.Text = "Scan cancelled by user.";
                TotalSizeText.Text = "";
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show($"Access denied: {ex.Message}", "Access Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                StatusText.Text = "Scan failed - Access denied.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scanning folder: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Scan failed.";
            }
            finally
            {
                // Hide loading overlay
                LoadingOverlay.Visibility = Visibility.Collapsed;
                ScanButton.IsEnabled = true;
                BrowseButton.IsEnabled = true;
                PathTextBox.IsEnabled = true;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            StatusText.Text = "Cancelling scan...";
        }

        private void OnProgressChanged(object? sender, ProgressEventArgs e)
        {
            // Update UI on UI thread
            Dispatcher.Invoke(() =>
            {
                ProgressText.Text = $"Folders: {e.FoldersScanned:N0} | Files: {e.FilesScanned:N0} | Size: {FormatSize(e.TotalSize)}";
            });
        }

        private static string FormatSize(long bytes)
        {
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
