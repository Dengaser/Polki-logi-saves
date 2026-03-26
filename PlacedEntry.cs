using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    internal class PlacedEntry : IJournalEntry
    {
        public string ProductName { get; set; }
        public string Shelf { get; set; }
        public int Slot { get; set; }
        public string ToLogLine() => $"PLACED|{ProductName}|{Shelf}|{Slot}";
        public string ToScreenLine() => $"[Размещение] Товар '{ProductName}' положен на полку {Shelf}, слот {Slot}";

    }
}
