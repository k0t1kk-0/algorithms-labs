using System;
using System.Text;

class Node
{
    public int Value;
    public Node? Left;
    public Node? Right;
    public Node(int value) { Value = value; }
}

class Program
{
    static int compareCount = 0;

    static Node Insert(Node? node, int key)
    {
        if (node == null)
            return new Node(key);
        if (key < node.Value)
            node.Left = Insert(node.Left, key);
        else if (key > node.Value)
            node.Right = Insert(node.Right, key);
        return node;
    }

    static bool Search(Node? node, int key)
    {
        if (node == null)
            return false;
        compareCount++;
        int cmp = key.CompareTo(node.Value);
        if (cmp == 0) return true;
        return cmp < 0 ? Search(node.Left, key) : Search(node.Right, key);
    }

    static void Inorder(Node? node)
    {
        if (node == null) return;
        Inorder(node.Left);
        Console.Write(node.Value + " ");
        Inorder(node.Right);
    }

    static int Count(Node? n) => n == null ? 0 : 1 + Count(n.Left) + Count(n.Right);
    static int Height(Node? n) => n == null ? 0 : 1 + Math.Max(Height(n.Left), Height(n.Right));

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Node? root = null;
        int[] values = { 42, 18, 65, 9, 27, 55, 90, 33 };
        foreach (var v in values)
            root = Insert(root, v);

        Console.WriteLine($"Вузлів: {Count(root)}");
        Console.Write("Симетричний обхід: ");
        Inorder(root);
        Console.WriteLine();

        compareCount = 0;
        bool r55 = Search(root, 55);
        Console.WriteLine($"search(55): {r55}, порівнянь: {compareCount}");
        compareCount = 0;
        bool r30 = Search(root, 30);
        Console.WriteLine($"search(30): {r30}, порівнянь: {compareCount}");

        Console.WriteLine($"Глибина: {Height(root)}");
        root = Insert(root, 27);
        Console.WriteLine($"Вузлів після повторної вставки 27: {Count(root)}");
    }
}
