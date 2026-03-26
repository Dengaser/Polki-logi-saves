using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    internal class MovedEntry : IJournalEntry
    {
        public string ProductName { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string ToLogLine() => $"MOVED|{ProductName}|{From}|{To}";
        public string ToScreenLine() => $"[Перемещение] Товар '{ProductName}' перемещен из {From} в {To}";
    }
}
