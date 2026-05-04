namespace Advanced_Billing_System_Assessment_using_EFCore
{
    public class Tenat
    {
        public int Id
        {
            get;
            set;
        }
        public string Name
        {
            get;
            set;
        }
        public decimal Price
        {
            get;
            set;
        }
    }
    public class subscription
    {
        public int Id
        {
            get;
            set;
        }
        public int TenatId
        {
            get;
            set;
        }
        public Tenat Tenat
        {
            get;
            set;
        }
        public int PlanId
        {
            get;
            set;
        }
        public DateTime StartDate
        {
            get;
            set;
        }
        public List<Invoice> Invoices
        {
            get;
            set;
        }
    }
    public class Invoice
    {
        public int Id
        {
            get;
            set;
        }
        public int subscriptionId
        {
            get;
            set;
        }
        public int Amount
        {
            get;
            set;
        }
        public int DiscountApply
        {
            get;
            set;    
        }
        public int DateTime
        {
            get;
            set;
        }
    }
    internal class Program
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}