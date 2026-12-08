using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");

        GoalManager goalManager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Eternal Quest");
            Console.WriteLine($"You have {goalManager.GetScore()} points.");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice: ");

            string choice = Console.ReadLine();

            if (choice == "2")
            {
            goalManager.DisplayGoals();
            }
            else if (choice == "3")
            {
            Console.Write("Enter the filename: ");
            string filename = Console.ReadLine();

            goalManager.SaveGoals(filename);

            Console.WriteLine("Goals saved successfully.");
            }

            else if (choice == "4")
            {
            Console.Write("Enter the filename: ");
            string filename = Console.ReadLine();

            goalManager.LoadGoals(filename);

            Console.WriteLine("Goals loaded successfully.");
            }


            else if (choice == "6")
            {
             running = false;
            }
            else if (choice == "5")
            {
            goalManager.DisplayGoals();

            Console.Write("Which goal did you accomplish? ");
            int goalNumber = int.Parse(Console.ReadLine());

            goalManager.RecordEvent(goalNumber);
            } 
            if (choice == "1")
            {
            Console.WriteLine();
            Console.WriteLine("The types of goals are:");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");
            Console.Write("Which type of goal would you like to create? ");

            string goalType = Console.ReadLine();
            Console.Write("What is the name of your goal? ");
            string shortName = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
            int points = int.Parse(Console.ReadLine());

            if (goalType == "1")
            {
            SimpleGoal goal = new SimpleGoal(shortName, description, points);
            goalManager.AddGoal(goal);
            }
            else if (goalType == "2")
                {
            EternalGoal goal = new EternalGoal(shortName, description, points);
            goalManager.AddGoal(goal);
                }
            else if (goalType == "3")
            {
            Console.Write("How many times does this goal need to be completed? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for completing the goal? ");
            int bonus = int.Parse(Console.ReadLine());

            ChecklistGoal goal = new ChecklistGoal(shortName, description, points, target, bonus);
            goalManager.AddGoal(goal);
            }
            else if (choice == "2")
            {
            goalManager.DisplayGoals();
            }
        }
        }
    }
}
    