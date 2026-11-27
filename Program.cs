using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Dictionary<string, List<string>> beforeA = new()
{
    ["Вступ"] = [],
    ["Математика"] = [],
    ["ООП"] = ["Вступ"],
    ["Бази даних"] = ["Вступ"],
    ["Алгоритми"] = ["Вступ", "Математика"],
    ["Вебтехнології"] = ["ООП", "Бази даних"],
    ["Курсовий"] = ["Алгоритми", "Вебтехнології"]
};

Dictionary<string, List<string>> afterA = new()
{
    ["Вступ"] = ["ООП", "Бази даних", "Алгоритми"],
    ["Математика"] = ["Алгоритми"],
    ["ООП"] = ["Вебтехнології"],
    ["Бази даних"] = ["Вебтехнології"],
    ["Алгоритми"] = ["Курсовий"],
    ["Вебтехнології"] = ["Курсовий"],
    ["Курсовий"] = []
};

Dictionary<string, List<string>> beforeB = CloneGraph(beforeA);
beforeB["Бази даних"] = ["Вступ", "Вебтехнології"];

Dictionary<string, List<string>> afterB = CloneGraph(afterA);
afterB["Вебтехнології"] = ["Курсовий", "Бази даних"];

List<string> orderA = TopoSort(beforeA, afterA);
bool cycleA = HasCycle(beforeA, afterA);
Console.WriteLine($"Набір А ({orderA.Count} предметів): {string.Join(" -> ", orderA)}");
Console.WriteLine($"hasCycle(A) = {cycleA}");

List<string> orderB = TopoSort(beforeB, afterB);
bool cycleB = HasCycle(beforeB, afterB);
Console.WriteLine($"Набір Б ({orderB.Count} предметів): {string.Join(" -> ", orderB)}");
Console.WriteLine($"hasCycle(Б) = {cycleB}");

List<string> missingB = beforeB.Keys.Where(k => !orderB.Contains(k)).ToList();
Console.WriteLine($"Не потрапили в Б: {string.Join(", ", missingB)}");

List<string> TopoSort(Dictionary<string, List<string>> before, Dictionary<string, List<string>> after)
{
    Dictionary<string, int> incoming = [];
    foreach (var pair in before)
        incoming[pair.Key] = pair.Value.Count;

    Queue<string> queue = new();
    foreach (var pair in incoming)
    {
        if (pair.Value == 0)
            queue.Enqueue(pair.Key);
    }

    List<string> order = [];
    while (queue.Count > 0)
    {
        string v = queue.Dequeue();
        order.Add(v);

        if (!after.TryGetValue(v, out var dependents))
            continue;

        foreach (string next in dependents)
        {
            incoming[next]--;
            if (incoming[next] == 0)
                queue.Enqueue(next);
        }
    }

    return order;
}

bool HasCycle(Dictionary<string, List<string>> before, Dictionary<string, List<string>> after)
{
    List<string> order = TopoSort(before, after);
    return order.Count < before.Count;
}

Dictionary<string, List<string>> CloneGraph(Dictionary<string, List<string>> source)
{
    Dictionary<string, List<string>> copy = [];
    foreach (var pair in source)
        copy[pair.Key] = [.. pair.Value];
    return copy;
}
