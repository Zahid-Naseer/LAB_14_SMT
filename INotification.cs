namespace LAB_14_SMT
{
    // Common interface: every notification must have a Send method.
    internal interface INotification
    {
        void Send(string message);
    }
}
