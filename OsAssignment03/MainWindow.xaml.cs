
using OsAssignment03.Models;
using OsAssignment03.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace OsAssignment03
{
    public partial class MainWindow : Window
    {
        private readonly FileService _fileService = new FileService();

        private readonly List<FileNode> _files = new List<FileNode>();

        private FileNode? _currentFile;

        public MainWindow()
        {
            InitializeComponent();
            UpdateCharacterCount();
        }

        private void AddOrUpdateFile(FileNode file)
        {
            string fullPath = Path.GetFullPath(file.FilePath);

            int existingIndex = _files.FindIndex(
                f => string.Equals(
                    Path.GetFullPath(f.FilePath),
                    fullPath,
                    StringComparison.OrdinalIgnoreCase));

            if (existingIndex >= 0)
                _files[existingIndex] = file;
            else
                _files.Add(file);
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            _currentFile = null;

            editorTextBox.Clear();
            fileNameTextBox.Clear();

            statusTextBlock.Text = "New document";

            UpdateCharacterCount();
        }

        private void CreateFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = fileNameTextBox.Text.Trim();

                FileNode? file = _fileService.CreateFile(fileName);

                if (file == null)
                    return;

                AddOrUpdateFile(file);

                _currentFile = file;

                editorTextBox.Clear();

                fileNameTextBox.Text =
                    file.FileName + file.Extension;

                statusTextBlock.Text =
                    $"Created: {file.FileName}{file.Extension}";

                UpdateCharacterCount();

                MessageBox.Show("File created successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Create File Error");
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<FileNode> selectedFiles = _fileService.OpenFiles();

                if (selectedFiles.Count == 0)
                    return;

                foreach (FileNode file in selectedFiles)
                {
                    AddOrUpdateFile(file);
                }

                // First selected file becomes the active editor file.
                _currentFile = selectedFiles[0];

                editorTextBox.Text =
                    _currentFile.Content.GetContent();

                fileNameTextBox.Text =
                    _currentFile.FileName + _currentFile.Extension;

                statusTextBlock.Text =
                    $"Opened {selectedFiles.Count} file(s). Active: " +
                    $"{_currentFile.FileName}{_currentFile.Extension}";

                UpdateCharacterCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open File Error");
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentFile == null)
                {
                    MessageBox.Show(
                        "Please create or open a file first.");

                    return;
                }

                _currentFile.Content.Clear();

                foreach (char character in editorTextBox.Text)
                {
                    _currentFile.Content.AddLast(character);
                }

                _fileService.SaveFile(_currentFile);

                statusTextBlock.Text =
                    $"Saved: {_currentFile.FileName}{_currentFile.Extension}";

                MessageBox.Show("File saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save File Error");
            }
        }

        private void ClearFileName_Click(object sender, RoutedEventArgs e)
        {
            fileNameTextBox.Clear();
        }

        private void EditorTextBox_TextChanged(
            object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateCharacterCount();
        }

        private void UpdateCharacterCount()
        {
            if (characterCountTextBlock != null)
            {
                characterCountTextBlock.Text =
                    $"Characters: {editorTextBox.Text.Length}";
            }
        }

        private void ViewHistory_Click(object sender, RoutedEventArgs e)
        {
            if (_files.Count == 0)
            {
                MessageBox.Show(
                    "Please create or open at least one file first.");

                return;
            }

            // Update only the active file's linked list
            // using the latest editor content.
            if (_currentFile != null)
            {
                _currentFile.Content.Clear();

                foreach (char character in editorTextBox.Text)
                {
                    _currentFile.Content.AddLast(character);
                }
            }

            LinkedListViewWindow historyWindow =
                new LinkedListViewWindow(_files);

            historyWindow.Owner = this;

            historyWindow.ShowDialog();
        }
    }
}
