using Variant2;
class Program
{
    public static void Main()
    {

        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;

        p2.X = 3;
        p2.Y = 4;
        
        p1.Print();
        p2.Print();

        Console.WriteLine();

        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;

        r2.X = 5;
        r2.Y = 6;

        r1.Print();
        r2.Print();

        Console.WriteLine();

        BoxingTester.Test();

        // Point робить окремий об'єкт, PointRef копіює посилання, тому що клас зберігається в купі, а структура в стеку
    }
    
}