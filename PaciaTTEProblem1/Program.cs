using System;
using System.Collections.Generic;
using System.Numerics;

class Participant
{
    public string ID;
    public string Name;
    public int Score;

    public override bool Equals(object obj) => obj is Participant p && p.ID == ID;
    public override int GetHashCode() => ID.GetHashCode();
}

class Program
{
    static void Main()
    {
        HashSet<Participant> part = new HashSet<Participant>();

        while (true)
        {
            Console.WriteLine("\n TOURNAMENT RANKING MANAGEMENT SYSTEM ");
            Console.WriteLine("[1] REGISTER PARTICIPANT");
            Console.WriteLine("[2] SEARCH PARTICIPANT");
            Console.WriteLine("[3] DISPLAY ALL PARTICIPANTS");
            Console.WriteLine("[4] DISPLAY TOP SCORER");
            Console.WriteLine("[5] EXIT");
            Console.Write("ENTER CHOICE: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("\nID: ");
                    string id = Console.ReadLine();
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Score: ");
                    int score = int.Parse(Console.ReadLine());
                    if (part.Add(new Participant { ID = id, Name = name, Score = score }))
                        Console.WriteLine("Participant successfully reistered!");
                    else
                        Console.WriteLine("That ID is already taken!");
                    break;

                case "2":
                    Console.Write("\nEnter Participant ID: ");
                    string findId = Console.ReadLine();

                    if (part.TryGetValue(new Participant { ID = findId }, out Participant acc))
                    {
                        Console.WriteLine("\nParticipant Found!\n");
                        Console.WriteLine($"ID: {acc.ID} | Name: {acc.Name} | Score: {acc.Score}");
                    }
                    else
                    {
                        Console.WriteLine("Participant not found.");
                    }
                    break;
                case "3":
                    Console.WriteLine("\nREGISTERED PARTICIPANTS:\n");
                    foreach (Participant p in part)
                    {
                        Console.WriteLine($"ID: {p.ID} | Name: {p.Name} | Score: {p.Score}");

                    }
                    {
                        Console.Write($"\nTotal Participants: {part.Count}\n");
                    }
                    break;

                case "4":
                    if (part.Count == 0)
                    {
                        Console.WriteLine("\n======TOURNAMENT TOP SCORER======\n");
                        break;
                    }
                    Console.WriteLine("\n======TOURNAMENT TOP SCORER======\n");
                    Participant highest = null;
                    foreach (Participant p in part)
                    {
                        if (highest == null || p.Score > highest.Score)
                        {
                            highest = p;
                        }
                    }
                    Console.WriteLine($"ID: {highest.ID} | Name: {highest.Name} | Score: {highest.Score}");
                    break;
                case "5":
                    return;

                default:
                    Console.WriteLine("umayos ka.");
                    break;
            }
        }
    }
}