using System;
using System.Collections.Generic;

namespace JournalAuthorScheduler.Utils
{
    public static class ValidationHelper
    {
        public static void Ensure(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        public static void ValidateManualAssignment(
            Dictionary<string, HashSet<int>> history,
            string person,
            int position)
        {
            Ensure(
                !history[person].Contains(position),
                $"{person} already used position {position}"
            );
        }
    }
}
