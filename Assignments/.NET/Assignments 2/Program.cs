namespace Assignment2._2
{
    public class BankAccount {
        static int totalAccount;
        public static string BankName { get; private set; }
        static BankAccount()
        {
            BankName = "American Express";
            Console.WriteLine($"Bank: {BankName}");
        }

        public BankAccount()
        {
            totalAccount++;
            Console.WriteLine($"Total Accounts: {totalAccount}");
        }

        public static void showBankSummary()
        {
            Console.WriteLine($"Name of Bank: {BankName} and total accounts present is {totalAccount}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount user1 = new BankAccount();
            BankAccount user2 = new BankAccount();
            BankAccount user3 = new BankAccount();

            BankAccount.showBankSummary();

            static double calculateSimpleIntrest(double principal, double rate, int years)
            {
                double si = (principal * rate * years) / 100;
                Console.WriteLine($"Simple Intrest: {si}");
                return si;
            }
            double principal = 10890.56;
            double rate = 8.7;
            int years = 5;

            calculateSimpleIntrest(principal, rate, years);
        }
    }
}
