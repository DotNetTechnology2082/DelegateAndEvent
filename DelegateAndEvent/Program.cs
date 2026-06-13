using System;

namespace StudentResultNotification
{
    // Delegate Declaration
    public delegate void ResultNotification(string message);

    // Publisher Class
    class ResultPublisher
    {
        // Event Declaration
        public event ResultNotification ResultPublished;

        public void EvaluateResult(int marks)
        {
            Console.WriteLine("\nResult Published"); 

            if (ResultPublished != null)
            {
                if (marks >= 40)
                {
                    ResultPublished("Congratulations! You have passed the examination.");
                }
                else
                {
                    ResultPublished("Sorry! You have failed the examination.");
                }
            }
        }
    }

    // Subscriber Class
    class ResultSubscriber
    {
        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Input Student Details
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
            publisher.ResultPublished += subscriber.DisplayMessage;

            // Evaluate and Publish Result
            publisher.EvaluateResult(marks);

            Console.ReadKey();
        }
    }
}