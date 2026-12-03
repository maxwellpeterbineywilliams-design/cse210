using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can.")
    {
        _prompts = new List<string>();

        _prompts.Add("List as many things as you can that you are grateful for.");
        _prompts.Add("List as many personal strengths as you can.");
        _prompts.Add("List as many good things about your family as you can.");
        _prompts.Add("List as many things as you can that make you happy.");
    }

    public string GetRandomPrompt()
    {
        Random random = new Random();

        int index = random.Next(_prompts.Count);

        return _prompts[index];
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        Console.WriteLine();
        Console.WriteLine(GetRandomPrompt());

        Console.WriteLine();
        Console.WriteLine("Start listing items when you are ready.");

        DateTime startTime = DateTime.Now;
        int count = 0;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            string answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                count++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {count} items.");

        DisplayEndingMessage();
    }
}