using Shapes; // This tells Program.cs where to find your Circle, Rectangle, and Triangle

// Instantiate the list with your new objects
List<Shape> shapes = new List<Shape>
{
    new Circle(5),
    new Rectangle(2, 5),
    new Triangle(3, 7)
};

// Loop through the list and call the overridden methods
foreach (Shape shape in shapes)
{
    Console.WriteLine(shape.GetType().Name + " area = " + shape.CalculateArea());
}