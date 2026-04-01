using TDEFactorySolid.Interfaces;
using TDEFactorySolid.Models;

namespace TDEFactorySolid.Factories
{
    public class EmailNotificationFactory : NotificationFactory
    {
        public override INotification CreateNotification()
        {
            return new EmailNotification();
        }
    }
}
