using red_black_tree_exercise.Entities;
using red_black_tree_exercise.Enums;
namespace red_black_tree_exercise;

public class RedBlackTree
{
    public Node Nill { get; set; } = null!;
    public Node Root { get; set; } = null!;

    public RedBlackTree(int value)
    {
        Nill = new Node(NodeColor.Black, null, null, null, null);
        Root = new Node(NodeColor.Black, Nill, Nill, Nill, value);

    }


    public void NewNode(int value)
    {
        Node newNode = new(NodeColor.Black, Root, Nill, Nill, value);
        AddNode(Root, newNode);

    }
    public void AddNode(Node parentNode, Node insertedNode)
    {
        if (parentNode.Value < insertedNode.Value)//vai pra direita
        {
            if (parentNode.Right?.Value is not null)
            {
                AddNode(parentNode.Right, insertedNode);
            }
            else
            {
                parentNode.Right = insertedNode;
            }
        }
        else //vai pra esquerda
        {
            if (parentNode.Left?.Value is not null)
            {
                AddNode(parentNode.Left, insertedNode);
            }
            else
            {
                parentNode.Left = insertedNode;
            }
        }
    }




    public void Print()
    {
        PrintHelper(Root, "", true, true);
    }

    private void PrintHelper(Node? node, string indent, bool isRight, bool isRoot)
    {
        if (node == null || node.Value == null)
            return;


        PrintHelper(node.Right, indent + (isRoot ? "        " : (isRight ? "        " : "│       ")), true, false);

        Console.Write(indent);


        if (!isRoot)
        {
            Console.Write(isRight ? "┌────── " : "└────── ");
        }
        else
        {
            Console.Write("       ");
        }

        if (node.Color == NodeColor.Red)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{node.Value}");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"{node.Value}");
        }
        Console.ResetColor();

        PrintHelper(node.Left, indent + (isRoot ? "        " : (isRight ? "│       " : "        ")), false, false);

    }
}
