namespace Assignment2._6
{
    public enum Operation{
        Add = 1,
        Subtract,
        Multiply
    }

    public struct Vector2D
    {
        public int X { get; set; }
        public int Y { get; set; }

        public static Vector2D operator+(Vector2D a, Vector2D b)
        {
            return new Vector2D
            {
                X = a.X + b.X,
                Y = a.Y + b.Y
            };
        }
    }

    internal class Program
    {
        //ref int -- method receives -- existing int can modify og
        static void TryCalculate(int a, int b, ref int callCount, out int? result)
        {
            callCount++;
            if(b == 0)
            {
                result = null;
            }
            else
            {
                result = a / b;
            }
        }
        static void Main(string[] args)
        {
            Operation op = Operation.Add; //enum
            Console.WriteLine($"Operation: {op}");

            //object initializer
            Vector2D v1 = new Vector2D { X = 10, Y = 20 };
            Vector2D v2 = new Vector2D { X = 5, Y = 10 };

            Vector2D v3 = v1 + v2;
            Console.WriteLine($"Vector X = {v3.X} and Y = {v3.Y}");

            //ref 
            int callCount = 0;

            //out
            int? result;

            TryCalculate(10, 0, ref callCount, out result);

            int finalResult = result ?? 0; //?? --> if null then 0
            result ??= 0;

            Console.WriteLine($"Final Result: {finalResult}");
            Console.WriteLine($"Result after ??=: {result}");
            Console.WriteLine($"Method Calls: {callCount}");
        }
    }
}
