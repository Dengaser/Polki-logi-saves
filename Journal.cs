using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace S2_DZ2
{
    internal class Journal<T> where T : IJournalEntry
    {
        private readonly List<T> _entries = new List<T>();
        private readonly string _filePath;
        private readonly Func<string, T> _parser;
        public Journal(string filePath, Func<string, T> parser)
        {
            _filePath = filePath;
            _parser = parser;
            LoadFromFile();
        }
        public void Add(T entry)
        {
            _entries.Add(entry);
            File.AppendAllLines(_filePath, new[] { entry.ToLogLine() });
        }

        public IEnumerable<T> GetAll() => _entries.AsReadOnly();
        private void LoadFromFile()
        {
            if (!File.Exists(_filePath)) return;
            var lines = File.ReadAllLines(_filePath);
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    _entries.Add(_parser(line));
            }
        }
    }
}
