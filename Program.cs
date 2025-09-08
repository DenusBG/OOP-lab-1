using System;

class Program
{
    static void Main(string[] args)
    {
        Figure myFigure = new Figure(25.5);

        Console.WriteLine("Створено об'єкт Figure.");
        Console.WriteLine($"Площа фігури: {myFigure.Area}");
        Console.WriteLine("Результат методу GetFigure(): " + myFigure.GetFigure());

        // Коментар для пояснення:
        // Виводимо інформацію про площу фігури через властивість та метод
    }
}
