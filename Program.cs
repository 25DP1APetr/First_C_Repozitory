class Program
{
    static void Main()
    {
        Box box1 = new Box(8.0);
        Console.WriteLine($"Tilpums: {box1.Volume()}");
        Console.WriteLine($"Virsmas laukums: {box1.Area()}\n");
    
        Box box2 = new Box(box1);
        Console.WriteLine($"Tilpums: {box2.Volume()}");
        Console.WriteLine($"Virsmas laukums: {box2.Area()}\n");

        Box bigBox = new Box(2, 3, 4);
        bigBox = bigBox.BiggerBox();
        Console.WriteLine($"Tilpums: {bigBox.Volume()}");
        Console.WriteLine($"Virsmas laukums: {bigBox.Area()}\n");

        Box smallBox = new Box(2, 3, 4);
        smallBox = smallBox.SmallerBox();
        Console.WriteLine($"Tilpums: {smallBox.Volume()}");
        Console.WriteLine($"Virsmas laukums: {smallBox.Area()}\n");

        Console.WriteLine(smallBox.Nests(bigBox));
        Console.WriteLine(bigBox.Nests(smallBox));

        Box box3 = new Box(-5.0);
        Console.WriteLine($"Tilpums: {box3.Volume()}");
        Console.WriteLine($"Virsmas laukums: {box3.Area()}\n");

    }
}
class Box
{    
    private double width;
    private double height;
    private double length;

    public double Width
    {
        get
        {
            return width;
        }
        set
        {
            if(value > 0)
            {
                width = value;
            }
            else
            {
                throw new ArgumentException("Nēgativs skaitlis");
            }
        }
    }
    public double Height
    {
        get
        {
            return height;
        }
        set
        {
            if(value > 0)
            {
                height = value;
            }
            else
            {
                throw new ArgumentException("Nēgativs skaitlis");
            }
        }
    }
    public double Length
    {
        get
        {
            return length;
        }
        set
        {
            if(value > 0)
            {
                length = value;
            }
            else
            {
                throw new ArgumentException("Nēgativs skaitlis");
            }
        }
    }

    public Box(double width, double height, double lenght)
    {
        Width = width;
        Height = height;
        Length = lenght;
    }
    public Box(double side)
    {
        Width = side;
        Height = side;
        Length = side;
    }
    public double Volume()
    {
        return Width * Height * Length;
    }
    public double Area()
    {
        return 2 * (FaceArea() + TopArea() + SideArea());
    }
    private double FaceArea()
    {
        return Width * Height;
    }
    private double TopArea()
    {
        return Height * Length;
    }
    private double SideArea()
    {
        return Length * Width;
    }
    public Box(Box oldBox)
    {
        Width = oldBox.Width;
        Height = oldBox.Height;
        Length = oldBox.Length;
    }
    public Box BiggerBox()
    {
        return new Box(Width * 1.25, Height * 1.25, Length * 1.25);
    }
    public Box SmallerBox()
    {
        return new Box(Width - Width * 0.25, Height - Height * 0.25, Length - Length * 0.25);
    }
    public bool Nests(Box outsideBox)
    {
        return Width <= outsideBox.Width && Height <= outsideBox.Height && Length <= outsideBox.Length;
    }
}