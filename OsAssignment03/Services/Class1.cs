using Microsoft.Win32;
using OsAssignment03.DataStructures;
using OsAssignment03.Models;
using System.IO;
using System.Text;
namespace OsAssignment03.Services
{
    public class FileService222
    {

        private readonly FileSystemLinkedList _fileSystemLinkedList;

        public FileService222()
        {
            _fileSystemLinkedList = new FileSystemLinkedList();
        }
        public List<FileSystemModel> GetCharacterNodes(int fileId)
        {
            return _fileSystemLinkedList.GetCharacterNodes(fileId);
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
        public FileSystemModel? CreateFile(string fileName)
        {
            if (Path.GetExtension(fileName) != ".txt")
            {
                throw new ArgumentException("Only .txt file");
            }
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, fileName);
            if (File.Exists(filePath))
            {
                throw new IOException("File already exists");
            }
            FileStream stream = File.Create(filePath);
            stream.Dispose();
            FileInfo info = new FileInfo(filePath);

            int fileId = GenerateFileId();
            FileSystemModel file = _fileSystemLinkedList.AddFile(
                       fileId,
                       Path.GetFileNameWithoutExtension(fileName),
                       filePath,
                       Path.GetExtension(fileName)
                   );


            return file;
        }

        public List<FileSystemModel> GetFiles()
        {
            return _fileSystemLinkedList.GetAllFiles();
        }
        public List<FileSystemModel> OpenFiles()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Text Files (*.txt)|*.txt"
            };

            if (dialog.ShowDialog() != true)
                return new List<FileSystemModel>();

            List<FileSystemModel> files = new List<FileSystemModel>();

            foreach (string filePath in dialog.FileNames)
            {
                FileSystemModel file = LoadFileIntoMemory(filePath);
                files.Add(file);
            }

            return files;
        }

        public FileSystemModel? OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt"
            };

            if (dialog.ShowDialog() != true)
                return null;

            return LoadFileIntoMemory(dialog.FileName);
        }


        private FileSystemModel LoadFileIntoMemory(string filePath)
        {
            string content = File.ReadAllText(filePath);

            int fileId = GenerateFileId();

            FileSystemModel file = _fileSystemLinkedList.AddFile(
                fileId,
                Path.GetFileNameWithoutExtension(filePath),
                filePath,
                Path.GetExtension(filePath)
            );
            for (int i = 0; i < content.Length; i++)
            {
                _fileSystemLinkedList.AddCharacter(fileId, i, content[i]);
            }

            UpdateMetadata(file);

            return file;
        }

        public void SaveFile(int fileId)
        {
            FileSystemModel? file = _fileSystemLinkedList.FindFile(fileId);

            if (file == null)
            {
                throw new FileNotFoundException("File not found.");
            }

            StringBuilder content = new StringBuilder();

            FileSystemModel? current = file.StartNode;

            while (current != null)
            {
                content.Append(current.Character);

                if (current == file.EndNode)
                    break;

                current = current.Next;
            }

            File.WriteAllText(file.FilePath, content.ToString());

            file.ModifiedDate = DateTime.Now;
        }
        private void UpdateMetadata(FileSystemModel file)
        {
            FileInfo info = new FileInfo(file.FilePath);

            info.Refresh();

            file.FileSize = info.Length;
            file.CreatedDate = info.CreationTime;
            file.ModifiedDate = info.LastWriteTime;
        }
        public void UpdateFileContent(int fileId, string content)
        {
            _fileSystemLinkedList.UpdateFileContent(fileId, content);
        }
        public string GetFileContent(int fileId)
        {
            return _fileSystemLinkedList.GetFileContent(fileId);
        }

    }
}
