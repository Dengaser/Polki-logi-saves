using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_DZ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int S = 5;
            var shelfA = new Shelf("A", S);
            var shelfB = new Shelf("B", S);
            var placedLog = new Journal<PlacedEntry>("placed.log", s => {
                var p = s.Split('|'); return new PlacedEntry { ProductName = p[1], Shelf = p[2], Slot = int.Parse(p[3]) };
            });
            var takenLog = new Journal<TakenEntry>("taken.log", s => {
                var p = s.Split('|'); return new TakenEntry { ProductName = p[1], Shelf = p[2], Slot = int.Parse(p[3]) };
            });
            var movedLog = new Journal<MovedEntry>("moved.log", s => {
                var p = s.Split('|'); return new MovedEntry { ProductName = p[1], From = p[2], To = p[3] };
            });
            var failedLog = new Journal<FailedEntry>("failed.log", s => new FailedEntry { Reason = s.Split('|')[1] });
            while (true)
            {
                Console.WriteLine("\n1 - Положить, 2 - Забрать, 3 - Перенести, 4 - Журналы, 5 - Выход");
                string choice = Console.ReadLine();

                if (choice == "5") break;

                switch (choice)
                {
                    case "1":
                        Console.Write("Полка (A/B): "); string pName = Console.ReadLine().ToUpper();
                        if (pName != "A" && pName != "B")
                        {
                            Console.WriteLine("Ошибка: Допустимы только полки A или B.");
                            failedLog.Add(new FailedEntry { Reason = $"Попытка обращения к несуществующей полке: {pName}" });
                            continue;
                        }
                        Console.Write("Слот (1-5): "); int slot = InputInt(Console.ReadLine());
                        Console.Write("Товар: "); string prod = Console.ReadLine();
                        var shelf = pName == "A" ? shelfA : shelfB;
                        if (shelf.Put(slot, prod))
                            placedLog.Add(new PlacedEntry { ProductName = prod, Shelf = pName, Slot = slot });
                        else
                            failedLog.Add(new FailedEntry { Reason = $"Не удалось положить {prod} в {pName}:{slot}" });
                        break;
                    case "2": 
                        Console.Write("Полка (A/B): "); string pName2 = Console.ReadLine().ToUpper();
                        if (pName2 != "A" && pName2 != "B")
                        {
                            Console.WriteLine("Ошибка: Допустимы только полки A или B.");
                            failedLog.Add(new FailedEntry { Reason = $"Попытка обращения к несуществующей полке: {pName2}" });
                            continue;
                        }
                        Console.Write("Номер слота (1-5): ");
                        if (!int.TryParse(Console.ReadLine(), out int slot2)) break;

                        var shelf2 = (pName2 == "A") ? shelfA : shelfB;
                        string takenProd = shelf2.Take(slot2);

                        if (takenProd != null)
                        {
                            takenLog.Add(new TakenEntry { ProductName = takenProd, Shelf = pName2, Slot = slot2 });
                            Console.WriteLine($"Забран товар: {takenProd}");
                        }
                        else
                        {
                            Console.WriteLine("Нельзя забрать: слот пуст.");
                            failedLog.Add(new FailedEntry { Reason = $"Попытка забрать из пустого слота {pName2}:{slot2}" });
                        }
                        break;
                    case "3": 
                        Console.Write("Полка-источник (A/B): "); string fromShelfName = Console.ReadLine().ToUpper();
                        if (fromShelfName != "A" && fromShelfName != "B")
                        {
                            Console.WriteLine("Ошибка: Допустимы только полки A или B.");
                            failedLog.Add(new FailedEntry { Reason = $"Попытка обращения к несуществующей полке: {fromShelfName}" });
                            continue;
                        }
                        Console.Write("Слот-источник (1-5): ");
                        if (!int.TryParse(Console.ReadLine(), out int fromSlot)) break;

                        Console.Write("Полка-назначение (A/B): "); string toShelfName = Console.ReadLine().ToUpper();
                        Console.Write("Слот-назначение (1-5): ");
                        if (!int.TryParse(Console.ReadLine(), out int toSlot)) break;

                        var sFrom = (fromShelfName == "A") ? shelfA : shelfB;
                        var sTo = (toShelfName == "A") ? shelfA : shelfB;

                        string productToMove = sFrom.GetProduct(fromSlot);

                        if (productToMove == null)
                        {
                            Console.WriteLine("Ошибка: исходный слот пуст.");
                            failedLog.Add(new FailedEntry { Reason = $"Перенос из пустого слота {fromShelfName}:{fromSlot}" });
                        }
                        else if (sTo.GetProduct(toSlot) != null)
                        {
                            Console.WriteLine("Ошибка: целевой слот занят.");
                            failedLog.Add(new FailedEntry { Reason = $"Перенос в занятый слот {toShelfName}:{toSlot}" });
                        }
                        else
                        {
                            
                            sFrom.Take(fromSlot);
                            sTo.Put(toSlot, productToMove);

                            movedLog.Add(new MovedEntry
                            {
                                ProductName = productToMove,
                                From = $"{fromShelfName}:{fromSlot}",
                                To = $"{toShelfName}:{toSlot}"
                            });
                            Console.WriteLine("Операция выполнена.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("--- События ---");
                        foreach (var e in placedLog.GetAll()) Console.WriteLine(e.ToScreenLine());
                        foreach (var e in takenLog.GetAll()) Console.WriteLine(e.ToScreenLine());
                        foreach (var e in movedLog.GetAll()) Console.WriteLine(e.ToScreenLine());
                        foreach (var e in failedLog.GetAll()) Console.WriteLine(e.ToScreenLine());
                        break;
                }
            }

        }
        static int InputInt(string input)
        {
            if (int.TryParse(input, out int number))
            {
                return number;
            }
            else
            {
                return 0;
            }
        }
    }
}
