using System;

namespace LSPISP
{
    public class Order
    {
        private readonly ILogger _logger;
        private readonly INotifier _notifier;
        private readonly IPaymentMethod _paymentMethod;

        public Order(ILogger logger, INotifier notifier, IPaymentMethod paymentMethod)
        {
            _logger = logger;
            _notifier = notifier;
            _paymentMethod = paymentMethod;
        }

        public void ProcessOrder(decimal amount)
        {
            _paymentMethod.Pay(amount);
            _logger.Log($"Order processed for amount: {amount}");
            _notifier.Notify("Order has been processed.");
        }
    }
}