using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyraPrinciper
{
    public abstract class PaymentMethod// Abstrakt klass – kan inte skapas direkt
    {

        public string OwnerName { get; set; }

        // Abstrakt metod – tvingar barnklasser att implementera Pay
        public abstract void Pay(decimal amount);
    }

    public class CreditCardPayment : PaymentMethod
    {
        public string CardNumber { get; set; }

        public override void Pay(decimal amount)
        {
            Console.WriteLine($"Betalar {amount} kr med kreditkort ({CardNumber}) för {OwnerName}.");
        }
    }

    public class PaypalPayment : PaymentMethod
    {
        public string Email { get; set; }

        public override void Pay(decimal amount)
        {
            Console.WriteLine($"Betalar {amount} kr via PayPal-konto {Email} för {OwnerName}.");
        }



        public static class AbstractionExample
        {


            public static void Run()
            {
                Console.WriteLine();
                Console.WriteLine("Abstraktion");

                // Vi kan inte skriva: new PaymentMethod();  (abstrakt)
                PaymentMethod card = new CreditCardPayment
                {
                    OwnerName = "Mikael",
                    CardNumber = "1234-5678-0000"
                };

                PaymentMethod paypal = new PaypalPayment
                {
                    OwnerName = "Georgia",
                    Email = "georgia@example.com"
                };

                card.Pay(199.50m);
                paypal.Pay(99.00m);
            }
        }
    }
}

    

