class Program
{
    static void Main()
    {
        Box box = null;
        while (true)
        {
            Console.WriteLine("1 : Izveidot kaste");
            Console.WriteLine("2 : Apskatīt dati");
            Console.WriteLine("3 : Rediģēt izmērus");
            Console.WriteLine("4 : Aprēķināt laukums");
            Console.WriteLine("5 : Aprēķināt tilpums");
            Console.WriteLine("6 : Izveidot lielāku vai mazāku kasti");
            Console.WriteLine("7 : Parbaudē, vai viena kaste ietilpst otrā?");
            Console.WriteLine("8 : Iziet");

            Console.WriteLine("Ievadiet savu vaicājumu:");
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            if (choice == 1)
            {
                Console.WriteLine("Platums: ");
                double w = Convert.ToDouble(Console.ReadLine());
                
                Console.WriteLine("Augstums: ");
                double h = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Garums: ");
                double l = Convert.ToDouble(Console.ReadLine());


                box = new Box(w, h, l);
            } else if ( choice == 2)
            {
                if(box != null)
                {
                    Console.WriteLine($"Platums : {box.Width}\nAugstams : {box.Height}\nGarums : {box.Length}\n");
                }
                else
                {
                    Console.WriteLine("Vispirms izveido kaste!\n");
                }
            } else if ( choice == 3)
            {
                if(box != null)
                {
                    Console.WriteLine("Platums: ");
                    box.Width = Convert.ToDouble(Console.ReadLine());
                    
                    Console.WriteLine("Augstums: ");
                    box.Height = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Garums: ");
                    box.Length = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Vispirms izveido kaste!\n");
                }
            }else if ( choice == 4)
            {
                if(box != null)
                {
                    Console.WriteLine($"Tilpums ir {box.Volume()}\n");
                }else
                {
                    Console.WriteLine("Vispirms izveido kaste!\n");
                }
            }else if ( choice == 5)
            {
                if(box != null)
                {
                    Console.WriteLine($"Laukums ir {box.Area()}\n");
                }else
                {
                    Console.WriteLine("Vispirms izveido kaste!\n");
                }
            }else if ( choice == 6)
            {
                Console.WriteLine("Tu gribi samazīnat vai palielināt kaste? Uzraksti (maz/liel)");
                Console.Write("Es gribu "); string choiceBox = Console.ReadLine();
                Console.WriteLine();
                if(box != null)
                {
                    if ( choiceBox.ToLower() == "maz")
                    {
                        box = box.SmallerBox(); 
                        Console.WriteLine("Kaste samazināta.\n");
                    } else if ( choiceBox.ToLower() == "liel" )
                    {
                        box = box.BiggerBox(); 
                        Console.WriteLine("Kaste palielināta.\n");                    
                    }
                }else
                {
                    Console.WriteLine("Vispirms izveido kaste!\n");
                }
            }else if ( choice == 7)
            {
                Console.WriteLine("Tev ir kaste 10 uz 10 uz 10");
                Box otherBox = new Box(10, 10, 10);
                if(box != null)
                {
                    if (otherBox.Nests(box))
                    {
                        Console.WriteLine("Tava kaste der");
                    }
                    else
                    {
                        Console.WriteLine("Tava kaste neder");
                    }
                }
                else
                {
                    Console.WriteLine("Vispirms izveido kaste!\n");
                }
            }else if ( choice == 8)
            {
                break;
            }
        }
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