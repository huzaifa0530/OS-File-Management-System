
using Microsoft.Win32;
using OsAssignment03.DataStructures;
using OsAssignment03.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OsAssignment03.Services
{
    public class FileService
    {
        private readonly FileSystemLinkedList _fileSystemLinkedList;

        public FileService()
        {
            _fileSystemLinkedList = new FileSystemLinkedList();
        }

        private int GenerateFileId()
        {
            int fileId;

            do
            {
                fileId = Random.Shared.Next(1, int.MaxValue);
            }
            while (_fileSystemLinkedList.FindFile(fileId) != null);

            return fileId;
        }

        public FileSystemModel CreateFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Enter a file name.");

            fileName = fileName.Trim();

            if (string.IsNullOrWhiteSpace(Path.GetExtension(fileName)))
                fileName += ".txt";

            if (!string.Equals(
                Path.GetExtension(fileName),
                ".txt",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Only .txt files are supported.");
            }

            string desktopPath =
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            string filePath = Path.Combine(desktopPath, fileName);

            if (File.Exists(filePath))
                throw new IOException("File already exists on the Desktop.");

            using (File.Create(filePath))
            {
            }

            FileSystemModel file = _fileSystemLinkedList.AddFile(
                GenerateFileId(),
                Path.GetFileNameWithoutExtension(fileName),
                filePath,
                Path.GetExtension(fileName)
            );

            UpdateMetadata(file);

            return file;
        }

        public List<FileSystemModel> GetFiles()
        {
            return _fileSystemLinkedList.GetAllFiles();
        }

        public List<FileSystemModel> GetCharacterNodes(int fileId)
        {
            return _fileSystemLinkedList.GetCharacterNodes(fileId);
        }

        public string GetFileContent(int fileId)
        {
            return _fileSystemLinkedList.GetFileContent(fileId);
        }

        public void UpdateFileContent(int fileId, string content)
        {
            _fileSystemLinkedList.UpdateFileContent(fileId, content);
        }

        public void SaveFile(int fileId)
        {
            FileSystemModel file =
                _fileSystemLinkedList.FindFile(fileId)
                ?? throw new FileNotFoundException("File not found.");

            string content = _fileSystemLinkedList.GetFileContent(fileId);

            File.WriteAllText(file.FilePath, content);

            UpdateMetadata(file);
        }

        // Open multiple existing text files.
        public List<FileSystemModel> OpenFiles()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Open Text Files",
                Multiselect = true,
                Filter = "Text Files (*.txt)|*.txt",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
                return new List<FileSystemModel>();

            List<FileSystemModel> files = new();

            foreach (string filePath in dialog.FileNames)
            {
                files.Add(LoadFileIntoMemory(filePath));
            }

            return files;
        }

        // Open one existing text file.
        public FileSystemModel? OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Open Text File",
                Multiselect = false,
                Filter = "Text Files (*.txt)|*.txt",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
                return null;

            return LoadFileIntoMemory(dialog.FileName);
        }

        private FileSystemModel LoadFileIntoMemory(string filePath)
        {
            string fullPath = Path.GetFullPath(filePath);

            // Prevent duplicate entries in the global linked list.
            FileSystemModel? existingFile = _fileSystemLinkedList
                .GetAllFiles()
                .FirstOrDefault(file =>
                    string.Equals(
                        Path.GetFullPath(file.FilePath),
                        fullPath,
                        StringComparison.OrdinalIgnoreCase));

            string content = File.ReadAllText(fullPath);

            if (existingFile != null)
            {
                _fileSystemLinkedList.UpdateFileContent(
                    existingFile.FileId,
                    content);

                UpdateMetadata(existingFile);

                return existingFile;
            }

            int fileId = GenerateFileId();

            FileSystemModel file = _fileSystemLinkedList.AddFile(
                fileId,
                Path.GetFileNameWithoutExtension(fullPath),
                fullPath,
                Path.GetExtension(fullPath)
            );

            for (int i = 0; i < content.Length; i++)
            {
                _fileSystemLinkedList.AddCharacter(
                    fileId,
                    i,
                    content[i]);
            }

            UpdateMetadata(file);

            return file;
        }

        private void UpdateMetadata(FileSystemModel file)
        {
            FileInfo info = new FileInfo(file.FilePath);
            info.Refresh();

            file.FileSize = info.Length;
            file.CreatedDate = info.CreationTime;
            file.ModifiedDate = info.LastWriteTime;
        }

        // Clears only application memory.
        // Physical files remain untouched.
        public void ClearAllFiles()
        {
            _fileSystemLinkedList.ClearAll();
        }
    }
}
