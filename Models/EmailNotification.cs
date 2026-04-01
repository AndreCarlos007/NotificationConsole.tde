using System;
using TDEFactorySolid.Interfaces;

namespace TDEFactorySolid.Models
{
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[E-MAIL] Notificação enviada: {message}");
        }
    }
}
