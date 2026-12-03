
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OsAssignment03.Models;

public enum FileSystemNodeType
{
    File,
    Character
}

public class FileSystemModel : INotifyPropertyChanged
{
    private long _fileSize;
    private int _characterCount;
    private DateTime _modifiedDate;

    public string NodeId { get; set; } = string.Empty;
    public FileSystemNodeType NodeType { get; set; }

    // File information
    public int FileId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;

    // File statistics
    public long FileSize
    {
        get => _fileSize;
        set
        {
            if (_fileSize != value)
            {
                _fileSize = value;
                OnPropertyChanged();
            }
        }
    }

    public int CharacterCount
    {
        get => _characterCount;
        set
        {
            if (_characterCount != value)
            {
                _characterCount = value;
                OnPropertyChanged();
            }
        }
    }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime ModifiedDate
    {
        get => _modifiedDate;
        set
        {
            if (_modifiedDate != value)
            {
                _modifiedDate = value;
                OnPropertyChanged();
            }
        }
    }

    // Character information
    public char Character { get; set; }

    // File character boundaries
    public FileSystemModel? StartNode { get; set; }
    public FileSystemModel? EndNode { get; set; }

    // Global memory linked-list references
    public FileSystemModel? Previous { get; set; }
    public FileSystemModel? Next { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
