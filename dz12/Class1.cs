using System;

class Building
{
    private static int lastNumber = 0;

    private int number;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    public Building()
    {
        lastNumber++;
        number = lastNumber;
    }

    public int Number
    {
        get { return number; }
    }

    public double Height
    {
        get { return height; }
        set
        {
            if (value > 0)
                height = value;
        }
    }

    public int Floors
    {
        get { return floors; }
        set
        {
            if (value > 0)
                floors = value;
        }
    }

    public int Apartments
    {
        get { return apartments; }
        set
        {
            if (value > 0)
                apartments = value;
        }
    }

    public int Entrances
    {
        get { return entrances; }
        set
        {
            if (value > 0)
                entrances = value;
        }
    }

    public double CalculateFloorHeight()
    {
        return floors == 0 ? 0 : height / floors;
    }

    public double CalculateApartmentsPerEntrance()
    {
        return entrances == 0 ? 0 : (double)apartments / entrances;
    }

    public double CalculateApartmentsPerFloor()
    {
        return floors == 0 ? 0 : (double)apartments / floors;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Номер здания: " + Number);
        Console.WriteLine("Высота: " + Height + " м");
        Console.WriteLine("Количество этажей: " + Floors);
        Console.WriteLine("Количество квартир: " + Apartments);
        Console.WriteLine("Количество подъездов: " + Entrances);
        Console.WriteLine("Высота одного этажа: " +
                          CalculateFloorHeight() + " м");
        Console.WriteLine("Квартир в одном подъезде: " +
                          CalculateApartmentsPerEntrance());
        Console.WriteLine("Квартир на одном этаже: " +
                          CalculateApartmentsPerFloor());
    }
}

class Program
{
    static void Main()
    {
        Building building = new Building();

        // Задаём значения через свойства
        building.Height = 30;
        building.Floors = 10;
        building.Apartments = 100;
        building.Entrances = 4;

        building.PrintInfo();
    }
}