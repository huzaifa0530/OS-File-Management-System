
using System;
using OsAssignment03.DataStructures;

namespace OsAssignment03.Models
{
    public class FileNode
    {
        public int FileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public CharacterLinkedList Content { get; set; } = new CharacterLinkedList();
        public FileNode? PreviousFile { get; set; }
        public FileNode? NextFile { get; set; }
    }
}
