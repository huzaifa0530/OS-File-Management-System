
using OsAssignment03.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OsAssignment03.DataStructures
{
    public class CharacterLinkedList
    {
        public CharacterNode? Head { get; set; }
        public CharacterNode? Tail { get; set; }

        public int Count { get; private set; }
        private CharacterNode CreateNode(char character)
        {
            return new CharacterNode
            {
                NodeId = $"N{Guid.NewGuid().ToString("N")[..8]}",
                character = character
            };
        }

        public void AddLast(char character)
        {
              CharacterNode newNode = CreateNode(character);
            if (Head == null)
            {
                Head = newNode;
                Tail = newNode;
            }
            else
            {
                newNode.prevNode = Tail;
                Tail!.NextNode = newNode;
                Tail = newNode;
            }

            Count++;
        }

        public void AddFirst(char character)
        {
            CharacterNode newNode = CreateNode(character);

            if (Head == null)
            {
                Head = newNode;
                Tail = newNode;
            }
            else
            {
                Head.prevNode = newNode;
                newNode.NextNode = Head;
                Head = newNode;
            }

            Count++;
        }

        public void InsertAfter(char targetCharacter, char newCharacter)
        {
            CharacterNode? targetNode = FindNode(targetCharacter);

            if (targetNode != null)
            {
                CharacterNode newNode = CreateNode(newCharacter);

                CharacterNode? temporary = targetNode.NextNode;

                targetNode.NextNode = newNode;
                newNode.NextNode = temporary;
                newNode.prevNode = targetNode;

                if (temporary != null)
                {
                    temporary.prevNode = newNode;
                }
                else
                {
                    Tail = newNode;
                }

                Count++;
            }
            else
            {
                Console.WriteLine("not found");
            }
        }

        public void Remove(char targetCharacter)
        {
            CharacterNode? targetNode = FindNode(targetCharacter);

            if (targetNode != null)
            {
                CharacterNode? last = targetNode.NextNode;
                CharacterNode? start = targetNode.prevNode;

                if (targetNode == Head && targetNode == Tail)
                {
                    Head = null;
                    Tail = null;
                }
                else if (targetNode == Head)
                {
                    Head = last;
                    Head!.prevNode = null;
                }
                else if (targetNode == Tail)
                {
                    Tail = start;
                    Tail!.NextNode = null;
                }
                else
                {
                    start!.NextNode = last;
                    last!.prevNode = start;
                }

                targetNode.NextNode = null;
                targetNode.prevNode = null;

                Count--;
            }
            else
            {
                Console.WriteLine("not found");
            }
        }

        public CharacterNode? FindNode(char character)
        {
            CharacterNode? current = Head;

            while (current != null)
            {
                if (current.character == character)
                {
                    return current;
                }

                current = current.NextNode;
            }

            return null;
        }

        public void Clear()
        {
            Head = null;
            Tail = null;
            Count = 0;
        }

        public string GetContent()
        {
            string content = "";
            CharacterNode? current = Head;

            while (current != null)
            {
                content += current.character;
                current = current.NextNode;
            }

            return content;
        }
        public string GetLinkedListHistory()
        {
            StringBuilder history = new StringBuilder();

            history.AppendLine("========== CHARACTER LINKED LIST ==========");
            history.AppendLine($"Type  : Doubly Linked List");
            history.AppendLine($"Count : {Count}");
            history.AppendLine($"Head  : {Head?.NodeId ?? "NULL"}");
            history.AppendLine($"Tail  : {Tail?.NodeId ?? "NULL"}");
            history.AppendLine();
            history.AppendLine("--------------- NODE DETAILS ---------------");

            CharacterNode? current = Head;

            while (current != null)
            {
                history.AppendLine($"Node ID   : {current.NodeId}");
                history.AppendLine($"Character : {GetCharacterDisplay(current.character)}");
                history.AppendLine($"Previous  : {current.prevNode?.NodeId ?? "NULL"}");
                history.AppendLine($"Next      : {current.NextNode?.NodeId ?? "NULL"}");
                history.AppendLine("---------------------------------------------");

                current = current.NextNode;
            }

            history.AppendLine("============== END OF HISTORY ==============");

            return history.ToString();
        }

        private string GetCharacterDisplay(char character)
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

}
}
