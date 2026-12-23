namespace Assignment2._4
{
    public class BaseNotifier
    {
        //private string Message { get; set; }
        public string send(string message)
        {
            return message;
        }
        public virtual string sendAlert(string message)
        {
            return message;
        }
    }

    public class SmsNotifier : BaseNotifier
    {
        //private string Message{ get; set; }
        //private string PhoneNo { get; set; }

        public new string send(string message) //with the new hides the parent method
        {
            return message;
        }

        public override string sendAlert(string message) //override the parents methods
        {
            return message;
        }

        public string send(string message, string phoneNo) //overload parents method
        {
            return $"{message} send to {phoneNo}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BaseNotifier bn = new SmsNotifier();
            SmsNotifier sn = new SmsNotifier();

            Console.WriteLine(bn.send("from bn send"));
            Console.WriteLine(sn.send("from sn send"));
            Console.WriteLine(bn.sendAlert("from bn sendAL"));
            Console.WriteLine(sn.sendAlert("from sn sendAL"));
            Console.WriteLine(sn.send("from sn send","98920777917"));
            
        }
    }
}
