using System;

class Program
{
    static void Main(string[] args)
    {
        string dataFile = "devices.csv";

        if (args.Length > 0)
        {
            dataFile = args[0];
        }
        else
        {
            Console.Write($"Введите имя файла (по умолчанию {dataFile}): ");
            var input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
                dataFile = input;
        }

        var manager = new DeviceManager(dataFile);

        Console.WriteLine("Добро пожаловать! Введите 'help' для списка команд.");

        while (true)
        {
            Console.Write("> ");
            var command = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(command))
                continue;

            manager.ProcessCommand(command);
        }
    }
}