using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    internal class FailedEntry : IJournalEntry
    {
        public string Reason { get; set; }
        public string ToLogLine() => $"FAILED|{Reason}";
        public string ToScreenLine() => $"[Ошибка] Операция не удалась: {Reason}";
    }
}
