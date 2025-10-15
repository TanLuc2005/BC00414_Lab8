using System;

namespace LSPISP
{
    public class EmailNotifier : INotifier
    {
        public void Notify(string message)
        {
            Console.WriteLine($"Email notification sent: {message}");
        }
    }
}