using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    internal class TakenEntry : IJournalEntry
    {
        public string ProductName { get; set; }
        public string Shelf { get; set; }
        public int Slot { get; set; }
        public string ToLogLine() => $"TAKEN|{ProductName}|{Shelf}|{Slot}";
        public string ToScreenLine() => $"[Изъятие] Товар '{ProductName}' взят с полки {Shelf}, слот {Slot}";
    }
}
