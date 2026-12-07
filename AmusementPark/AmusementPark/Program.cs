using System;
using System.Collections.Generic;
using AmusementPark;

class Program
{
    static Queue<Visitor> visitors = new Queue<Visitor>();

    static Stack<string> tasks = new Stack<string>();
    static Dictionary<string, int> attractions = new Dictionary<string, int>();

    static void Main(string[] args)
    {
        int choice = 1;

        while (choice != 0)
        {
            Console.WriteLine("AMUSEMENT PARK");
            Console.WriteLine("1 Add visitor to queue");
            Console.WriteLine("2 Let next visitor in");
            Console.WriteLine("3 Show waiting visitors");

            Console.WriteLine("4 Add technical task");
            Console.WriteLine("5 Execute technical task");
            Console.WriteLine("6 Show technical tasks");

            Console.WriteLine("7 Add attraction");
            Console.WriteLine("8 Change waiting time");
            Console.WriteLine("9 Remove attraction");
            Console.WriteLine("10 Show attractions and waiting times");

            Console.WriteLine("0 Exit");

            Console.Write("Choose an option: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddVisitor();
                    break;

                case 2:
                    LetVisitorIn();
                    break;

                case 3:
                    ShowVisitors();
                    break;

                case 4:
                    AddTask();
                    break;

                case 5:
                    ExecuteTask();
                    break;

                case 6:
                    ShowTasks();
                    break;

                case 7:
                    AddAttraction();
                    break;

                case 8:
                    ChangeWaitingTime();
                    break;

                case 9:
                    RemoveAttraction();
                    break;

                case 10:
                    ShowAttractions();
                    break;

                case 0:
                    Console.WriteLine("Goodbye");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    static void AddVisitor()
    {
        Console.Write("Enter visitor name: ");
        string name = Console.ReadLine();

        Console.Write("Enter visitor age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Visitor visitor = new Visitor(name, age);

        visitors.Enqueue(visitor);

        Console.WriteLine("Visitor added successfully");
    }

    static void LetVisitorIn()
    {
        if (visitors.Count > 0)
        {
            Visitor visitor = visitors.Dequeue();

            Console.WriteLine(visitor.Name + " can enter the attraction");
        }
        else
        {
            Console.WriteLine("The queue is empty");
        }
    }

    static void ShowVisitors()
    {
        Console.WriteLine("Waiting visitors:");

        Console.WriteLine("Number of visitors: " + visitors.Count);

        foreach (Visitor visitor in visitors)
        {
            Console.WriteLine(visitor.Name + " Age: " + visitor.Age);
        }
    }
    static void AddTask()
    {
        Console.Write("Enter technical task: ");
        string task = Console.ReadLine();

        tasks.Push(task);

        Console.WriteLine("Task added successfully");
    }

    static void ExecuteTask()
    {
        if (tasks.Count > 0)
        {
            string task = tasks.Pop();

            Console.WriteLine("Executing task: " + task);
        }
        else
        {
            Console.WriteLine("There are no tasks");
        }
    }

    static void ShowTasks()
    {
        Console.WriteLine("Open technical tasks: ");

        if (tasks.Count > 0)
        {
            foreach (string task in tasks)
            {
                Console.WriteLine(task);
            }
        }
        else
        {
            Console.WriteLine("There are no open tasks");
        }
    }
    static void AddAttraction()
    {
        Console.Write("Enter attraction name: ");
        string name = Console.ReadLine();

        if (attractions.ContainsKey(name))
        {
            Console.WriteLine("This attraction already exists");
        }
        else
        {
            Console.Write("Enter waiting time in minutes: ");
            int waitingTime = Convert.ToInt32(Console.ReadLine());

            attractions.Add(name, waitingTime);

            Console.WriteLine("Attraction added successfully");
        }
    }

    static void ChangeWaitingTime()
    {
        Console.Write("Enter attraction name: ");
        string name = Console.ReadLine();

        if (attractions.ContainsKey(name))
        {
            Console.Write("Enter new waiting time: ");
            int waitingTime = Convert.ToInt32(Console.ReadLine());

            attractions[name] = waitingTime;

            Console.WriteLine("Waiting time updated");
        }
        else
        {
            Console.WriteLine("Attraction not found");
        }
    }

    static void RemoveAttraction()
    {
        Console.Write("Enter attraction name: ");
        string name = Console.ReadLine();

        if (attractions.ContainsKey(name))
        {
            attractions.Remove(name);

            Console.WriteLine("Attraction removed");
        }
        else
        {
            Console.WriteLine("Attraction not found");
        }
    }

    static void ShowAttractions()
    {
        Console.WriteLine("Attractions and waiting times:");

        if (attractions.Count > 0)
        {
            foreach (KeyValuePair<string, int> attraction in attractions)
            {
                Console.WriteLine(attraction.Key + " - " + attraction.Value + " minutes");
            }
        }
    }
}