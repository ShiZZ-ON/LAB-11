Console.Write("Введите название учебника: ");
string title = Console.ReadLine()!;
Console.Write("Введите количество страниц: ");
int str = int.Parse(Console.ReadLine()!);
Console.Write("Введите цену учебника: ");
double price = double.Parse(Console.ReadLine()!);

Book textbook = new Book(title, str, price);
Console.WriteLine(textbook);

Console.WriteLine();



Console.Write("Введите название учебника: ");
title = Console.ReadLine()!;
Console.Write("Введите количество страниц: ");
str = int.Parse(Console.ReadLine()!);
Console.Write("Введите цену учебника: ");
price = double.Parse(Console.ReadLine()!);
Console.Write("Введите год издания (P): ");
int year = int.Parse(Console.ReadLine()!);

booklow publishedTextbook = new booklow(title, str, price, year);
Console.WriteLine(publishedTextbook);


class Book
{
    public string? Title { get; set; }

    private int str;
    public int Str
    {
        get { return str; }
        set
        {
            if (value > 0) str = value;
        }
    }

    private double price;
    public double Price
    {
        get { return price; }
        set
        {
            if (value >= 0) price = value;
        }
    }

    public Book(string title, int str, double price)
    {
        Title = title;
        Str = str;
        Price = price;
    }

    protected virtual double Effect()
    {
        return Price / Str;
    }

    public override string? ToString()
    {
        return $"название: {Title}, страниц: {Str}, цена: {Price:F2}, Q = {Effect():F4}";
    }
}

class booklow : Book
{
    private int realizeYear;
    public int RealizeYear
    {
        get { return realizeYear; }
        set
        {
            if (value > 0) realizeYear = value;
        }
    }

    public booklow(string title, int str, double price, int realizeYear)
        : base(title, str, price)
    {
        RealizeYear = realizeYear;
    }

  
    protected override double Effect()
    {
        int Year = DateTime.Now.Year;
        return base.Effect() - 0.2 * (Year - RealizeYear);
    }

    public override string? ToString()
    {
        return $"Название: {Title}, страниц: {Str}, цена: {Price:F2}, год издания: {RealizeYear}, Qp = {Effect():F4}";
    }
}
