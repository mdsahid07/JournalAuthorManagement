using System;
using System.Collections.Generic;
using System.Linq;
using JournalPositionTracker.Utils;

namespace JournalPositionTracker.Services
{
    public class PositionRotationService
    {
        private readonly List<string> _people = new()
        {
            "Anwar",
            "Sharif",
            "Kallol",
            "Sahid",
            "Abidur",
            "Chandan"
        };

        public void GenerateAssignments()
        {
            int journalCount = _people.Count;

            for (int journal = 0; journal < journalCount; journal++)
            {
                string firstAuthor = _people[journal];

                List<string> remaining = _people
                    .Where(p => p != firstAuthor)
                    .ToList();

                RotationHelper.RotateLeft(remaining, journal);

                Console.WriteLine($"Journal {journal + 1}");
                Console.WriteLine($"Position 1: {firstAuthor}");

                for (int i = 0; i < remaining.Count; i++)
                {
                    Console.WriteLine($"Position {i + 2}: {remaining[i]}");
                }

                Console.WriteLine();
            }
        }
    }
}
