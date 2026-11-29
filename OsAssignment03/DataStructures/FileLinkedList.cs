
using System;
using System.Collections.Generic;
using OsAssignment03.Models;

namespace OsAssignment03.DataStructures
{
    public class FileLinkedList
    {
        public FileNode? Head { get; set; }
        public FileNode? Tail { get; set; }
        public int Count { get; private set; }
        public void AddLast(FileNode file)
        {
            if (file == null)
                throw new ArgumentNullException(nameof(file));

            file.PreviousFile = Tail;
            file.NextFile = null;

            if (Head == null)
            {
                Head = file;
                Tail = file;
            }
            else
            {
                Tail!.NextFile = file;
                Tail = file;
            }

            Count++;
        }
        public void AddFirst(FileNode file)
        {
            if (file == null)
                throw new ArgumentNullException(nameof(file));

            file.PreviousFile = null;
            file.NextFile = Head;

            if (Head == null)
            {
                Head = file;
                Tail = file;
            }
            else
            {
                Head.PreviousFile = file;
                Head = file;
            }

            Count++;
        }
        public FileNode? FindFile(int fileId)
        {
            FileNode? current = Head;

            while (current != null)
            {
                if (current.FileId == fileId)
                    return current;

                current = current.NextFile;
            }

            return null;
        }
        public FileNode? FindFile(string fileName)
        {
            FileNode? current = Head;

            while (current != null)
            {
                if (string.Equals(
                    current.FileName,
                    fileName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return current;
                }

                current = current.NextFile;
            }

            return null;
        }
        public bool Remove(int fileId)
        {
            FileNode? file = FindFile(fileId);

            if (file == null)
                return false;

            if (file.PreviousFile != null)
                file.PreviousFile.NextFile = file.NextFile;
            else
                Head = file.NextFile;

            if (file.NextFile != null)
                file.NextFile.PreviousFile = file.PreviousFile;
            else
                Tail = file.PreviousFile;

            file.PreviousFile = null;
            file.NextFile = null;
            Count--;

            return true;
        }
        public List<FileNode> GetAllFiles()
        {
            List<FileNode> files = new List<FileNode>();

            FileNode? current = Head;

            while (current != null)
            {
                files.Add(current);
                current = current.NextFile;
            }

            return files;
        }
        public void Clear()
        {
            FileNode? current = Head;
            while (current != null)
            {
                FileNode? next = current.NextFile;

                current.PreviousFile = null;
                current.NextFile = null;

                current = next;
            }
            Head = null;
            Tail = null;
            Count = 0;
        }
    }
}
