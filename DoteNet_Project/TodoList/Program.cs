using System;
using System.Collections.Generic;

namespace TodoList
{
    class Program
    {
        static List<string> tasks = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("To-Do List App");
            Console.WriteLine("----------------");

            while (true)
            {
                Console.WriteLine("Choice List !");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. View tasks");
                Console.WriteLine("3. Edit task");
                Console.WriteLine("4. Delete task");
                Console.WriteLine("5. Exit");

                Console.Write("Choose an option: ");
                string? input = Console.ReadLine();
            
                if (int.TryParse(input, out int option))
                {
                    switch (option)
                    {
                        case 1:
                            AddTask();
                            break;
                        case 2:
                            ViewTasks();
                            break;
                        case 3:
                            EditTask();
                            break;
                        case 4:
                            DeleteTask();
                            break;
                        case 5:
                            Environment.Exit(0);
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please choose again.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
        }

        static void AddTask()
        {
            Console.Write("Enter task: ");
            string? task = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(task))
            {
                tasks.Add(task);
                Console.WriteLine("Task added successfully!");
            }
            else
            {
                Console.WriteLine("Task cannot be empty.");
            }
        }

        static void ViewTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
            }
            else
            {
                Console.WriteLine("Tasks:");
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {tasks[i]}");
                }
            }
        }
        static void EditTask()
        {
            ViewTasks();
            Console.Write("Enter task number to edit: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int taskNumber))
            {
                taskNumber -= 1;
                if (taskNumber >= 0 && taskNumber < tasks.Count)
                {
                    Console.Write("Enter new task: ");
                    string? newTask = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(newTask))
                    {
                        tasks[taskNumber] = newTask;
                        Console.WriteLine("Task edited successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Task cannot be empty.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid task number.");
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid number.");
            }
        }
        static void DeleteTask()
        {
            ViewTasks();
            Console.Write("Enter task number to delete: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int taskNumber))
            {
                taskNumber -= 1;
                if (taskNumber >= 0 && taskNumber < tasks.Count)
                {
                    tasks.RemoveAt(taskNumber);
                    Console.WriteLine("Task deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Invalid task number.");
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid number.");
            }
        }
    }
}
