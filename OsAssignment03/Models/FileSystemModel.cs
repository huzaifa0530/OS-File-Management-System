using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OsAssignment03.Models
{
    public class FileSystemModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private int _characterCount;
        // info erlated to node
        public string NodeId { get; set; } = string.Empty;
        public FileSystemNodeType NodeType { get; set; }

        // info related to file meta data
        public int FileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        //info relate dto content
        public char Character { get; set; }

        public FileSystemModel? StartNode { get; set; }
        public FileSystemModel? EndNode { get; set; }
        public FileSystemModel? Previous { get; set; }
        public FileSystemModel? Next { get; set; }
        public int CharacterCount
        {
            get => _characterCount;
            set
            {
                if (_characterCount == value)
                    return;

                _characterCount = value;
                OnPropertyChanged();
            }
        }

        protected virtual void OnPropertyChanged(
                [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
