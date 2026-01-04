using System.Collections.Generic;
using System.Linq;

namespace JournalPositionTracker.Utils
{
    public static class RotationHelper
    {
        public static void RotateLeft(List<string> list, int times)
        {
            times %= list.Count;
            var rotated = list.Skip(times).Concat(list.Take(times)).ToList();
            list.Clear();
            list.AddRange(rotated);
        }
    }
}
