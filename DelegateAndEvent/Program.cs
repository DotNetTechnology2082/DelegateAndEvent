using System;

// Delegate Declaration
public delegate void ResultNotificationHandler(bool isPassed);

// Publisher Class
class ResultPublisher
{
    // Event Declaration
    public event ResultNotificationHandler ResultPublished;

    public void EvaluateResult(int marks)
    {
        bool isPassed = marks >= 40;

        Console.WriteLine("\nResult Published");

        // Trigger Event
        if (ResultPublished != null)
        {
            ResultPublished(isPassed);
        }
    }
}

// Subscriber Class
class ResultSubscriber
{
    // Event Handler Method
    public void ShowResult(bool isPassed)
    {
        if (isPassed)
        {
            Console.WriteLine("Congratulations! You have passed the examination.");
        }
        else
        {
            Console.WriteLine("Sorry! You have failed the examination.");
        }
    }
}

// Main Class
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter Student ID: ");
        int studentId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Student Name: ");
        string studentName = Console.ReadLine();

        Console.Write("Enter Marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        // Create Objects
        ResultPublisher publisher = new ResultPublisher();
        ResultSubscriber subscriber = new ResultSubscriber();

        // Subscribe Event
        publisher.ResultPublished += subscriber.ShowResult;

        // Evaluate Result and Raise Event
        publisher.EvaluateResult(marks);

        Console.ReadKey();
    }
}
