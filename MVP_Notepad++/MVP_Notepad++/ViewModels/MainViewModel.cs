#nullable enable
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using NotepadPlusPlus.Models;

namespace NotepadPlusPlus.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<FileItem> _openFiles = new();
        private FileItem? _selectedFile;
        private ObservableCollection<FileSystemItem> _folderItems = new();
        private FileSystemItem? _selectedFolderItem;
        private bool _showFolderExplorer = true;
        private Visibility _findReplaceVisibility = Visibility.Collapsed;
        private string _findText = string.Empty;
        private string _replaceText = string.Empty;
        private string _statusText = "Ready";
        private bool _searchInAllTabs = false;
        private int _newFileCounter = 1;
        private FileSystemItem? _copiedFolder;

        public MainViewModel()
        {
            InitializeCommands();
            LoadDefaultFolders();
        }

        #region Properties

        public ObservableCollection<FileItem> OpenFiles
        {
            get => _openFiles;
            set
            {
                _openFiles = value;
                OnPropertyChanged();
            }
        }

        public FileItem? SelectedFile
        {
            get => _selectedFile;
            set
            {
                _selectedFile = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentFileInfo));
            }
        }

        public ObservableCollection<FileSystemItem> FolderItems
        {
            get => _folderItems;
            set
            {
                _folderItems = value;
                OnPropertyChanged();
            }
        }

        public FileSystemItem? SelectedFolderItem
        {
            get => _selectedFolderItem;
            set
            {
                _selectedFolderItem = value;
                OnPropertyChanged();
            }
        }

        public bool ShowFolderExplorer
        {
            get => _showFolderExplorer;
            set
            {
                _showFolderExplorer = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FolderExplorerVisibility));
            }
        }

        public Visibility FolderExplorerVisibility =>
            ShowFolderExplorer ? Visibility.Visible : Visibility.Collapsed;

        public Visibility FindReplaceVisibility
        {
            get => _findReplaceVisibility;
            set
            {
                _findReplaceVisibility = value;
                OnPropertyChanged();
            }
        }

        public string FindText
        {
            get => _findText;
            set
            {
                _findText = value;
                OnPropertyChanged();
            }
        }

        public string ReplaceText
        {
            get => _replaceText;
            set
            {
                _replaceText = value;
                OnPropertyChanged();
            }
        }

        public string StatusText
        {
            get => _statusText;
            set
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }

        public bool SearchInAllTabs
        {
            get => _searchInAllTabs;
            set
            {
                _searchInAllTabs = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SearchInSelectedTab));
            }
        }

        public bool SearchInSelectedTab
        {
            get => !_searchInAllTabs;
            set => SearchInAllTabs = !value;
        }

        public string CurrentFileInfo
        {
            get
            {
                if (SelectedFile == null) return string.Empty;
                var lines = SelectedFile.Content.Split('\n').Length;
                var chars = SelectedFile.Content.Length;
                return $"Lines: {lines}, Characters: {chars}";
            }
        }

        public bool CanPasteFolder => _copiedFolder != null;

        #endregion

        #region Commands

        public ICommand NewFileCommand { get; private set; } = null!;
        public ICommand OpenFileCommand { get; private set; } = null!;
        public ICommand SaveFileCommand { get; private set; } = null!;
        public ICommand SaveAsFileCommand { get; private set; } = null!;
        public ICommand CloseTabCommand { get; private set; } = null!;
        public ICommand CloseAllTabsCommand { get; private set; } = null!;
        public ICommand ExitCommand { get; private set; } = null!;
        public ICommand FindCommand { get; private set; } = null!;
        public ICommand ReplaceCommand { get; private set; } = null!;
        public ICommand ReplaceAllCommand { get; private set; } = null!;
        public ICommand FindNextCommand { get; private set; } = null!;
        public ICommand FindPreviousCommand { get; private set; } = null!;
        public ICommand CloseFindReplaceCommand { get; private set; } = null!;
        public ICommand AboutCommand { get; private set; } = null!;
        public ICommand NewFileInFolderCommand { get; private set; } = null!;
        public ICommand CopyPathCommand { get; private set; } = null!;
        public ICommand CopyFolderCommand { get; private set; } = null!;
        public ICommand PasteFolderCommand { get; private set; } = null!;

        private void InitializeCommands()
        {
            NewFileCommand = new RelayCommand(NewFile);
            OpenFileCommand = new RelayCommand(OpenFile);
            SaveFileCommand = new RelayCommand(SaveFile, () => SelectedFile != null);
            SaveAsFileCommand = new RelayCommand(SaveAsFile, () => SelectedFile != null);
            CloseTabCommand = new RelayCommand(CloseTab);
            CloseAllTabsCommand = new RelayCommand(CloseAllTabs);
            ExitCommand = new RelayCommand(Exit);
            FindCommand = new RelayCommand(ShowFind);
            ReplaceCommand = new RelayCommand(ShowReplace);
            ReplaceAllCommand = new RelayCommand(ReplaceAll);
            FindNextCommand = new RelayCommand(FindNext);
            FindPreviousCommand = new RelayCommand(FindPrevious);
            CloseFindReplaceCommand = new RelayCommand(CloseFindReplace);
            AboutCommand = new RelayCommand(ShowAbout);
            NewFileInFolderCommand = new RelayCommand(NewFileInFolder);
            CopyPathCommand = new RelayCommand(CopyPath);
            CopyFolderCommand = new RelayCommand(CopyFolder);
            PasteFolderCommand = new RelayCommand(PasteFolder, () => CanPasteFolder);
        }

        #endregion

        #region File Operations

        public void NewFile()
        {
            var newFile = new FileItem
            {
                FileName = $"File {_newFileCounter++}",
                Content = string.Empty,
                IsModified = false
            };

            OpenFiles.Add(newFile);
            SelectedFile = newFile;
            StatusText = "New file created";
        }

        private void OpenFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                DefaultExt = ".txt"
            };

            if (dialog.ShowDialog() == true)
            {
                OpenFileFromPath(dialog.FileName);
            }
        }

        public void OpenFileFromPath(string filePath)
        {
            try
            {
                // Check if file is already open
                var existingFile = OpenFiles.FirstOrDefault(f => f.FilePath == filePath);
                if (existingFile != null)
                {
                    SelectedFile = existingFile;
                    return;
                }

                var content = File.ReadAllText(filePath);
                var fileItem = new FileItem
                {
                    FilePath = filePath,
                    Content = content,
                    IsModified = false
                };

                OpenFiles.Add(fileItem);
                SelectedFile = fileItem;
                StatusText = $"Opened: {Path.GetFileName(filePath)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveFile()
        {
            if (SelectedFile == null) return;

            if (SelectedFile.IsNewFile)
            {
                SaveAsFile();
            }
            else
            {
                SaveFileToPath(SelectedFile.FilePath);
            }
        }

        private void SaveAsFile()
        {
            if (SelectedFile == null) return;

            var dialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                DefaultExt = ".txt",
                FileName = SelectedFile.FileName
            };

            if (dialog.ShowDialog() == true)
            {
                SaveFileToPath(dialog.FileName);
                SelectedFile.FilePath = dialog.FileName;
            }
        }

        private void SaveFileToPath(string filePath)
        {
            if (SelectedFile == null) return;

            try
            {
                File.WriteAllText(filePath, SelectedFile.Content);
                SelectedFile.IsModified = false;
                StatusText = $"Saved: {Path.GetFileName(filePath)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseTab(object? parameter)
        {
            FileItem? fileToClose = parameter as FileItem ?? SelectedFile;
            if (fileToClose == null) return;

            if (fileToClose.IsModified)
            {
                var result = MessageBox.Show(
                    $"Do you want to save changes to {fileToClose.FileName}?",
                    "Save Changes",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var originalSelected = SelectedFile;
                    SelectedFile = fileToClose;
                    SaveFile();
                    SelectedFile = originalSelected;
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    return;
                }
            }

            OpenFiles.Remove(fileToClose);
            if (SelectedFile == fileToClose)
            {
                SelectedFile = OpenFiles.FirstOrDefault();
            }
        }

        private void CloseAllTabs()
        {
            var filesToClose = OpenFiles.ToList();
            foreach (var file in filesToClose)
            {
                CloseTab(file);
            }
        }

        private void Exit()
        {
            CloseAllTabs();
            if (!OpenFiles.Any())
            {
                System.Windows.Application.Current.Shutdown();
            }
        }

        #endregion

        #region Find/Replace Operations

        private void ShowFind()
        {
            FindReplaceVisibility = Visibility.Visible;
        }

        private void ShowReplace()
        {
            FindReplaceVisibility = Visibility.Visible;
        }

        private void CloseFindReplace()
        {
            FindReplaceVisibility = Visibility.Collapsed;
        }

        private void FindNext()
        {
            if (string.IsNullOrEmpty(FindText) || SelectedFile == null) return;

            // Basic find implementation - can be enhanced
            StatusText = $"Searching for: {FindText}";
        }

        private void FindPrevious()
        {
            if (string.IsNullOrEmpty(FindText) || SelectedFile == null) return;

            StatusText = $"Searching backwards for: {FindText}";
        }

        private void ReplaceAll()
        {
            if (string.IsNullOrEmpty(FindText)) return;

            var filesToProcess = SearchInAllTabs ? OpenFiles.ToArray() :
                                SelectedFile != null ? new[] { SelectedFile } :
                                Array.Empty<FileItem>();

            int replacements = 0;
            foreach (var file in filesToProcess)
            {
                var newContent = file.Content.Replace(FindText, ReplaceText);
                if (newContent != file.Content)
                {
                    file.Content = newContent;
                    replacements++;
                }
            }

            StatusText = $"Replaced {replacements} occurrences";
        }

        #endregion

        #region Folder Operations

        private void LoadDefaultFolders()
        {
            try
            {
                // Load drives
                var drives = DriveInfo.GetDrives()
                    .Where(d => d.IsReady)
                    .Select(d => FileSystemItem.FromPath(d.RootDirectory.FullName));

                foreach (var drive in drives)
                {
                    FolderItems.Add(drive);
                }

                // Add common folders
                var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                if (Directory.Exists(userProfile))
                {
                    FolderItems.Add(FileSystemItem.FromPath(userProfile));
                }

                var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (Directory.Exists(desktop))
                {
                    FolderItems.Add(FileSystemItem.FromPath(desktop));
                }

                var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (Directory.Exists(documents))
                {
                    FolderItems.Add(FileSystemItem.FromPath(documents));
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Error loading folders: {ex.Message}";
            }
        }

        private void NewFileInFolder()
        {
            if (SelectedFolderItem?.IsDirectory != true) return;

            var fileName = "NewFile.txt";
            var fullPath = Path.Combine(SelectedFolderItem.FullPath, fileName);

            try
            {
                File.WriteAllText(fullPath, string.Empty);
                SelectedFolderItem.LoadSubItems(); // Refresh folder
                StatusText = $"Created: {fileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating file: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyPath()
        {
            if (SelectedFolderItem == null) return;

            System.Windows.Clipboard.SetText(SelectedFolderItem.FullPath);
            StatusText = "Path copied to clipboard";
        }

        private void CopyFolder()
        {
            if (SelectedFolderItem?.IsDirectory != true) return;

            _copiedFolder = SelectedFolderItem;
            OnPropertyChanged(nameof(CanPasteFolder));
            StatusText = "Folder copied";
        }

        private void PasteFolder()
        {
            if (_copiedFolder == null || SelectedFolderItem?.IsDirectory != true) return;

            try
            {
                var sourcePath = _copiedFolder.FullPath;
                var destPath = Path.Combine(SelectedFolderItem.FullPath,
                                          Path.GetFileName(sourcePath));

                CopyDirectory(sourcePath, destPath);
                SelectedFolderItem.LoadSubItems(); // Refresh folder
                StatusText = "Folder pasted";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error pasting folder: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                var destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectory(subDir, destSubDir);
            }
        }

        #endregion

        private void ShowAbout()
        {
            var aboutDialog = new Dialogs.AboutDialog();
            aboutDialog.ShowDialog();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}