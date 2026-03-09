#nullable enable
using System.Windows;
using System.Windows.Controls;
using NotepadPlusPlus.ViewModels;
using NotepadPlusPlus.Models;

namespace NotepadPlusPlus
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            // Initialize after everything is loaded
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Open initial empty tab after window is fully loaded
            _viewModel.NewFile();
        }

        private void FolderTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is FileSystemItem item)
            {
                _viewModel.SelectedFolderItem = item;
            }
        }

        private void FolderTreeView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (FolderTreeView.SelectedItem is FileSystemItem item && !item.IsDirectory)
            {
                _viewModel.OpenFileFromPath(item.FullPath);
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox && textBox.DataContext is FileItem fileItem)
            {
                fileItem.IsModified = true;
            }
        }
    }
}