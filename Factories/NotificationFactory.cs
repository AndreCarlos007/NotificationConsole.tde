using TDEFactorySolid.Interfaces;

namespace TDEFactorySolid.Factories
{
    public abstract class NotificationFactory
    {
        public abstract INotification CreateNotification();

        public void Notify(string message)
        {
            INotification notification = CreateNotification();
            notification.Send(message);
        }
    }
}
