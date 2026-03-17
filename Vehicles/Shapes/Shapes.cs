using System;

namespace Shapes
{

    public abstract class Shape3D
    {
        // This property can hold a Circle, Rectangle, or Triangle!
        public Shape BaseShape { get; set; }

        // Constructor to set the 2D base
        protected Shape3D(Shape baseShape)
        {
            BaseShape = baseShape;
        }

        // The 3D specific contract
        public abstract double CalculateVolume();
    }

    // 1. Cylinder: Base (Circle) * Height
    public class Cylinder : Shape3D
    {
        public double Height { get; set; }
        public Cylinder(Circle baseShape, double height) : base(baseShape)
        {
            Height = height;
        }

        public override double CalculateVolume()
        {
            return BaseShape.CalculateArea() * Height;
        }
    }

    // 2. Cone: (Base (Circle) * Height) / 3
    public class Cone : Shape3D
    {
        public double Height { get; set; }
        public Cone(Circle baseShape, double height) : base(baseShape)
        {
            Height = height;
        }

        public override double CalculateVolume()
        {
            return (BaseShape.CalculateArea() * Height) / 3;
        }
    }

    // 3. Sphere: (4/3) * PI * r^3
    public class Sphere : Shape3D
    {
        public Sphere(Circle baseShape) : base(baseShape) { }

        public override double CalculateVolume()
        {
            // We cast BaseShape to Circle to access the Radius property specifically
            Circle circle = (Circle)BaseShape;
            return (4.0 / 3.0) * Math.PI * Math.Pow(circle.Radius, 3);
        }
    }

    // 4. Pyramid: (BaseArea * Height) / 3
    public class Pyramid : Shape3D
    {
        public double Height { get; set; }
        public Pyramid(Shape baseShape, double height) : base(baseShape)
        {
            Height = height;
        }

        public override double CalculateVolume()
        {
            return (BaseShape.CalculateArea() * Height) / 3;
        }
    }

    // 5. Prism: BaseArea * Height
    public class Prism : Shape3D
    {
        public double Height { get; set; }
        public Prism(Shape baseShape, double height) : base(baseShape)
        {
            Height = height;
        }

        public override double CalculateVolume()
        {
            return BaseShape.CalculateArea() * Height;
        }
    }



    public abstract class Shape
    {
        public abstract double CalculateArea();
    }

    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        // Method Overriding with Pi research applied!
        public override double CalculateArea()
        {
            // Formula: π * r^2
            return Math.PI * (Radius * Radius);
        }
    }

    public class Rectangle : Shape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        // Method Overriding for Rectangle
        public override double CalculateArea()
        {
            // Formula: Length * Width
            return Length * Width;
        }
    }

    public class Triangle : Shape
    {
        public double BaseLength { get; set; }
        public double Height { get; set; }

        public Triangle(double baseLength, double height)
        {
            BaseLength = baseLength;
            Height = height;
        }

        // Method Overriding for Triangle
        public override double CalculateArea()
        {
            // Formula: (Base * Height) / 2
            return (BaseLength * Height) / 2;
        }
    }
}