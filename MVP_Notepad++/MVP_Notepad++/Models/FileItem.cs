#nullable enable
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace NotepadPlusPlus.Models
{
    public class FileItem : INotifyPropertyChanged
    {
        private string _content = string.Empty;
        private bool _isModified = false;
        private string _fileName = string.Empty;
        private string _filePath = string.Empty;

        public string FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public string FilePath
        {
            get => _filePath;
            set
            {
                _filePath = value;
                OnPropertyChanged();
                if (!string.IsNullOrEmpty(value))
                {
                    FileName = Path.GetFileName(value);
                }
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                if (_content != value)
                {
                    _content = value;
                    OnPropertyChanged();
                    IsModified = true;
                }
            }
        }

        public bool IsModified
        {
            get => _isModified;
            set
            {
                _isModified = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public string DisplayName
        {
            get
            {
                string name = string.IsNullOrEmpty(FileName) ? "Untitled" : FileName;
                return IsModified ? $"{name} *" : name;
            }
        }

        public bool IsNewFile => string.IsNullOrEmpty(FilePath);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}