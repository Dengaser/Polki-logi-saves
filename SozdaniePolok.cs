using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    internal class Shelf
    {
        public string Name { get;}
        private readonly string[] _slots;
        public Shelf(string name, int size)
        {
            Name = name;
            _slots = new string[size];
        }
        public bool Put(int slot, string product)
        {
            if (slot < 1 || slot > _slots.Length || _slots[slot - 1] != null) return false;
            _slots[slot - 1] = product;
            return true;
        }
        public string Take(int slot)
        {
            if (slot < 1 || slot > _slots.Length || _slots[slot - 1] == null) return null;
            string product = _slots[slot - 1];
            _slots[slot - 1] = null;
            return product;
        }
        public string GetProduct(int slot) => (slot >= 1 && slot <= _slots.Length) ? _slots[slot - 1] : null;
        public int Size => _slots.Length;


    }
}
