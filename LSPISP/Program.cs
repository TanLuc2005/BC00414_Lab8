using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LSPISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new ConsoleLogger();
            INotifier notifier = new EmailNotifier();
            IPaymentMethod paymentMethod = new CreditCardPayment();
            Order order = new Order(logger, notifier, paymentMethod);
            order.ProcessOrder(100.00m);
        }
    }
}
