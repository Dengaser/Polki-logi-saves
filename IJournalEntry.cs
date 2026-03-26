using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    public interface IJournalEntry
    {
        string ToLogLine();
        string ToScreenLine(); 
    }
}
