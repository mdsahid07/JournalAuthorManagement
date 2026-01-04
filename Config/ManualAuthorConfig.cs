using System.Collections.Generic;

namespace JournalAuthorScheduler.Config
{
    public static class ManualAuthorConfig
    {
        // JournalNumber → (FirstAuthor, SecondAuthor)
        public static Dictionary<int, (string First, string Second)> ManualAssignments =
            new()
            {
                { 1, ("Person1", "Person2") },
                { 2, ("Person2", "Person3") },
                { 3, ("Person3", "Person4") },
                { 4, ("Person4", "Person5") },
                { 5, ("Person5", "Person6") },
                { 6, ("Person6", "Person1") }
            };
    }
}
