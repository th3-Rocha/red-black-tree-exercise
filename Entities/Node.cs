using red_black_tree_exercise.Enums;

namespace red_black_tree_exercise.Entities;

public class Node
{
    public NodeColor Color { get; set; } = NodeColor.Red;
    public Node? Parent { get; set; } = null;
    public Node?[] Childrens { get; set; } = new Node[2];
    public int Value { get; set; } = 0;
    private Node() { }




}
