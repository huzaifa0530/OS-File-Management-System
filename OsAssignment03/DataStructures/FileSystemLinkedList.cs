using Microsoft.VisualBasic;
using OsAssignment03.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Windows.Markup;

namespace OsAssignment03.DataStructures
{
    public class FileSystemLinkedList
    {

        public FileSystemModel Head { get; set; }
        public FileSystemModel Tail { get; set; }
        public FileSystemNodeType NodeType { get; set; }
        public int count { get; set; }
        public int fileCount { get; set; }
        public FileSystemModel CreateNode()
        {
            FileSystemModel newNode = new FileSystemModel();
            newNode.NodeId = $"N{Guid.NewGuid().ToString("N")[..8]}";

            return newNode;
        }
        public FileSystemModel AddFile(int fileId, string filename, string filepath,string extention)
        {
            FileSystemModel node = new FileSystemModel
            {
                NodeId = $"N{Guid.NewGuid().ToString("N")[..8]}",
                NodeType = FileSystemNodeType.File,
                FileId = fileId,
                FileName = filename,
                FilePath = filepath,
                Extension = extention,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };
            InsertAfter(Tail, node);
            fileCount++;
            return node;
        }

        public void InsertAfter(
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
                FileSystemModel? tmp = previousNode.Next;

                newNode.Previous = previousNode;
                newNode.Next = tmp;

                if (tmp != null)
                {
                    tmp.Previous = newNode;
                }
                else
                {
                    Tail = newNode;
                }

                previousNode.Next = newNode;
            }

            count++;
        }

        //public void AddCharacter(int fileId, int index, char character)
        //{
        //    FileSystemModel file = FindFile(fileId)
        //        ?? throw new KeyNotFoundException("File not found.");


        //    if (index < 0 || index > file.CharacterCount)
        //        throw new ArgumentOutOfRangeException(nameof(index));


        //    FileSystemModel newNode = new FileSystemModel
        //    {
        //        NodeType = FileSystemNodeType.Character,
        //        FileId = fileId,
        //        Character = character
        //    };

        //    // insert at the beginning
        //    if (file.CharacterCount == 0)
        //    {
        //        if (file.StartNode == null)
        //        {
        //            InsertAfter(file, newNode);
        //            file.StartNode = newNode;
        //            file.EndNode = newNode;
        //        }
        //        else // insert before biggining?
        //        {
        //            FileSystemModel oldStart = file.StartNode;

        //            InsertAfter(oldStart.Previous, newNode);

        //            file.StartNode = newNode;
        //        }
        //    }
        //    // insert at the end
        //    else if (index == file.FileSize)
        //    {
        //        InsertAfter(file.EndNode, newNode);
        //        file.EndNode = newNode;
        //    }
        //    else //insert in the middle
        //    {
        //        FileSystemModel current = file.StartNode!;

        //        for (int i = 0; i < index - 1; i++)
        //        {
        //            current = current.Next!;
        //        }

        //        InsertAfter(current, newNode);
        //    }

        //    file.FileSize++;
        //    file.ModifiedDate = DateTime.Now;
        //}
        public void AddCharacter(int fileId, int index, char character)
        {
            FileSystemModel file = FindFile(fileId)
                ?? throw new KeyNotFoundException("File not found.");

            if (index < 0 || index > file.CharacterCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            FileSystemModel newNode = new FileSystemModel
            {
                NodeId = $"N{Guid.NewGuid().ToString("N")[..8]}",
                NodeType = FileSystemNodeType.Character,
                FileId = fileId,
                Character = character
            };

            // insert biginning (fisrt charcter)
            if (file.CharacterCount == 0)
            {
                InsertAfter(file, newNode);

                file.StartNode = newNode;
                file.EndNode = newNode;
            }
            // insert before bigging
            else if (index == 0)
            {
                InsertAfter(file, newNode);
                file.StartNode = newNode;
            }
            //insert end(last node)
            else if (index == file.CharacterCount)
            {
                InsertAfter(file.EndNode, newNode);
                file.EndNode = newNode;
            }
            // insert in specific position
            else
            {
                FileSystemModel current = file.StartNode!;

                for (int i = 0; i < index - 1; i++)
                    current = current.Next!;

                InsertAfter(current, newNode);
            }

            file.CharacterCount++;
            file.ModifiedDate = DateTime.Now;
        }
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

        public string GetFileContent(int fileId)
        {
            FileSystemModel? file = FindFile(fileId);

            if (file == null)
                throw new KeyNotFoundException($"File with ID {fileId} was not found.");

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


        public void RemoveNode(FileSystemModel node)
        {
            if (node.Previous != null)
            {
                node.Previous.Next = node.Next;
            }
            else
            {
                Head = node.Next;
            }
            if (node.Next != null)
            {
                node.Next.Previous = node.Previous;
            }
            else
            {
                Tail = node.Previous;
            }
            node.Previous = null;
            node.Next = null;

            count--;
        }

        public void UpdateFileContent(int fileId, string content)
        {
            FileSystemModel file = FindFile(fileId);
    
            FileSystemModel? current = file.StartNode;
            while (current != null &&
                   current.FileId == fileId &&
                   current.NodeType == FileSystemNodeType.Character)
            {
                FileSystemModel? next = current.Next;

                RemoveNode(current);

                current = next;
            }
            file.StartNode = null;
            file.EndNode = null;
            file.CharacterCount = 0;
            for (int i = 0; i < content.Length; i++)
            {
                AddCharacter(fileId, i, content[i]);
            }

            file.ModifiedDate = DateTime.Now;
        }
        public List<FileSystemModel> GetCharacterNodes(int fileId)
        {
            FileSystemModel file = FindFile(fileId)
                ?? throw new KeyNotFoundException("File not found.");

            List<FileSystemModel> nodes = new();

            FileSystemModel? current = file.StartNode;

            while (current != null &&
                   current.NodeType == FileSystemNodeType.Character &&
                   current.FileId == fileId)
            {
                nodes.Add(current);

                if (current == file.EndNode)
                    break;

                current = current.Next;
            }

            return nodes;
        }

        public void ClearAll()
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

            count = 0;
            fileCount = 0;
        }

    }
}
