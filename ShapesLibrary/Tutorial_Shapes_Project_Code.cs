
namespace Tut2_s29914
{
    // Create a Sphere with radius 5
    // IShape sphere = new Sphere(5);
    // Console.WriteLine("Sphere:");
    // Console.WriteLine($"Area: {sphere.CalculateArea():F3}");
    // Console.WriteLine($"Volume: {sphere.CalculateVolume():F3}");
    // Console.WriteLine();

    // // Create a Cylinder with radius 3 and height 7
    // IShape cylinder = new Cylinder(3, 7);
    // Console.WriteLine("Cylinder:");
    // Console.WriteLine($"Area: {cylinder.CalculateArea():F3}");
    // Console.WriteLine($"Volume: {cylinder.CalculateVolume():F3}");
    // Console.WriteLine();

    // // Create a Rectangle with length 4 and width 8
    // IShape rectangle = new Rectangle(4, 8);
    // Console.WriteLine("Rectangle:");
    // Console.WriteLine($"Area: {rectangle.CalculateArea():F3}");
    // Console.WriteLine($"Volume: {rectangle.CalculateVolume():F3}");
    // Console.WriteLine();

    // // Create a Cube with side 4
    // IShape cube = new Cube(4);
    // Console.WriteLine("Cube:");
    // Console.WriteLine($"Area: {cube.CalculateArea():F3}");
    // Console.WriteLine($"Volume: {cube.CalculateVolume():F3}");
    // Console.WriteLine();
    
    public interface IShape
    {
        double CalculateArea();
        double CalculateVolume();
    }

    public class Cube : IShape
    {
        private readonly double side;

        public Cube(double side)
        {
            this.side = side;
        }

        public double CalculateArea()
        {
            return 6 * Math.Pow(side, 2);
        }

        public double CalculateVolume()
        {
            return Math.Pow(side, 3);
        }
    }

    public class Rectangle : IShape
    {
        private readonly double length;
        private readonly double width;

        public Rectangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }

        public double CalculateArea()
        {
            return length * width;
        }

        public double CalculateVolume()
        {
         
            return 0;
        }
    }

    public class Cylinder : IShape
    {
        private readonly double radius;
        private readonly double height;

        public Cylinder(double radius, double height)
        {
            this.radius = radius;
            this.height = height;
        }

        public double CalculateArea()
        {
            return 2 * Math.PI * radius * (radius + height);
        }

        public double CalculateVolume()
        {
            return Math.PI * Math.Pow(radius, 2) * height;
        }
    }

    public class Sphere : IShape
    {
        private readonly double radius;

        public Sphere(double radius)
        {
            this.radius = radius;
        }

        public double CalculateArea()
        {
            return 4 * Math.PI * Math.Pow(radius, 2);
        }

        public double CalculateVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        }
    }
}
