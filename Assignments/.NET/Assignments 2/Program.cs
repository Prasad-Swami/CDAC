namespace Assignment2._3
{
    public abstract class Shape
    {
        protected string Name { get; set; }
        public abstract double calculateArea();

    }

    public class Regtangle: Shape
    {
        private double l;
        private double w;
        public Regtangle(double l, double w)
        {
            this.l = l;
            this.w = w;
            Name = "Regtangle";
        }
        public override double calculateArea()
        {
            return l * w;
        }
    }

    public class Circle : Shape 
    {
        private double radii;
        public Circle(double r)
        {
            this.radii = r;
        }
        public sealed override double calculateArea()
        {
            return 3.14 * radii * radii;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Regtangle r = new Regtangle(12.5, 13.2);
            Console.WriteLine($"Regtangle Area: {r.calculateArea()}");
            Circle c = new Circle(12.5);
            Console.WriteLine($"Circle Area: {c.calculateArea()}");
        }
    }
}
