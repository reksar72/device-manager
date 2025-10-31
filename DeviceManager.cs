using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ComponentModel.DataAnnotations;

class DeviceManager
{
    private SortedSet<Device> devices;
    private DateTime initDate;
    private string dataFile;

    public DeviceManager(string fileName)
    {
        devices = new SortedSet<Device>();
        initDate = DateTime.Now;
        dataFile = fileName;
        LoadFromCsv();
    }

    private void LoadFromCsv()
    {
        if (!File.Exists(dataFile)) return;

        try
        {
            var lines = File.ReadAllLines(dataFile);
            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');
                if (parts.Length >= 8)
                {
                    var device = new Device
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Type = (DeviceType)Enum.Parse(typeof(DeviceType), parts[2]),
                        Status = (DeviceStatus)Enum.Parse(typeof(DeviceStatus), parts[3]),
                        Price = decimal.Parse(parts[4]),
                        Rating = double.Parse(parts[5]),
                        UsageCount = int.Parse(parts[6]),
                        CreatedDate = DateTime.Parse(parts[7]),
                        Specs = new Specifications(parts[8], parts[9], int.Parse(parts[10]))
                    };
                    devices.Add(device);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки: {ex.Message}");
        }
    }

    public void SaveToCsv()
    {
        try
        {
            var lines = new List<string>
            {
                "Id,Name,Type,Status,Price,Rating,UsageCount,CreatedDate,CPU,GPU,RAM"
            };

            foreach (var device in devices)
            {
                var line = $"{device.Id},{device.Name},{device.Type},{device.Status},{device.Price},{device.Rating},{device.UsageCount},{device.CreatedDate},{device.Specs.CPU},{device.Specs.GPU},{device.Specs.RAM}";
                lines.Add(line);
            }

            File.WriteAllLines(dataFile, lines);
            Console.WriteLine("Данные сохранены");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения: {ex.Message}");
        }
    }

    private Device CreateDeviceFromInput()
    {
        var device = new Device();

        Console.Write("ID: ");
        device.Id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        device.Name = Console.ReadLine();

        Console.Write("Type (Computer/GamingConsole/VRHeadset): ");
        device.Type = (DeviceType)Enum.Parse(typeof(DeviceType), Console.ReadLine());

        Console.Write("Status (Free/Busy/Maintenance): ");
        device.Status = (DeviceStatus)Enum.Parse(typeof(DeviceStatus), Console.ReadLine());

        Console.Write("Price: ");
        device.Price = decimal.Parse(Console.ReadLine());

        Console.Write("Rating: ");
        device.Rating = double.Parse(Console.ReadLine());

        Console.Write("UsageCount: ");
        device.UsageCount = int.Parse(Console.ReadLine());

        Console.Write("CPU: ");
        var cpu = Console.ReadLine();

        Console.Write("GPU: ");
        var gpu = Console.ReadLine();

        Console.Write("RAM: ");
        var ram = int.Parse(Console.ReadLine());

        device.Specs = new Specifications(cpu, gpu, ram);

        return device;
    }

    public void Help()
    {
        Console.WriteLine("help - справка по командам");
        Console.WriteLine("info - информация о коллекции");
        Console.WriteLine("show - показать все элементы");
        Console.WriteLine("insert - добавить новый элемент");
        Console.WriteLine("update id - обновить элемент по id");
        Console.WriteLine("remove_key id - удалить элемент по id");
        Console.WriteLine("clear - очистить коллекцию");
        Console.WriteLine("save - сохранить коллекцию в файл");
        Console.WriteLine("execute_script file_name - выполнить скрипт");
        Console.WriteLine("exit - завершить программу");
        Console.WriteLine("print_ascending - вывести в порядке возрастания");
        Console.WriteLine("print_descending - вывести в порядке убывания");
        Console.WriteLine("max_price - максимальная цена");
        Console.WriteLine("min_price - минимальная цена");
        Console.WriteLine("max_rating - максимальный рейтинг");
        Console.WriteLine("min_rating - минимальный рейтинг");
    }

    public void Info()
    {
        Console.WriteLine($"Тип коллекции: SortedSet<Device>");
        Console.WriteLine($"Дата инициализации: {initDate}");
        Console.WriteLine($"Количество элементов: {devices.Count}");
    }

    public void Show()
    {
        if (devices.Count == 0)
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        foreach (var device in devices)
        {
            Console.WriteLine(device);
        }
    }

