using System;
using System.Collections.Generic;
using System.Text;

namespace OsAssignment03.Models
{
    public class CharacterNode
    {
        public string NodeId { get; set; } = string.Empty;
        public CharacterNode? prevNode { get; set; }

        public char character { get; set; }
        public CharacterNode? NextNode { get; set; }

    }
}
