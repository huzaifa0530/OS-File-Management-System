using OsAssignment03.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OsAssignment03
{
    public partial class CriticalSectionWindow : Window
    {
        private const int MaxCharacters = 16;

        private readonly string _text1;
        private readonly string _text2;

        public CriticalSectionWindow(string editorText)
        {
            InitializeComponent();

            string text = editorText.Replace("\r", "").Replace("\n", "");

            if (text.Length > MaxCharacters)
                text = text[..MaxCharacters];

            int half = (text.Length + 1) / 2;
            _text1 = text[..half];
            _text2 = text[half..];

            inputTextBlock.Text =
                $"Editor text used: \"{text}\"   |   " +
                $"Thread 1 adds \"{_text1}\"   |   Thread 2 adds \"{_text2}\"";
        }

        private void RunWithout_Click(object sender, RoutedEventArgs e) =>
            Run(false, withoutT1, withoutT2, withoutLinked,
                withoutLost, withoutSummary, withoutLog);

        private void RunWith_Click(object sender, RoutedEventArgs e) =>
            Run(true, withT1, withT2, withLinked,
                withLost, withSummary, withLog);

        private async void Run(
            bool useLock,
            TextBlock thread1Status,
            TextBlock thread2Status,
            WrapPanel linkedPanel,
            WrapPanel lostPanel,
            TextBlock summary,
            ListBox log)
        {
            withoutButton.IsEnabled = withButton.IsEnabled = false;

            log.Items.Clear();
            linkedPanel.Children.Clear();
            lostPanel.Children.Clear();
            summary.Text = "Running...";
            thread1Status.Text = "Thread 1: starting";
            thread2Status.Text = "Thread 2: starting";

            DemoStep? lastStep = null;

            var demo = new CriticalSectionDemo(useLock, step =>
                Dispatcher.BeginInvoke(() =>
                {
                    lastStep = step;

                    TextBlock status =
                        step.ThreadNo == 1 ? thread1Status : thread2Status;

                    status.Text =
                        $"Thread {step.ThreadNo}: [{step.State}] {step.Message}";

                    log.Items.Add(
                        $"{DateTime.Now:ss.fff}  T{step.ThreadNo} {step.State}: {step.Message}");
                    log.ScrollIntoView(log.Items[^1]);

                    Draw(linkedPanel, step.Linked, false);
                    Draw(lostPanel, step.Lost, true);
                }));

            try
            {
                await demo.RunAsync(_text1, _text2);

                // Wait until all queued screen updates are finished
                await Dispatcher.InvokeAsync(
                    () => { },
                    System.Windows.Threading.DispatcherPriority.Background);

                if (lastStep != null)
                {
                    int expected = _text1.Length + _text2.Length;
                    string result = new(
                        lastStep.Linked.Select(n => n.Character).ToArray());

                    summary.Text =
                        $"Expected nodes: {expected}   Linked: {lastStep.Linked.Count}   " +
                        $"Lost: {lastStep.Lost.Count}   Counter: {lastStep.Counter}\n" +
                        $"Final text: \"{result}\"\n" +
                        (lastStep.Linked.Count == expected
                            ? "NO DATA LOST"
                            : "RACE CONDITION - DATA LOST");
                }
            }
            catch (Exception ex)
            {
                summary.Text = $"Error: {ex.Message}";
            }
            finally
            {
                withoutButton.IsEnabled = withButton.IsEnabled = true;
            }
        }

        private static void Draw(
            WrapPanel panel,
            List<NodeView> nodes,
            bool lost)
        {
            panel.Children.Clear();

            foreach (NodeView node in nodes)
            {
                Brush color =
                    lost ? Brushes.MistyRose :
                    node.ThreadNo == 1 ? Brushes.LightBlue : Brushes.Moccasin;

                panel.Children.Add(new Border
                {
                    Background = color,
                    BorderBrush = lost ? Brushes.Red : Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(8, 4, 8, 4),
                    Margin = new Thickness(0, 0, 4, 4),
                    Child = new TextBlock
                    {
                        Text = $"{node.Character}\n{node.NodeId}\nT{node.ThreadNo}",
                        TextAlignment = TextAlignment.Center,
                        FontSize = 11
                    }
                });

                if (!lost)
                {
                    panel.Children.Add(new TextBlock
                    {
                        Text = "⇄",
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 0, 4, 0)
                    });
                }
            }

            // Remove the arrow after the last node
            if (!lost && panel.Children.Count > 0)
                panel.Children.RemoveAt(panel.Children.Count - 1);
        }
    }
}