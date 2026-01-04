using System;
using System.Collections.Generic;
using System.Linq;

public class JournalSchedulerService
{
    private readonly List<string> people = new()
    {
        "Person1", "Person2", "Person3",
        "Person4", "Person5", "Person6"
    };

    private readonly JsonStorage storage = new();
    private List<JournalData> completedJournals;
    private Dictionary<string, HashSet<int>> usedPositions;

    public JournalSchedulerService()
    {
        completedJournals = storage.Load();
        usedPositions = people.ToDictionary(p => p, _ => new HashSet<int>());

        // rebuild usedPositions from JSON
        foreach (var journal in completedJournals)
        {
            foreach (var kv in journal.Positions)
            {
                usedPositions[kv.Value].Add(kv.Key);
            }
        }
    }

    public void Run()
    {
        int n = people.Count;

        // 🔹 1. Show ONLY completed journals
        if (completedJournals.Any())
        {
            Console.WriteLine("📘 Completed Journals\n");

            foreach (var journal in completedJournals.OrderBy(j => j.JournalNumber))
            {
                Console.WriteLine($"Journal {journal.JournalNumber} (COMPLETED)");
                PrintJournal(journal.Positions);
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("📘 No completed journals found.\n");
        }

        // 🔹 2. Find next open journal
        int nextJournal = Enumerable.Range(1, n)
            .FirstOrDefault(j =>
                !completedJournals.Any(c => c.JournalNumber == j));

        // 🔹 3. If all done → exit
        if (nextJournal == 0)
        {
            Console.WriteLine("🎉 All journals are COMPLETED!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            return;
        }

        // 🔹 4. Open only the next journal
        Console.WriteLine($"Journal {nextJournal} (OPEN)\n");

        var journalData = CreateBaseJournal(nextJournal);
        PrintJournal(journalData);

        var selectedInThisJournal = new HashSet<string>();

        PickAuthor(journalData, 1, selectedInThisJournal);
        PickAuthor(journalData, 2, selectedInThisJournal);

        Console.WriteLine("\nFinal Journal:");
        PrintJournal(journalData);

        Console.Write("\nMark this journal as COMPLETED? (Y/N): ");
        bool isDone = ReadYesNo();

        if (isDone)
        {
            SaveJournal(nextJournal, journalData);
            Console.WriteLine("✅ Journal marked as COMPLETED and saved.");
        }
        else
        {
            Console.WriteLine("❌ Journal NOT completed.");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }




    // ---------------- Core helpers ----------------

    private Dictionary<int, string> CreateBaseJournal(int journal)
    {
        var dict = new Dictionary<int, string>();
        for (int pos = 1; pos <= people.Count; pos++)
            dict[pos] = people[(journal - 1 + pos - 1) % people.Count];
        return dict;
    }

    private void PickAuthor(
      Dictionary<int, string> journal,
      int position,
      HashSet<string> selectedInThisJournal)
    {
        while (true)
        {
            Console.WriteLine($"\nPick Position {position} author:");
            string person = ReadPerson();

            // ❌ Same person twice in same journal
            if (selectedInThisJournal.Contains(person))
            {
                Console.WriteLine(
                    $"❌ {person} is already assigned to another position in this journal."
                );
                continue;
            }

            // ❌ Same position used in previous journals
            if (usedPositions[person].Contains(position))
            {
                Console.WriteLine(
                    $"❌ {person} already used Position {position} in a completed journal."
                );
                continue;
            }

            // Swap safely
            int currentPos = journal.First(x => x.Value == person).Key;
            (journal[currentPos], journal[position]) =
            (journal[position], journal[currentPos]);

            // ✅ Mark as used in this journal
            selectedInThisJournal.Add(person);
            return;
        }
    }


    private void SaveJournal(int journalNumber, Dictionary<int, string> data)
    {
        completedJournals.Add(new JournalData
        {
            JournalNumber = journalNumber,
            Positions = data
        });

        foreach (var kv in data)
            usedPositions[kv.Value].Add(kv.Key);

        storage.Save(completedJournals);
    }

    // ---------------- UI helpers ----------------

    private bool ReadYesNo()
    {
        while (true)
        {
            var input = Console.ReadLine()?.Trim().ToUpper();
            if (input == "Y") return true;
            if (input == "N") return false;
            Console.Write("Enter Y or N: ");
        }
    }

    private string ReadPerson()
    {
        while (true)
        {
            Console.Write($"Enter name ({string.Join(", ", people)}): ");
            var input = Console.ReadLine()?.Trim();

            var match = people.FirstOrDefault(
                p => p.Equals(input, StringComparison.OrdinalIgnoreCase));

            if (match != null)
                return match;

            Console.WriteLine("Invalid name.");
        }
    }

    private void PrintJournal(Dictionary<int, string> journal)
    {
        foreach (var pos in journal.Keys.OrderBy(x => x))
            Console.WriteLine($"Position {pos}: {journal[pos]}");
    }
}