    public void Insert()
    {
        try
        {
            var device = CreateDeviceFromInput();

            var results = new List<ValidationResult>();
            var context = new ValidationContext(device);
            if (!Validator.TryValidateObject(device, context, results, true))
            {
                Console.WriteLine("Ошибки валидации:");
                foreach (var error in results)
                    Console.WriteLine($"- {error.ErrorMessage}");
                return;
            }

            if (devices.Contains(device))
            {
                Console.WriteLine("Устройство с таким ID уже существует");
                return;
            }

            devices.Add(device);
            Console.WriteLine("Устройство добавлено");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void Update(int id)
    {
        var device = devices.FirstOrDefault(d => d.Id == id);
        if (device == null)
        {
            Console.WriteLine("Устройство не найдено");
            return;
        }

        var oldId = device.Id;
        var oldDate = device.CreatedDate;

        devices.Remove(device);

        try
        {
            var newDevice = CreateDeviceFromInput();

            newDevice.Id = oldId;
            newDevice.CreatedDate = oldDate;

            var results = new List<ValidationResult>();
            var context = new ValidationContext(newDevice);
            if (!Validator.TryValidateObject(newDevice, context, results, true))
            {
                Console.WriteLine("Ошибки валидации:");
                foreach (var error in results)
                    Console.WriteLine($"- {error.ErrorMessage}");
                devices.Add(device);
                return;
            }

            devices.Add(newDevice);
            Console.WriteLine("Устройство обновлено");
        }
        catch (Exception ex)
        {
            devices.Add(device);
            Console.WriteLine($"Ошибка обновления: {ex.Message}");
        }
    }

    public void RemoveKey(int id)
    {
        var device = devices.FirstOrDefault(d => d.Id == id);
        if (device == null)
        {
            Console.WriteLine("Устройство не найдено");
            return;
        }

        devices.Remove(device);
        Console.WriteLine("Устройство удалено");
    }

    public void Clear()
    {
        devices.Clear();
        Console.WriteLine("Коллекция очищена");
    }

    public void ExecuteScript(string fileName)
    {
        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл не найден");
            return;
        }

        var lines = File.ReadAllLines(fileName);
        foreach (var line in lines)
        {
            Console.WriteLine($">>> {line}");
            ProcessCommand(line);
        }
    }

    public void PrintAscending()
    {
        foreach (var device in devices)
        {
            Console.WriteLine(device);
        }
    }

    public void PrintDescending()
    {
        foreach (var device in devices.Reverse())
        {
            Console.WriteLine(device);
        }
    }

    public void MaxPrice()
    {
        if (devices.Count == 0)
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        var maxDevice = devices.OrderByDescending(d => d.Price).First();
        Console.WriteLine($"Максимальная цена: {maxDevice.Price} - {maxDevice.Name}");
    }

    public void MinPrice()
    {
        if (devices.Count == 0)
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        var minDevice = devices.OrderBy(d => d.Price).First();
        Console.WriteLine($"Минимальная цена: {minDevice.Price} - {minDevice.Name}");
    }

    public void MaxRating()
    {
        if (devices.Count == 0)
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        var maxDevice = devices.OrderByDescending(d => d.Rating).First();
        Console.WriteLine($"Максимальный рейтинг: {maxDevice.Rating} - {maxDevice.Name}");
    }

    public void MinRating()
    {
        if (devices.Count == 0)
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        var minDevice = devices.OrderBy(d => d.Rating).First();
        Console.WriteLine($"Минимальный рейтинг: {minDevice.Rating} - {minDevice.Name}");
    }

    public void ProcessCommand(string command)
    {
        var parts = command.Split(' ');
        var cmd = parts[0].ToLower();

        try
        {
            switch (cmd)
            {
                case "help":
                    Help();
                    break;
                case "info":
                    Info();
                    break;
                case "show":
                    Show();
                    break;
                case "insert":
                    Insert();
                    break;
                case "update":
                    if (parts.Length > 1) Update(int.Parse(parts[1]));
                    else Console.WriteLine("Укажите ID");
                    break;
                case "remove_key":
                    if (parts.Length > 1) RemoveKey(int.Parse(parts[1]));
                    else Console.WriteLine("Укажите ID");
                    break;
                case "clear":
                    Clear();
                    break;
                case "save":
                    SaveToCsv();
                    break;
                case "execute_script":
                    if (parts.Length > 1) ExecuteScript(parts[1]);
                    else Console.WriteLine("Укажите имя файла");
                    break;
                case "exit":
                    SaveToCsv();
                    Environment.Exit(0);
                    break;
                case "print_ascending":
                    PrintAscending();
                    break;
                case "print_descending":
                    PrintDescending();
                    break;
                case "max_price":
                    MaxPrice();
                    break;
                case "min_price":
                    MinPrice();
                    break;
                case "max_rating":
                    MaxRating();
                    break;
                case "min_rating":
                    MinRating();
                    break;
                default:
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка выполнения команды: {ex.Message}");
        }
    }
}