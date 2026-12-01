
using OsAssignment03.Models;
using OsAssignment03.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OsAssignment03
{
    public partial class MainWindow : Window
    {
        private readonly FileService _fileService = new();

        private readonly HashSet<int> _selectedFileIds = new();

        private FileSystemModel? _currentFile;
        private bool _isLoadingFile;

        public ObservableCollection<FileCardItem> OpenFiles { get; set; }
            = new();

        public ObservableCollection<VisualizationItem> CurrentCharacterNodes
        { get; set; } = new();

        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            UpdateCharacterCount();
        }

        // Add a file to the UI without adding duplicate cards.
        private void AddOrUpdateFile(
            FileSystemModel file,
            bool selectForVisualization = true)
        {
            FileCardItem? existing = OpenFiles.FirstOrDefault(
                item => item.File.FileId == file.FileId);

            if (existing == null)
            {
                existing = new FileCardItem(file);
                OpenFiles.Add(existing);
            }
            else
            {
                existing.File = file;
            }

            if (selectForVisualization)
            {
                existing.IsSelectedForVisualization = true;
                _selectedFileIds.Add(file.FileId);
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            _currentFile = null;

            _isLoadingFile = true;
            try
            {
                editorTextBox.Clear();
                fileNameTextBox.Clear();
            }
            finally
            {
                _isLoadingFile = false;
            }

            UpdateCharacterCount();

            statusTextBlock.Text = "New document";
        }

        private void CreateFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = fileNameTextBox.Text.Trim();

                FileSystemModel file =
                    _fileService.CreateFile(fileName);

                AddOrUpdateFile(file);

                _currentFile = file;

                _isLoadingFile = true;
                try
                {
                    editorTextBox.Clear();
                    fileNameTextBox.Text =
                        file.FileName + file.Extension;
                }
                finally
                {
                    _isLoadingFile = false;
                }

                RefreshNodeVisualization();
                UpdateCharacterCount();

                statusTextBlock.Text =
                    $"Created: {file.FileName}{file.Extension}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Create File Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Open one or multiple existing files.
        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<FileSystemModel> files =
                    _fileService.OpenFiles();

                if (files.Count == 0)
                    return;

                foreach (FileSystemModel file in files)
                {
                    AddOrUpdateFile(file);
                }

                // First selected file becomes the active editor file.
                _currentFile = files[0];

                _isLoadingFile = true;
                try
                {
                    editorTextBox.Text =
                        _fileService.GetFileContent(_currentFile.FileId);

                    fileNameTextBox.Text =
                        _currentFile.FileName + _currentFile.Extension;
                }
                finally
                {
                    _isLoadingFile = false;
                }

                RefreshNodeVisualization();
                UpdateCharacterCount();

                statusTextBlock.Text =
                    $"Opened {files.Count} file(s). " +
                    $"Active: {_currentFile.FileName}{_currentFile.Extension}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Open File Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Clicking a file card opens it in the editor.
        private void FileCard_Click(
            object sender,
            MouseButtonEventArgs e)
        {
            if (sender is not FrameworkElement element ||
                element.DataContext is not FileCardItem item)
                return;

            _currentFile = item.File;

            _isLoadingFile = true;
            try
            {
                editorTextBox.Text =
                    _fileService.GetFileContent(item.File.FileId);

                fileNameTextBox.Text =
                    item.File.FileName + item.File.Extension;
            }
            finally
            {
                _isLoadingFile = false;
            }

            UpdateCharacterCount();

            statusTextBlock.Text =
                $"Editing: {item.File.FileName}{item.File.Extension}";
        }

        // Checkbox controls which files appear in visualization.
        private void FileSelection_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not CheckBox checkBox ||
                checkBox.DataContext is not FileCardItem item)
                return;

            if (item.IsSelectedForVisualization)
                _selectedFileIds.Add(item.File.FileId);
            else
                _selectedFileIds.Remove(item.File.FileId);

            RefreshNodeVisualization();

            e.Handled = true;
        }

        private void ClearAllFiles_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "This will clear all files from the application and " +
                "global linked list.\n\n" +
                "Physical .txt files on your computer will NOT be deleted.\n\n" +
                "Continue?",
                "Clear All Files",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            // Clear the global linked list.
            _fileService.ClearAllFiles();

            // Clear application collections.
            OpenFiles.Clear();
            CurrentCharacterNodes.Clear();
            _selectedFileIds.Clear();

            _currentFile = null;

            _isLoadingFile = true;
            try
            {
                editorTextBox.Clear();
                fileNameTextBox.Clear();
            }
            finally
            {
                _isLoadingFile = false;
            }

            UpdateCharacterCount();

            statusTextBlock.Text =
                "All files cleared from memory. Physical files preserved.";
        }

        private void ClearFileName_Click(
            object sender,
            RoutedEventArgs e)
        {
            fileNameTextBox.Clear();
        }

        private void EditorTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            UpdateCharacterCount();

            if (_isLoadingFile || _currentFile == null)
                return;

            try
            {
                int fileId = _currentFile.FileId;

                string content = editorTextBox.Text;

                _fileService.UpdateFileContent(fileId, content);

                _fileService.SaveFile(fileId);

                RefreshNodeVisualization();

                statusTextBlock.Text =
                    $"Saved automatically: {_currentFile.FileName}";
            }
            catch (Exception ex)
            {
                statusTextBlock.Text = $"Error: {ex.Message}";
            }
        }

        // Builds one combined visualization from selected files.
        private void RefreshNodeVisualization()
        {
            CurrentCharacterNodes.Clear();

            // GetFiles() returns files in global linked-list order.
            List<FileSystemModel> allFiles = _fileService.GetFiles();

            foreach (FileSystemModel file in allFiles)
            {
                if (!_selectedFileIds.Contains(file.FileId))
                    continue;

                // Add a visual heading before each file's characters.
                CurrentCharacterNodes.Add(
                    VisualizationItem.CreateHeader(file));

                List<FileSystemModel> nodes =
                    _fileService.GetCharacterNodes(file.FileId);

                foreach (FileSystemModel node in nodes)
                {
                    CurrentCharacterNodes.Add(
                        VisualizationItem.CreateCharacter(node));
                }
            }
        }

        private void UpdateCharacterCount()
        {
            if (characterCountTextBlock != null &&
                editorTextBox != null)
            {
                characterCountTextBlock.Text =
                    $"Characters: {editorTextBox.Text.Length}";
            }
        }

        // File card wrapper: UI selection is kept outside the linked list.
        public class FileCardItem : INotifyPropertyChanged
        {
            private FileSystemModel _file;
            private bool _isSelectedForVisualization;

            public FileSystemModel File
            {
                get => _file;
                set
                {
                    _file = value;
                    OnPropertyChanged(nameof(File));
                }
            }

            public bool IsSelectedForVisualization
            {
                get => _isSelectedForVisualization;
                set
                {
                    if (_isSelectedForVisualization == value)
                        return;

                    _isSelectedForVisualization = value;
                    OnPropertyChanged(nameof(IsSelectedForVisualization));
                }
            }

            public FileCardItem(FileSystemModel file)
            {
                _file = file;
                _isSelectedForVisualization = false;
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            private void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(propertyName));
            }
        }

        // Display model for the combined visualization.
        public class VisualizationItem
        {
            public bool IsFileHeader { get; set; }

            public string HeaderText { get; set; } = "";

            public string Character { get; set; } = "";

            public string NodeId { get; set; } = "";

            public string PreviousNodeId { get; set; } = "NULL";

            public string NextNodeId { get; set; } = "NULL";

            public static VisualizationItem CreateHeader(
                FileSystemModel file)
            {
                return new VisualizationItem
                {
                    IsFileHeader = true,
                    HeaderText =
                        $"{file.FileName}{file.Extension} " +
                        $"(File ID: {file.FileId})"
                };
            }

            public static VisualizationItem CreateCharacter(
                FileSystemModel node)
            {
                return new VisualizationItem
                {
                    IsFileHeader = false,
                    Character = node.Character.ToString(),
                    NodeId = node.NodeId,
                    PreviousNodeId =
                        node.Previous?.NodeId ?? "NULL",
                    NextNodeId =
                        node.Next?.NodeId ?? "NULL"
                };
            }
        }
    }
}
