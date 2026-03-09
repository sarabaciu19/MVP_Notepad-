#nullable enable
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace NotepadPlusPlus.Models
{
    public class FileSystemItem : INotifyPropertyChanged
    {
        private ObservableCollection<FileSystemItem> _subItems = new();
        private bool _isExpanded = false;

        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public bool IsDirectory { get; set; }

        public ObservableCollection<FileSystemItem> SubItems
        {
            get => _subItems;
            set
            {
                _subItems = value;
                OnPropertyChanged();
            }
        }

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                _isExpanded = value;
                OnPropertyChanged();
                if (value && IsDirectory && !SubItems.Any())
                {
                    LoadSubItems();
                }
            }
        }

        public static FileSystemItem FromPath(string path)
        {
            var item = new FileSystemItem
            {
                Name = Path.GetFileName(path) ?? path,
                FullPath = path,
                IsDirectory = Directory.Exists(path)
            };

            if (item.IsDirectory)
            {
                // Add a dummy item for lazy loading
                item.SubItems.Add(new FileSystemItem { Name = "Loading..." });
            }

            return item;
        }

        public void LoadSubItems()
        {
            if (!IsDirectory || !Directory.Exists(FullPath))
                return;

            try
            {
                SubItems.Clear();

                // Add directories first
                var directories = Directory.GetDirectories(FullPath)
                    .Select(dir => FromPath(dir))
                    .OrderBy(item => item.Name);

                // Add files
                var files = Directory.GetFiles(FullPath)
                    .Select(file => FromPath(file))
                    .OrderBy(item => item.Name);

                foreach (var item in directories.Concat(files))
                {
                    SubItems.Add(item);
                }
            }
            catch
            {
                // Handle access denied or other exceptions
                SubItems.Clear();
                SubItems.Add(new FileSystemItem { Name = "Access Denied" });
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}