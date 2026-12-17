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
        number = ++lastNumber;
    }

    public int Number
    {
        get { return number; }
    }

    public double Height
    {
        get { return height; }
        set { if (value > 0) height = value; }
    }

    public int Floors
    {
        get { return floors; }
        set { if (value > 0) floors = value; }
    }

    public int Apartments
    {
        get { return apartments; }
        set { if (value > 0) apartments = value; }
    }

    public int Entrances
    {
        get { return entrances; }
        set { if (value > 0) entrances = value; }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Здание №{Number}: {Height} м, этажей: {Floors}, " +
                          $"квартир: {Apartments}, подъездов: {Entrances}");
    }
}

class Buildings
{
    private Building[] buildings = new Building[10];
    private int count = 0;

    // Получить здание по позиции в массиве: buildings[0], buildings[1] и т.д.
    public Building this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Здания с таким индексом нет.");

            return buildings[index];
        }
    }

    public void Add(Building building)
    {
        if (count >= buildings.Length)
            throw new InvalidOperationException("Нельзя добавить больше 10 зданий.");

        buildings[count] = building;
        count++;
    }

    public int Count
    {
        get { return count; }
    }
}

class Program
{
    static void Main()
    {
        Buildings buildings = new Buildings();

        Building first = new Building
        {
            Height = 30,
            Floors = 10,
            Apartments = 100,
            Entrances = 4
        };

        Building second = new Building
        {
            Height = 45,
            Floors = 15,
            Apartments = 180,
            Entrances = 6
        };

        buildings.Add(first);
        buildings.Add(second);

        // Проверяем индексатор
        buildings[0].PrintInfo();
        buildings[1].PrintInfo();
    }
}