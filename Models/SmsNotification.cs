using System;
using TDEFactorySolid.Interfaces;

namespace TDEFactorySolid.Models
{
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[SMS] Notificação enviada: {message}");
        }
    }
}
