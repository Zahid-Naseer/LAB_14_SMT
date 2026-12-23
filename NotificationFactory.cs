namespace LAB_14_SMT
{
    // The factory hides object creation from the main program.
    internal class NotificationFactory
    {
        public static INotification CreateNotification(string type)
        {
            if (type == "Email")
            {
                return new EmailNotification();
            }
            else if (type == "SMS")
            {
                return new SmsNotification();
            }
            else
            {
                throw new ArgumentException("Unknown notification type: " + type);
            }
        }
    }
}
