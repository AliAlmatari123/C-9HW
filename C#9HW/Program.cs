using C9HW;
using System.Runtime.CompilerServices;
Payment[] payments = new Payment[]
{
    new CreditCard(),
    new Cash(),
    new MobileWallet(),
    new Cash(),
};
payments.Sort();
foreach(Payment p in payments)
{
    Console.WriteLine($"Payment method: {p.GetType().Name}, Amount: {p.Amount}");
}
Console.WriteLine($"Total amount paid: {Payment.TotalAmount}");


namespace C9HW
{
    public interface IPayable
    {
        public decimal Amount { get; }
        public void Pay();
    }
    public abstract class Payment : IPayable, IComparable<Payment>
    {
        public static decimal TotalAmount;
        public decimal Amount { get; }
        public abstract void Pay();
        public Payment()
        {
            Amount = 20;
            TotalAmount += Amount;
        }
        public int CompareTo(Payment other)
        {
            Amount.CompareTo(other.Amount);
            return 0;
        }
    }
    public class CreditCard : Payment, IPayable
    {

        public CreditCard() : base()
        {
            
        }
        public override void Pay()
        { 
            Console.WriteLine($"Paid {Amount} in cresit card.");
        }
    }
    public class Cash : Payment, IPayable
    {
        public Cash() : base()
        {

        }
        public override void Pay()
        {
            Console.WriteLine($"Paid {Amount} in cash.");
        }
    }
    public class MobileWallet : Payment, IPayable
    {
        public MobileWallet() : base()
        {

        }
        public override void Pay()
        {
            Console.WriteLine($"Paid {Amount} in mobile wallet.");
        }

    }
}
    

    
     
    
   

    
