
using System;

// Abstract Base Class
abstract class Notification
{
    protected string message;

    // Constructor
    public Notification(string message)
    {
        this.message = message;
    }

    // Abstract Method
    public abstract void Send();

    // Regular Method
    public void Preview()
    {
        Console.WriteLine("Message: " + message);
    }
}

// Email Notification
class EmailNotification : Notification
{
    private string emailAddress;

    public EmailNotification(string message, string emailAddress)
        : base(message)
    {
        this.emailAddress = emailAddress;
    }

    public override void Send()
    {
        Console.WriteLine("Sending Email to: " + emailAddress);
        Console.WriteLine("Email sent successfully!");
    }
}

// SMS Notification
class SMSNotification : Notification
{
    private string phoneNumber;

    public SMSNotification(string message, string phoneNumber)
        : base(message)
    {
        this.phoneNumber = phoneNumber;
    }

    public override void Send()
    {
        Console.WriteLine("Sending SMS to: " + phoneNumber);
        Console.WriteLine("SMS sent successfully!");
    }
}

// Push Notification
class PushNotification : Notification
{
    private string deviceID;

    public PushNotification(string message, string deviceID)
        : base(message)
    {
        this.deviceID = deviceID;
    }

    public override void Send()
    {
        Console.WriteLine("Sending Push Notification to: " + deviceID);
        Console.WriteLine("Push Notification sent successfully!");
    }
}

// Main Program
class Program
{
    static void Main()
    {
        Notification n1 = new EmailNotification(
            "Welcome to our system!", "user@gmail.com");

        Notification n2 = new SMSNotification(
            "Your verification code is 1234", "0791234567");

        Notification n3 = new PushNotification(
            "You have a new message!", "Device101");

        n1.Preview();
        n1.Send();

        Console.WriteLine();

        n2.Preview();
        n2.Send();

        Console.WriteLine();

        n3.Preview();
        n3.Send();
    }
}

