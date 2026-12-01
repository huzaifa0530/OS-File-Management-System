
using OsAssignment03.Models;
using System.Text;

namespace OsAssignment03.DataStructures
{
    public class FileSystemLinkedList2
    {
        public FileSystemModel? Head { get; private set; }
        public FileSystemModel? Tail { get; private set; }

        public int Count { get; private set; }

        public int FileCount { get; private set; }

        // Add a new file
        public FileSystemModel AddFile(
            int fileId,
            string fileName,
            string extension,
            string filePath)
        {
            if (fileId <= 0)
                throw new ArgumentException("File ID must be positive.");

            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name is required.");

            if (FindFile(fileId) != null)
                throw new InvalidOperationException("File ID already exists.");

            FileSystemModel file = new FileSystemModel
            {
                NodeType = FileSystemNodeType.File,
                FileId = fileId,
                FileName = fileName,
                Extension = extension,
                FilePath = filePath,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            InsertAfter(Tail, file);

            FileCount++;

            return file;
        }

        // Add a character to a specific file
        public void AddCharacter(int fileId, char character)
        {
            FileSystemModel file = FindFile(fileId)
                ?? throw new KeyNotFoundException("File not found.");

            FileSystemModel node = new FileSystemModel
            {
                NodeType = FileSystemNodeType.Character,
                FileId = fileId,
                Character = character
            };

            if (file.EndNode == null)
            {
                InsertAfter(file, node);

                file.StartNode = node;
                file.EndNode = node;
            }
            else
            {
                InsertAfter(file.EndNode, node);
                file.EndNode = node;
            }

            file.FileSize++;
            file.ModifiedDate = DateTime.Now;
        }

        public void InsertCharacter(int fileId, int index, char character)
        {
            FileSystemModel file = FindFile(fileId)
                ?? throw new KeyNotFoundException("File not found.");

            if (index < 0 || index > file.FileSize)
                throw new ArgumentOutOfRangeException(nameof(index));

            FileSystemModel newNode = new FileSystemModel
            {
                NodeType = FileSystemNodeType.Character,
                FileId = fileId,
                Character = character
            };

            // insert at the beginning
            if (index == 0)
            {
                if (file.StartNode == null)
                {
                    InsertAfter(file, newNode);
                    file.StartNode = newNode;
                    file.EndNode = newNode;
                }
                else // insert before biggining?
                {
                    FileSystemModel oldStart = file.StartNode;

                    InsertAfter(oldStart.Previous, newNode);

                    file.StartNode = newNode;
                }
            }
            // insert at the end
            else if (index == file.FileSize)
            {
                InsertAfter(file.EndNode, newNode);
                file.EndNode = newNode;
            }
            else //insert in the middle
            {
                FileSystemModel current = file.StartNode!;

                for (int i = 0; i < index - 1; i++)
                {
                    current = current.Next!;
                }

                InsertAfter(current, newNode);
            }

            file.FileSize++;
            file.ModifiedDate = DateTime.Now;
        }

        // Find a file using its ID
        public FileSystemModel? FindFile(int fileId)
        {
            FileSystemModel? current = Head;

            while (current != null)
            {
                if (current.NodeType == FileSystemNodeType.File &&
                    current.FileId == fileId)
                {
                    return current;
                }

                current = current.Next;
            }

            return null;
        }

        // Find a file using its name
        public FileSystemModel? FindFile(string fileName)
        {
            FileSystemModel? current = Head;

            while (current != null)
            {
                if (current.NodeType == FileSystemNodeType.File &&
                    string.Equals(
                        current.FileName,
                        fileName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return current;
                }

                current = current.Next;
            }

            return null;
        }

        // Retrieve file content
        public string GetFileContent(int fileId)
        {
            FileSystemModel file = FindFile(fileId)
                ?? throw new KeyNotFoundException("File not found.");

            StringBuilder content = new StringBuilder();

            FileSystemModel? current = file.StartNode;

            while (current != null)
            {
                content.Append(current.Character);

                if (current == file.EndNode)
                    break;

                current = current.Next;
            }

            return content.ToString();
        }

        // Rename a file
        public bool RenameFile(int fileId, string newName)
        {
            FileSystemModel? file = FindFile(fileId);

            if (file == null)
                return false;

            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("File name is required.");

            file.FileName = newName;
            file.ModifiedDate = DateTime.Now;

            return true;
        }

        // Delete a file and its content
        public bool DeleteFile(int fileId)
        {
            FileSystemModel? file = FindFile(fileId);

            if (file == null)
                return false;

            FileSystemModel? current = file.StartNode;

            while (current != null)
            {
                FileSystemModel? next = current.Next;
                bool isLastCharacter = current == file.EndNode;

                RemoveNode(current);

                if (isLastCharacter)
                    break;

                current = next;
            }

            RemoveNode(file);

            FileCount--;

            return true;
        }

        // Return all file metadata nodes
        public List<FileSystemModel> GetAllFiles()
        {
            List<FileSystemModel> files = new List<FileSystemModel>();

            FileSystemModel? current = Head;

            while (current != null)
            {
                if (current.NodeType == FileSystemNodeType.File)
                    files.Add(current);

                current = current.Next;
            }

            return files;
        }

        // Insert a node after another node
        private void InsertAfter(
            FileSystemModel? previousNode,
            FileSystemModel newNode)
        {
            if (previousNode == null)
            {
                newNode.Previous = null;
                newNode.Next = Head;

                if (Head != null)
                    Head.Previous = newNode;
                else
                    Tail = newNode;

                Head = newNode;
            }
            else
            {
                newNode.Previous = previousNode;
                newNode.Next = previousNode.Next;

                if (previousNode.Next != null)
                    previousNode.Next.Previous = newNode;
                else
                    Tail = newNode;

                previousNode.Next = newNode;
            }

            Count++;
        }

        // Remove a node from the linked list
        private void RemoveNode(FileSystemModel node)
        {
            if (node.Previous != null)
                node.Previous.Next = node.Next;
            else
                Head = node.Next;

            if (node.Next != null)
                node.Next.Previous = node.Previous;
            else
                Tail = node.Previous;

            node.Previous = null;
            node.Next = null;

            Count--;
        }

        // Display the complete linked list
        public string DisplayLinkedList()
        {
            StringBuilder result = new StringBuilder();

            result.AppendLine("========== FILE SYSTEM LINKED LIST ==========");
            result.AppendLine($"Total Nodes : {Count}");
            result.AppendLine($"Total Files : {FileCount}");
            result.AppendLine($"Head        : {Head?.NodeId ?? "NULL"}");
            result.AppendLine($"Tail        : {Tail?.NodeId ?? "NULL"}");
            result.AppendLine("---------------------------------------------");

            FileSystemModel? current = Head;

            while (current != null)
            {
                result.AppendLine($"Node ID  : {current.NodeId}");
                result.AppendLine($"Type     : {current.NodeType}");

                if (current.NodeType == FileSystemNodeType.File)
                {
                    result.AppendLine($"File ID  : {current.FileId}");
                    result.AppendLine($"Name     : {current.FileName}{current.Extension}");
                    result.AppendLine($"Size     : {current.FileSize}");
                    result.AppendLine($"Start    : {current.StartNode?.NodeId ?? "NULL"}");
                    result.AppendLine($"End      : {current.EndNode?.NodeId ?? "NULL"}");
                }
                else
                {
                    result.AppendLine($"Character: {GetCharacterDisplay(current.Character)}");
                }

                result.AppendLine($"Previous : {current.Previous?.NodeId ?? "NULL"}");
                result.AppendLine($"Next     : {current.Next?.NodeId ?? "NULL"}");
                result.AppendLine("---------------------------------------------");

                current = current.Next;
            }

            return result.ToString();
        }

        private static string GetCharacterDisplay(char character)
        {
            return character switch
            {
                '\n' => "\\n (New Line)",
                '\r' => "\\r (Carriage Return)",
                '\t' => "\\t (Tab)",
                ' ' => "[SPACE]",
                _ => character.ToString()
            };
        }

        // Clear the entire linked list
        public void Clear()
        {
            FileSystemModel? current = Head;

            while (current != null)
            {
                FileSystemModel? next = current.Next;

                current.Previous = null;
                current.Next = null;
                current.StartNode = null;
                current.EndNode = null;

                current = next;
            }

            Head = null;
            Tail = null;

            Count = 0;
            FileCount = 0;
        }
    }
}
