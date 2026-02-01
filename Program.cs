using System;
using System.Collections.Generic;
using System.IO;

class Entry
{
    public string Prompt { get; set; }
    public string Response { get; set; }
    public string Date { get; set; }
    public int MoodScore { get; set; }

    public Entry(string prompt, string response, int moodScore)
    {
        Prompt = prompt;
        Response = response;
        MoodScore = moodScore;
        Date = DateTime.Now.ToShortDateString();
    }

    public void DisplayEntry()
    {
        Console.WriteLine($"Date: {Date}");
        Console.WriteLine($"Prompt: {Prompt}");
        Console.WriteLine($"Response: {Response}");
        Console.WriteLine($"Mood Score (1-10): {MoodScore}");
        Console.WriteLine("--------------------------");
    }

    public string ToFileString()
    {
        return $"{Date}|{Prompt}|{Response}|{MoodScore}";
    }

    public static Entry FromFileString(string line)
    {
        string[] parts = line.Split('|');
        int mood = int.Parse(parts[3]);
        return new Entry(parts[1], parts[2], mood) { Date = parts[0] };
    }
}

class Journal
{
    private List<Entry> entries = new List<Entry>();
    private List<string> prompts = new List<string>
    {
        "Who was the most interesting person I met today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What was I grateful for today?",
        "What challenged me today?",
        "What made me smile today?"
    };

    private Random random = new Random();

    public void AddEntry()
    {
        string prompt = prompts[random.Next(prompts.Count)];
        Console.WriteLine(prompt);
        Console.Write("Your response: ");
        string response = Console.ReadLine();

        int moodScore = 0;
        bool validInput = false;
        while (!validInput)
        {
            Console.Write("Enter your mood score (1-10): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out moodScore) && moodScore >= 1 && moodScore <= 10)
            {
                validInput = true;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number between 1 and 10.");
            }
        }

        entries.Add(new Entry(prompt, response, moodScore));
        Console.WriteLine("Entry added!");
    }

    public void DisplayEntries()
    {
        if (entries.Count == 0)
        {
            Console.WriteLine("There are no journal entries to display.");
            return;
        }

        foreach (var entry in entries)
        {
            entry.DisplayEntry();
        }
    }

    public void SaveToFile(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            foreach (var entry in entries)
            {
                writer.WriteLine(entry.ToFileString());
            }
        }
        Console.WriteLine($"Journal saved to {filename}");
    }

    public void LoadFromFile(string filename)
    {
        entries.Clear();
        string[] lines = File.ReadAllLines(filename);
        foreach (var line in lines)
        {
            entries.Add(Entry.FromFileString(line));
        }
        Console.WriteLine($"Journal loaded from {filename}");
    }
}

class Program
{
    static void Main()
    {
        Journal journal = new Journal();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Journal Menu ---");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Display journal");
            Console.WriteLine("3. Save journal to file");
            Console.WriteLine("4. Load journal from file");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    journal.AddEntry();
                    break;
                case "2":
                    journal.DisplayEntries();
                    break;
                case "3":
                    Console.Write("Enter filename to save: ");
                    string saveFile = Console.ReadLine();
                    journal.SaveToFile(saveFile);
                    break;
                case "4":
                    Console.Write("Enter filename to load: ");
                    string loadFile = Console.ReadLine();
                    journal.LoadFromFile(loadFile);
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please enter 1-5.");
                    break;
            }
        }

        Console.WriteLine("Goodbye!");
    }
}