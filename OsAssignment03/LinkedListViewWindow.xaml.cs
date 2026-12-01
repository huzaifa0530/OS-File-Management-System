
using OsAssignment03.Models;
using OsAssignment03.Services;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace OsAssignment03
{
    public partial class LinkedListViewWindow : Window
    {
        private readonly FileService _fileService = new FileService();


        public LinkedListViewWindow()
        {
            InitializeComponent();

    
            //DisplayHistory();
        }

        //private void OpenFiles_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        List<FileNode> selectedFiles = _fileService.OpenFiles();

        //        if (selectedFiles.Count == 0)
        //            return;

        //        foreach (FileNode file in selectedFiles)
        //        {
        //            string path = Path.GetFullPath(file.FilePath);

        //            int index = _files.FindIndex(
        //                f => string.Equals(
        //                    Path.GetFullPath(f.FilePath),
        //                    path,
        //                    System.StringComparison.OrdinalIgnoreCase));

        //            if (index >= 0)
        //                _files[index] = file;
        //            else
        //                _files.Add(file);
        //        }

        //        DisplayHistory();
        //    }
        //    catch (System.Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Open Files Error");
        //    }
        //}

        //private void RefreshHistory_Click(object sender, RoutedEventArgs e)
        //{
        //    DisplayHistory();
        //}

        //private void DisplayHistory()
        //{
        //    fileCountTextBlock.Text = _files.Count.ToString();

        //    StringBuilder history = new StringBuilder();

        //    history.AppendLine("========== MULTI-FILE HISTORY ==========");

        //    for (int i = 0; i < _files.Count; i++)
        //    {
        //        FileNode file = _files[i];

        //        history.AppendLine();
        //        history.AppendLine("========================================");
        //        history.AppendLine($"FILE {i + 1}: {file.FileName}{file.Extension}");
        //        history.AppendLine("========================================");

        //        history.AppendLine();
        //        history.AppendLine("FILE METADATA");
        //        history.AppendLine($"File ID       : {file.FileId}");
        //        history.AppendLine($"File Name     : {file.FileName}");
        //        history.AppendLine($"Extension     : {file.Extension}");
        //        history.AppendLine($"File Path     : {file.FilePath}");
        //        history.AppendLine($"File Size     : {file.FileSize} bytes");
        //        history.AppendLine($"Created Date  : {file.CreatedDate}");
        //        history.AppendLine($"Modified Date : {file.ModifiedDate}");

        //        history.AppendLine();
        //        history.AppendLine("CHARACTER LINKED LIST");
        //        history.AppendLine(file.Content.GetLinkedListHistory());

        //        history.AppendLine();
        //        history.AppendLine("========== END OF FILE ==========");
        //    }

        //    historyTextBox.Text = history.ToString();
        //}

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CopyHistory_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(historyTextBox.Text);
            MessageBox.Show("History copied successfully!");
        }
    }
}
