class Program
{
    static void Main()
    {
        List<TaskItem> tasks = new List<TaskItem>();
        int currentId = 1;
        bool cycle = true;
        while (cycle)
        {
            Console.WriteLine("Выберите действие: ");
            Console.WriteLine("1 -> добавить задачу");
            Console.WriteLine("2 -> удалить задачу по ID");
            Console.WriteLine("3 -> проверить статус задачи по ID");
            Console.WriteLine("4 -> вывести список всех задач");
            Console.WriteLine("5 -> установить статус \"Выполнено\" для задачи");
            Console.WriteLine("0 -> выход");

            int op = -1;
            if (!int.TryParse(Console.ReadLine(), out op))
            {
                Console.WriteLine("Вы ввели не число!\n");
                continue;
            }

            switch (op)
            {
                case 1:
                    {
                        Console.WriteLine("Введите название задачи: ");
                        string taskName = Console.ReadLine();
                        Console.WriteLine("Добавить описание для задачи? [y/n]");
                        string yorn = Console.ReadLine();


                        string? description = null;

                        if (yorn == "y")
                        {
                            Console.WriteLine("Введите описание задачи: ");
                            description = Console.ReadLine();                        
                        }

                        TaskItem task = new TaskItem(currentId, taskName, description);
                        currentId++;
                        tasks.Add(task);
                        Console.WriteLine($"Задача \"{taskName}\" успешно добавлена!\n");
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Введите ID задачи: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            TaskItem toDeleteTask = tasks.Find(x => x.Id == id);

                            if (toDeleteTask != null)
                            {
                                tasks.Remove(toDeleteTask);
                                Console.WriteLine("Задача удалена из списка");
                            }
                            else Console.WriteLine("Задачи с указанным ID не существует!\n");
                        }
                        else Console.WriteLine("Вы ввели не число!");

                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("Введите ID задачи: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            TaskItem task = tasks.Find(x => x.Id == id);

                            if (task != null)
                            {
                                if (task.IsCompleted) Console.WriteLine("Статус задачи: выполнена");
                                else Console.WriteLine("Статус задачи: не выполнена");
                            }
                            else Console.WriteLine("Задачи с указанным ID не существует!");
                        }
                        else Console.WriteLine("Вы ввели не число!");
                        Console.WriteLine();
                        break;
                    }
                case 4:
                    {
                        Console.WriteLine("Список текущих задач:");
                        foreach (var task in tasks)
                        {
                            Console.WriteLine($"Задача №{task.Id}: \"{task.Name}\"");
                            if (task.IsCompleted) Console.WriteLine($"Статус: выполнена");
                            else Console.WriteLine("Статус: не выполнена");

                            if (task.Description != null) Console.WriteLine("Описание: " + task.Description);                            
                            Console.WriteLine();
                        }
                        break;
                    }
                case 5:
                    {

                        Console.WriteLine("Введите ID задачи: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            bool found = false;

                            foreach (var task in tasks)
                            {
                                if (task.Id == id)
                                {
                                    task.IsCompleted = true;
                                    found = true;
                                    break;
                                }
                            }
                            if (found) Console.WriteLine("Задача отмечена как выполненная");
                            else Console.WriteLine("Задачи с указанным ID не существует!");
                        }
                        else Console.WriteLine("Вы ввели не число!");                   
                        break;
                    }
                case 0:
                    {
                        cycle = false;
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Неизвестная команда\n");
                        break;
                    }
            }
            
        }
    }
}