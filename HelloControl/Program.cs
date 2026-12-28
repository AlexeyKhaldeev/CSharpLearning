using System;

class HelloControl
{
    public static void Main()
    {
       string _status = "Online";
       string _name;
    
    
        Console.WriteLine("Введите ваше имя: ");
        _name = Console.ReadLine();
        Console.WriteLine($"Текущий статус {_name}: {_status}");
    }
    
}