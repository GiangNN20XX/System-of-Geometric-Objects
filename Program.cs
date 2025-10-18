namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Test Shape ===");
            Shape shape1 = new Shape();
            Console.WriteLine(shape1);
            Shape shape2 = new Shape("red", false);
            Console.WriteLine(shape2);

            Console.WriteLine("\n=== Test Circle ===");
            Circle circle1 = new Circle();
            Console.WriteLine(circle1);
            Circle circle2 = new Circle(3.5);
            Console.WriteLine(circle2);
            Console.WriteLine($"Area: {circle2.GetArea():F2}, Perimeter: {circle2.GetPerimeter():F2}");
            Circle circle3 = new Circle(3.5, "indigo", false);
            Console.WriteLine(circle3);

            Console.WriteLine("\n=== Test Rectangle ===");
            Rectangle rect1 = new Rectangle();
            Console.WriteLine(rect1);
            Rectangle rect2 = new Rectangle(2.3, 5.8);
            Console.WriteLine(rect2);
            Console.WriteLine($"Area: {rect2.GetArea():F2}, Perimeter: {rect2.GetPerimeter():F2}");
            Rectangle rect3 = new Rectangle(2.5, 3.8, "orange", true);
            Console.WriteLine(rect3);

            Console.WriteLine("\n=== Test Square ===");
            Square square1 = new Square();
            Console.WriteLine(square1);
            Square square2 = new Square(2.3);
            Console.WriteLine(square2);
            Console.WriteLine($"Area: {square2.GetArea():F2}, Perimeter: {square2.GetPerimeter():F2}");
            Square square3 = new Square(5.8, "yellow", true);
            Console.WriteLine(square3);
        }
    }
}
