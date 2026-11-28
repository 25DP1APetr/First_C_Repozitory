class Program
{
    static void Main()
    {
        Box box1 = new Box(5.0);
        Console.WriteLine($"Tilpums: {box1.Volume()}");
        Console.WriteLine($"Virsmas laukums: {box1.Area()}\n");
    
        Box box2 = new Box(2.0, 3.0, 5.0);
        Console.WriteLine($"Tilpums: {box2.Volume()}");
        Console.WriteLine($"Virsmas laukums: {box2.Area()}\n");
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
                Console.WriteLine("Platums nēgativs!!!!");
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
                Console.WriteLine("Augstums nēgativs!!!!");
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
                Console.WriteLine("Garums nēgativs!!!!");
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
}