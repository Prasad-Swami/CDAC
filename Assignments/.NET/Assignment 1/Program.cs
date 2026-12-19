namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //q1 - implicit convt
            int a = 10;
            long b = a;
            Console.WriteLine($"This is Implicit Conv. int{a} and Long{b}");

            //q2 - explicit convt
            double d = 123.12;
            int c = (int)d;
            Console.WriteLine($"Double: {d} and int {c}");

            //q3 - widening coversion
            byte e = 10;
            int f = (int)e;
            long g = (long)f;
            double h = (double)g;
            Console.WriteLine($"byte: {e}, int: {f}, long: {g}, double: {h}");

            //q4 - Narrowing conversion
            double i = 156.12;
            int j = (int)i;
            short k = (short)j;
            Console.WriteLine($"Double: {i}, int: {j}, short: {k}");

            //q5 - Decimal to Integer
            double l = 526.87;
            int m = (int)l;
            Console.WriteLine($"Double: {l}, int: {m}, loss is 0.87");

            //q6 - char to int
            char n = 'a';
            int o = (int)n;
            Console.WriteLine($"char is {n}, and after converting to int: {o} gives the Ascii value");

            //q7 - int to char
            int p = 98;
            char q = (char)p;
            Console.WriteLine($"The Int value is {p} and char value is {q} give letter 'b'");

            //q8 - string to value
            string str = "123";
            int strNum = int.Parse(str);
            Console.WriteLine($"string is {str} and converted to num is {strNum}");

            //q9 - string to double
            string str_d = "131.67";
            if(double.TryParse(str_d, out double strNum_d))
            {
                Console.WriteLine(strNum_d);
            }
            else
            {
                Console.WriteLine("Invalid Number");
            }

            //q10 Boolean Conversion
            string str1 = "true";
            string str2 = "false";

            if(bool.TryParse(str1, out bool str1_b))
            {
                Console.WriteLine(str1_b);
            }
            else
            {
                Console.WriteLine("Invalid Bool");
            }

            if(bool.TryParse(str2, out bool str2_b))
            {
                Console.WriteLine(str2_b);
            }
            else
            {
                Console.WriteLine("Invalid Bool");
            }
        }
    }
}
