namespace LAB_14_SMT
{
    internal class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }
}
