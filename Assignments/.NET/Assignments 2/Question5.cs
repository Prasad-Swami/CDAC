namespace Assignment2._5
{
    public interface IPrintable
    {
        void Print();
    }

    public interface IScannable : IPrintable
    {
        void Scan();
        void Preview()
        {
            Console.WriteLine("Default Preview");
        }
    }

    public class OfficePrinter : IScannable
    {
        void IPrintable.Print() //explicit implemention
        {
            Console.WriteLine("Printing..");
        }

        public void Scan()
        {
            Console.WriteLine("Scanning...");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            OfficePrinter ofp = new OfficePrinter();
            IPrintable p = ofp;
            IScannable s = ofp;

            p.Print();
            s.Scan();
            s.Preview();
        }
    }
}
