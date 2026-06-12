using System;

namespace StudentResultNotification
{
    // Delegate Declaration
    public delegate void ResultNotificationHandler(bool isPassed);

    // Event Publisher Class
    class ResultPublisher
    {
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

    // Event Subscriber Class
    class ResultSubscriber
    {
        public void DisplayResult(bool isPassed)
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

            ResultPublisher publisher = new ResultPublisher();
            ResultSubscriber subscriber = new ResultSubscriber();

            // Subscribe Event
            publisher.ResultPublished += subscriber.DisplayResult;

            // Evaluate and Publish Result
            publisher.EvaluateResult(marks);

            Console.ReadKey();
        }
    }
}