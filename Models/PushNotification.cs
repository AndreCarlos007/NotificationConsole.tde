using System;
using TDEFactorySolid.Interfaces;

namespace TDEFactorySolid.Models
{
    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[PUSH] Notificação enviada: {message}");
        }
    }
}
