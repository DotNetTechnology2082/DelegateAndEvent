using System;

namespace StudentResultNotification
{
    // Step 1: Declare delegate
    public delegate void ResultNotification(string message);

    // Step 2: Publisher class
    class ResultPublisher
    {
        // Declare event based on delegate
        public event ResultNotification OnResultPublished;

        // Method to evaluate result
        public void EvaluateResult(int marks)
        {
            Console.WriteLine("Result Published");

            if (marks >= 40)
            {
                OnResultPublished?.Invoke("Congratulations! You have passed the examination.");
            }
            else
            {
                OnResultPublished?.Invoke("Sorry! You have failed the examination.");
            }
        }
    }

    // Step 3: Subscriber class
    class ResultSubscriber
    {
        // Event handler method
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }

    // Step 4: Main class
    class Program
    {
        static void Main(string[] args)
        {
            // Input student details
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Marks: ");
            int marks = Convert.ToInt32(Console.ReadLine());

            // Create objects
            ResultPublisher publisher = new ResultPublisher();
            ResultSubscriber subscriber = new ResultSubscriber();

            // Subscribe event
            publisher.OnResultPublished += subscriber.ShowMessage;

            // Evaluate result (event triggered here)
            publisher.EvaluateResult(marks);

            Console.ReadLine();
        }
    }
}