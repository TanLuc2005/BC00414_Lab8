using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    internal class FileLogger : INotifier
    {
        public void Log(string message)
        {
            // Log to a file (simulated here with a console message)
            Console.WriteLine($"File Log: {message}");
        }

        public void Notify(string message)
        {
            Log(message);
        }
    }
}
