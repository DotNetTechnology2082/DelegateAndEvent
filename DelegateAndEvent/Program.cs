using System;

// Delegate
public delegate void ResultNotification(bool isPassed);

// Publisher Class
class ResultPublisher
{
    public event ResultNotification ResultPublished;

    public void EvaluateResult(int marks)
    {
        Console.WriteLine("\nResult Published");

        bool isPassed = marks >= 40;

        if (ResultPublished != null)
        {
            ResultPublished(isPassed);
        }
    }
}

// Subscriber Class
class ResultHandler
{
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
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        ResultPublisher publisher = new ResultPublisher();
        ResultHandler handler = new ResultHandler();

        // Subscribe event
        publisher.ResultPublished += handler.ShowResult;

        // Evaluate and trigger event
        publisher.EvaluateResult(marks);

        Console.ReadKey();
    }
}