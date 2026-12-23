using LAB_14_SMT;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Factory Design Pattern");

        // Main asks the factory; it does not use 'new' itself.
        INotification email = NotificationFactory.CreateNotification("Email");
        email.Send("Your order #501 has been placed.");

        INotification sms = NotificationFactory.CreateNotification("SMS");
        sms.Send("Your order #501 has been placed.");
    }
}
