// Лабораторна робота №16, завдання 5: перегін «Бібліотека — Вокзал» = 10 хв
// Котяш Андрій Вікторович, група ІПЗ-3/1
// Потрібен .NET 6 або новіший (використовується PriorityQueue<TElement, TPriority>).

using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    const int INFINITY = int.MaxValue;

    // ─── АЛГОРИТМ ДЕЙКСТРИ ───────────────────────────────────────────
    static (Dictionary<string, int> dist, Dictionary<string, string> prev, int taken, int processed)
        Dijkstra(Dictionary<string, List<(string, int)>> graph, string start)
    {
        var dist = new Dictionary<string, int>();      // найкраща відома відстань
        var prev = new Dictionary<string, string>();   // звідки прийшли
        var done = new HashSet<string>();              // вершини з остаточною відстанню
        int taken = 0;                                 // скільки записів вийнято з черги
        int processed = 0;                             // скільки вершин оброблено

        foreach (var v in graph.Keys)
            dist[v] = INFINITY;
        dist[start] = 0;
        var queue = new PriorityQueue<string, int>();
        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            queue.TryDequeue(out string v, out int d);
            taken = taken + 1;

            // TODO 1: пропустити застарілий запис; інакше позначити v остаточною
            if (done.Contains(v))
                continue;
            done.Add(v);

            processed = processed + 1;
            foreach (var (nb, w) in graph[v])
            {
                int candidate = dist[v] + w;

                // TODO 2: покращення відстані до сусіда
                if (candidate < dist[nb])
                {
                    dist[nb] = candidate;
                    prev[nb] = v;
                    queue.Enqueue(nb, candidate);
                }
            }
        }
        return (dist, prev, taken, processed);
    }

    // TODO 3: маршрут від start до target за словником prev;
    //         порожній список, якщо маршруту немає
    static List<string> BuildRoute(Dictionary<string, string> prev, string start, string target)
    {
        var route = new List<string>();
        if (target != start && !prev.ContainsKey(target))
            return route;                       // маршруту немає (наприклад, «Хутір»)

        string cur = target;
        route.Add(cur);
        while (cur != start)
        {
            cur = prev[cur];                    // крок назад до попередньої вершини
            route.Add(cur);
        }
        route.Reverse();                        // від кінця до початку -> від початку до кінця
        return route;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // ─── ГОТОВО: модель графа (вага ребра — хвилини в дорозі) ───
        var graph = new Dictionary<string, List<(string, int)>>();

        graph["Склад"]      = new List<(string, int)> { ("Школа", 7), ("Ринок", 2), ("Лікарня", 12) };
        graph["Школа"]      = new List<(string, int)> { ("Склад", 7), ("Ринок", 3), ("Бібліотека", 4) };
        graph["Ринок"]      = new List<(string, int)> { ("Склад", 2), ("Школа", 3), ("Лікарня", 9) };
        graph["Лікарня"]    = new List<(string, int)> { ("Склад", 12), ("Ринок", 9), ("Вокзал", 6), ("Парк", 5) };
        graph["Бібліотека"] = new List<(string, int)> { ("Школа", 4), ("Вокзал", 10) };
        graph["Вокзал"]     = new List<(string, int)> { ("Бібліотека", 10), ("Лікарня", 6), ("Парк", 3) };
        graph["Парк"]       = new List<(string, int)> { ("Вокзал", 3), ("Лікарня", 5) };
        graph["Хутір"]      = new List<(string, int)>();

        // ─── ГОТОВО: запуск і виведення ───
        var (dist, prev, taken, processed) = Dijkstra(graph, "Склад");
        Console.WriteLine($"Вийнято з черги: {taken}; оброблено вершин: {processed}");
        foreach (var target in new[] { "Парк", "Лікарня", "Хутір" })
        {
            var route = BuildRoute(prev, "Склад", target);
            if (route.Count == 0)
                Console.WriteLine($"{target}: маршруту немає");
            else
                Console.WriteLine($"{target}: {string.Join(" → ", route)} ({dist[target]} хв)");
        }
    }
}
