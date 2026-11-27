using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static List<string> TopoSort(Dictionary<string, List<string>> before,
                                 Dictionary<string, List<string>> after)
    {
        var incoming = new Dictionary<string, int>();
        // TODO 1: скільки предметів треба скласти перед кожним
        foreach (var kv in before)
            incoming[kv.Key] = kv.Value.Count;

        var queue = new Queue<string>();
        // TODO 2: у чергу — усі предмети з лічильником 0
        foreach (var kv in incoming)
            if (kv.Value == 0)
                queue.Enqueue(kv.Key);

        var order = new List<string>();
        while (queue.Count > 0)
        {
            string v = queue.Dequeue();
            order.Add(v);
            foreach (var next in after[v])
            {
                // TODO 3: одну передумову next виконано
                incoming[next]--;
                if (incoming[next] == 0)
                    queue.Enqueue(next);
            }
        }
        return order;
    }

    // TODO 4: цикл є, якщо в результат потрапили не всі предмети
    static bool HasCycle(Dictionary<string, List<string>> before,
                         Dictionary<string, List<string>> after)
    {
        return TopoSort(before, after).Count < before.Count;
    }

    static Dictionary<string, List<string>> Copy(Dictionary<string, List<string>> d)
    {
        var c = new Dictionary<string, List<string>>();
        foreach (var kv in d) c[kv.Key] = new List<string>(kv.Value);
        return c;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var beforeA = new Dictionary<string, List<string>>
        {
            ["Вступ"] = new List<string>(),
            ["Математика"] = new List<string>(),
            ["ООП"] = new List<string> { "Вступ" },
            ["Бази даних"] = new List<string> { "Вступ" },
            ["Алгоритми"] = new List<string> { "Вступ", "Математика" },
            ["Вебтехнології"] = new List<string> { "ООП", "Бази даних" },
            ["Курсовий"] = new List<string> { "Алгоритми", "Вебтехнології" }
        };
        var afterA = new Dictionary<string, List<string>>
        {
            ["Вступ"] = new List<string> { "ООП", "Бази даних", "Алгоритми" },
            ["Математика"] = new List<string> { "Алгоритми" },
            ["ООП"] = new List<string> { "Вебтехнології" },
            ["Бази даних"] = new List<string> { "Вебтехнології" },
            ["Алгоритми"] = new List<string> { "Курсовий" },
            ["Вебтехнології"] = new List<string> { "Курсовий" },
            ["Курсовий"] = new List<string>()
        };

        var beforeB = Copy(beforeA);
        beforeB["Бази даних"] = new List<string> { "Вступ", "Вебтехнології" };
        var afterB = Copy(afterA);
        afterB["Вебтехнології"] = new List<string> { "Курсовий", "Бази даних" };

        var orderA = TopoSort(beforeA, afterA);
        Console.WriteLine($"Набір А: {orderA.Count} предметів: {string.Join(", ", orderA)}");
        Console.WriteLine($"hasCycle(А) = {HasCycle(beforeA, afterA)}");

        var orderB = TopoSort(beforeB, afterB);
        Console.WriteLine($"Набір Б: {orderB.Count} предметів: {string.Join(", ", orderB)}");
        Console.WriteLine($"hasCycle(Б) = {HasCycle(beforeB, afterB)}");
        var missing = new List<string>();
        foreach (var k in beforeB.Keys)
            if (!orderB.Contains(k)) missing.Add(k);
        Console.WriteLine($"Не потрапили в результат Б: {string.Join(", ", missing)}");
    }
}
