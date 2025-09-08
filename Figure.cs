using System;

public class Figure
{
    private double _area;

    public double Area
    {
        get { return _area; }
        set { _area = value; }
    }

    public Figure(double area)
    {
        _area = area;
        Console.WriteLine("Конструктор Figure викликаний.");
    }

    ~Figure()
    {
        Console.WriteLine("Деструктор Figure викликаний.");
    }

    public string GetFigure()
    {
        return $"Фігура з площею {_area}";
    }
}
