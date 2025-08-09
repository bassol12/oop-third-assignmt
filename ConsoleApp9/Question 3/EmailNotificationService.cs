using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.Question_3
{
    public class EmailNotificationService : INotificationService
    {
          public void SendNotification(string recipient, string message)
          {
              Console.WriteLine($"Sending Email to {recipient}: {message}");
          }
        
    }

    
}
