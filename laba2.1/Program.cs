using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Програма з ArrayList");
        Console.WriteLine("=================================");

        int N = 5;

        ArrayList peopleArrayList = new ArrayList();
        for (int i = 1; i <= N; i++)
        {
            peopleArrayList.Add(i);
        }

        Console.WriteLine($"Початковий список людей: {string.Join(" ", peopleArrayList.ToArray())}");

        int index = 0;
        int step = 1;

        while (peopleArrayList.Count > 1)
        {
            index = (index + 1) % peopleArrayList.Count;
            int removed = (int)peopleArrayList[index];
            Console.WriteLine($"Крок {step}: Видаляємо людину {removed}");
            peopleArrayList.RemoveAt(index);
            Console.WriteLine($"Залишились: {string.Join(" ", peopleArrayList.ToArray())}");
            step++;
        }

        Console.WriteLine($"Остання людина: {peopleArrayList[0]}");

        //другий варіант завдання
        Console.WriteLine("Програма з LinkedList");
        Console.WriteLine("=================================");

        LinkedList<int> peopleLinkedList = new LinkedList<int>();
        for (int i = 1; i <= N; i++)
        {
            peopleLinkedList.AddLast(i);
        }

        Console.WriteLine($"Початковий список людей: {string.Join(" ", peopleLinkedList)}");

        LinkedListNode<int> current = peopleLinkedList.First;
        step = 1;

        while (peopleLinkedList.Count > 1)
        {
            current = current.Next ?? peopleLinkedList.First;
            LinkedListNode<int> next = current.Next ?? peopleLinkedList.First;
            int removed = current.Value;
            Console.WriteLine($"Крок {step}: Видаляємо людину {removed}");
            peopleLinkedList.Remove(current);
            Console.WriteLine($"Залишились: {string.Join(" ", peopleLinkedList)}");
            current = next;
            step++;
        }

        Console.WriteLine($"Остання людина: {peopleLinkedList.First.Value}");
    }
}

