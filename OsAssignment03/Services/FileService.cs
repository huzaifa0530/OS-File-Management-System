using Microsoft.Win32;
using OsAssignment03.DataStructures;
using OsAssignment03.Models;
using System.IO;
using System.Text;//	File, FileInfo, Path, StreamReader, StreamWriter
namespace OsAssignment03.Services
{
    public class FileService
    {


        public FileNode? CreateFile(string fileName)
        {
            if(fileName == null) throw new ArgumentException("File name is required");
            if (!Path.HasExtension(fileName)) fileName += ".txt";
            string desktopPath = Environment.GetFolderPath( Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, fileName);
            if (File.Exists(filePath))
                throw new IOException("File already exists.");
            FileStream stream = File.Create(filePath);
            stream.Dispose();
            FileInfo info = new FileInfo(filePath);
            FileNode file = new FileNode
          {
                FileId = Guid.NewGuid().GetHashCode(),
                FileName = Path.GetFileNameWithoutExtension(fileName),
                Extension = Path.GetExtension(fileName),
                FilePath = filePath,
                FileSize = info.Length,
                CreatedDate = info.CreationTime,
                ModifiedDate = info.LastWriteTime
            };
            return file;
        }
        public List<FileNode> OpenFiles()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = true
            };
            bool? result = openFileDialog.ShowDialog();
            if (result != true)
                return new List<FileNode>();
            List<FileNode> files = new List<FileNode>();
            foreach (string filePath in openFileDialog.FileNames)
            {
                string content = File.ReadAllText(filePath);
                FileNode file = new FileNode
                {   FileId = Guid.NewGuid().GetHashCode(),
                    FileName = Path.GetFileNameWithoutExtension(filePath),
                    Extension = Path.GetExtension(filePath),
                    FilePath = filePath,
                    Content = new CharacterLinkedList()
                };
                foreach (char character in content)
                {
                    file.Content.AddLast(character);
                    }
                UpdateMetadata(file);
                files.Add(file);
            }

            return files;
        }

        public FileNode? OpenFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            bool? result=openFileDialog.ShowDialog();
            string filePath = openFileDialog.FileName;
            if (!File.Exists(filePath))throw new FileNotFoundException("File not found.");
            string content = File.ReadAllText(filePath);
            FileNode file = new FileNode
            {
                FileId = Guid.NewGuid().GetHashCode(),
                FileName = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath),
                FilePath = filePath,
                Content = new CharacterLinkedList()
            };
            foreach (char character in content)
            {
                file.Content.AddLast(character);
            }
            UpdateMetadata(file);
            return file;
        }
public void SaveFile(FileNode file)
        {
            if (file == null)
            { throw new ArgumentNullException(nameof(file)); }
            StringBuilder content = new StringBuilder();
            CharacterNode? current = file.Content.Head;
            while (current != null)
            {
                content.Append(current.character);
                current = current.NextNode;
            }
            File.WriteAllText(file.FilePath, content.ToString());
            UpdateMetadata(file);

        }
        public void UpdateMetadata(FileNode file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            FileInfo info = new FileInfo(file.FilePath);
            info.Refresh();
            file.FileSize = info.Length;
            file.CreatedDate = info.CreationTime;
            file.ModifiedDate = info.LastWriteTime;
        }

      

    }
}
