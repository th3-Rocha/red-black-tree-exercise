using red_black_tree_exercise.Enums;

namespace red_black_tree_exercise.Entities;

public class Node
{
    public NodeColor Color { get; set; } = NodeColor.Red;
    public Node? Parent { get; set; } = null;
    public Node? Left { get; set; } = null;
    public Node? Right { get; set; } = null;
    public int? Value { get; set; } = null;
    private Node() { }

    public Node(NodeColor color, Node? parent, Node? left, Node? right, int? value)
    {
        Color = color;
        Parent = parent;
        Left = left;
        Right = right;
        Value = value;
    }
}
