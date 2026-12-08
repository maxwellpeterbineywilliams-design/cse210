using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public int GetScore()
    {
        return _score;
    }

    public void DisplayGoals()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordEvent(int goalNumber)
    {
        Goal goal = _goals[goalNumber - 1];

        int points = goal.RecordEvent();

        _score += points;
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }
    }
    private Goal CreateGoalFromString(string line)
    {
        string[] parts = line.Split('|');

        string goalType = parts[0];

        if (goalType == "SimpleGoal")
            {
                string shortName = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                bool isComplete = bool.Parse(parts[4]);

                SimpleGoal goal = new SimpleGoal(shortName, description, points);

                if (isComplete)
                {
                    goal.RecordEvent();
                }
                goal.RecordEvent();
        

                 return goal;
            }
        if (goalType == "EternalGoal")

            {
                string shortName = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                EternalGoal goal = new EternalGoal(shortName, description, points);

                return goal;
            }

        if (goalType == "ChecklistGoal")
            {
                string shortName = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int bonus = int.Parse(parts[5]);
                int amountCompleted = int.Parse(parts[6]);

                ChecklistGoal goal = new ChecklistGoal(shortName,description,points,target,bonus);

                for (int i = 0; i < amountCompleted; i++)
                {
                    goal.RecordEvent();
                }

                return goal;
            }

    return null;

    }

    public void LoadGoals(string filename)
    {
        _goals.Clear();

        using (StreamReader reader = new StreamReader(filename))
        {
            _score = int.Parse(reader.ReadLine());

            string line;

            while ((line = reader.ReadLine()) != null)
            {
                Goal goal = CreateGoalFromString(line);

                if (goal != null)
                {
                    _goals.Add(goal);
                }
            }
        }
    }
}





