using OsAssignment03.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OsAssignment03.Services
{
    public record NodeView(string NodeId, char Character, int ThreadNo);

    public record DemoStep(
        int ThreadNo,
        string State,
        string Message,
        List<NodeView> Linked,
        List<NodeView> Lost,
        int Counter);

    public class CriticalSectionDemo
    {
        // Delays make each step visible and make the two threads overlap.
        private const int InsideDelayMs = 600;
        private const int BetweenDelayMs = 200;

        // The shared critical-section lock (used only in WITH LOCK mode).
        private readonly object _criticalLock = new();
        private readonly ManualResetEventSlim _firstHasLock = new(false);

        // Only keeps screen snapshots consistent. It does NOT cover the
        // READ -> WRITE gap, so the race condition still happens.
        private readonly object _snapshotLock = new();

        private readonly FileSystemModel _head = new() { NodeId = "HEAD" };
        private FileSystemModel _tail;
        private int _counter;

        private readonly List<(FileSystemModel Node, int ThreadNo)> _written = new();
        private readonly bool _useLock;
        private readonly Action<DemoStep> _report;

        public CriticalSectionDemo(bool useLock, Action<DemoStep> report)
        {
            _useLock = useLock;
            _report = report;
            _tail = _head;
        }

        public Task RunAsync(string text1, string text2)
        {
            var start = new ManualResetEventSlim(false);

            Task t1 = Task.Factory.StartNew(
                () => { start.Wait(); Insert(1, text1); },
                TaskCreationOptions.LongRunning);

            Task t2 = Task.Factory.StartNew(
                () => { start.Wait(); Insert(2, text2); },
                TaskCreationOptions.LongRunning);

            start.Set();

            return Task.WhenAll(t1, t2);
        }

        private void Insert(int threadNo, string text)
        {
            if (_useLock)
            {
                // Thread 2 starts only after Thread 1 owns the lock
                if (threadNo == 2)
                    _firstHasLock.Wait();

                if (!Monitor.TryEnter(_criticalLock))
                {
                    Report(threadNo, "BLOCKED", $"wants to add \"{text}\", waiting for lock");
                    Monitor.Enter(_criticalLock);
                }

                try
                {
                    Report(threadNo, "LOCKED", $"took the lock for \"{text}\"");

                    if (threadNo == 1)
                        _firstHasLock.Set();

                    // Lock is held for the whole text, so it stays in order
                    foreach (char c in text)
                        CriticalSection(threadNo, c);
                }
                finally
                {
                    Report(threadNo, "RELEASED", "released the lock");
                    Monitor.Exit(_criticalLock);
                }
            }
            else
            {
                foreach (char c in text)
                {
                    CriticalSection(threadNo, c);
                    Thread.Sleep(BetweenDelayMs);
                }
            }

            Report(threadNo, "DONE", "finished");
        }

        private void CriticalSection(int threadNo, char c)
        {
            // 1. READ shared data
            FileSystemModel last;
            int count;

            lock (_snapshotLock)
            {
                last = _tail;
                count = _counter;
            }

            Report(threadNo, "READ",
                $"read tail = {Name(last)}, count = {count} (to add '{c}')");

            // 2. Another thread can run here if there is no lock
            Thread.Sleep(InsideDelayMs);

            // 3. WRITE using the values read earlier (they may be old now)
            var node = new FileSystemModel
            {
                NodeId = $"N{Guid.NewGuid().ToString("N")[..4]}",
                NodeType = FileSystemNodeType.Character,
                Character = c
            };

            lock (_snapshotLock)
            {
                bool stale = last != _tail;

                node.Previous = last;
                last.Next = node;      // may overwrite the other thread's node
                _tail = node;
                _counter = count + 1;  // may overwrite the other thread's count

                _written.Add((node, threadNo));

                Report(threadNo, stale ? "COLLISION" : "WRITE",
                    stale
                        ? $"linked '{c}' after OLD tail {Name(last)} - other node is LOST"
                        : $"linked '{c}' after {Name(last)}, count = {_counter}");
            }

            Thread.Sleep(BetweenDelayMs);
        }

        private static string Name(FileSystemModel node) =>
            node.NodeId == "HEAD" ? "HEAD" : $"'{node.Character}' ({node.NodeId})";

        private void Report(int threadNo, string state, string message)
        {
            lock (_snapshotLock)
            {
                var reachable = new HashSet<FileSystemModel>();
                var linked = new List<NodeView>();

                for (FileSystemModel? n = _head.Next; n != null; n = n.Next)
                {
                    reachable.Add(n);
                    int owner = _written.First(w => w.Node == n).ThreadNo;
                    linked.Add(new NodeView(n.NodeId, n.Character, owner));
                }

                List<NodeView> lost = _written
                    .Where(w => !reachable.Contains(w.Node))
                    .Select(w => new NodeView(w.Node.NodeId, w.Node.Character, w.ThreadNo))
                    .ToList();

                _report(new DemoStep(threadNo, state, message, linked, lost, _counter));
            }
        }
    }
}