using System;

namespace AIReviewDemo.Services
{
    public class PaymentService
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine("Processing payment...");

            if (amount > 0)
            {
                Console.WriteLine("Payment accepted");
            }
        }

        public void Refund(decimal amount)
        {
            Console.WriteLine("Refund processed: " + amount);
        }
    }
}