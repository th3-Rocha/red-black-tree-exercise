using System;
using red_black_tree_exercise;

Console.ForegroundColor = ConsoleColor.Cyan;
Console.ResetColor();


Console.Write("Enter Root Value: ");
string rootValue = Console.ReadLine();
var tree = new RedBlackTree(int.Parse(rootValue));
tree.Print();


while (true)
{
    Console.Write("Enter Node Value: ");
    string input = Console.ReadLine();

    tree.NewNode(int.Parse(input));
    tree.Print();

}
