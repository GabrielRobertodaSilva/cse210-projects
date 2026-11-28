using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private static readonly Random _random = new Random();
    private const string _LogFileName = "mindfulness_log.txt";

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        int duration = 0;
        while (duration <= 0)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out duration) || duration <= 0)
            {
                Console.WriteLine("Please enter a valid positive number of seconds.");
            }
        }
        _duration = duration;

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name} Activity.");
        LogActivity();
        ShowSpinner(4);
    }

    protected string GetUniqueRandomItem(List<string> sourceList, List<string> availableList)
    {
        if (availableList.Count == 0)
        {
            availableList.AddRange(sourceList);
        }

        int index = _random.Next(availableList.Count);
        string selected = availableList[index];
        availableList.RemoveAt(index);
        return selected;
    }

    private void LogActivity()
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {_name} Activity | {_duration}s{Environment.NewLine}";
        File.AppendAllText(_LogFileName, entry);
    }

    public static void DisplayActivityLog()
    {
        Console.Clear();
        Console.WriteLine("=== Mindfulness Session Log ===");
        Console.WriteLine();

        if (!File.Exists(_LogFileName))
        {
            Console.WriteLine("No sessions recorded yet.");
        }
        else
        {
            string[] lines = File.ReadAllLines(_LogFileName);
            foreach (string line in lines)
            {
                Console.WriteLine($"  • {line}");
            }
            Console.WriteLine();
            Console.WriteLine($"Total completed sessions: {lines.Length}");
        }

        Console.WriteLine();
        Console.Write("Press Enter to return to the menu...");
        Console.ReadLine();
    }

    public void ShowSpinner(int seconds)
    {
        List<string> animationStrings = new List<string> { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            string s = animationStrings[i % animationStrings.Count];
            Console.Write(s);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i++;
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            string spaces = new string(' ', i.ToString().Length);
            string backspaces = new string('\b', i.ToString().Length);
            Console.Write($"{backspaces}{spaces}{backspaces}");
        }
    }
}