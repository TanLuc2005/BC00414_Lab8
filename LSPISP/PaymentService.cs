using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class PaymentService
    {
        private readonly IPaymentMethod paymentMethod;
        private readonly ILogger logger;
        private readonly INotifier notifier;

        public PaymentService(IPaymentMethod paymentMethod, ILogger logger, INotifier notifier)
        {
            this.paymentMethod = paymentMethod;
            this.logger = logger;
            this.notifier = notifier;
        }
        public void ProcessPayment(decimal amount)
        {
            paymentMethod.Pay(amount);
            logger.Log($"Processed payment of {amount}");
            notifier.Notify($"Payment of {amount} has been processed.");
        }
    }
}
