
public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.WriteLine();
            Console.WriteLine("Breathe in...");
            ShowSpinner(4);

            Console.WriteLine();
            Console.WriteLine("Breathe out...");
            ShowSpinner(4);
        }

        DisplayEndingMessage();
    }
}
