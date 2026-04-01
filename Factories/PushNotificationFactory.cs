using TDEFactorySolid.Interfaces;
using TDEFactorySolid.Models;

namespace TDEFactorySolid.Factories
{
    public class PushNotificationFactory : NotificationFactory
    {
        public override INotification CreateNotification()
        {
            return new PushNotification();
        }
    }
}
