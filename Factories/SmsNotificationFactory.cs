using TDEFactorySolid.Interfaces;
using TDEFactorySolid.Models;

namespace TDEFactorySolid.Factories
{
    public class SmsNotificationFactory : NotificationFactory
    {
        public override INotification CreateNotification()
        {
            return new SmsNotification();
        }
    }
}
