using CustomList.Models;

namespace CustomList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomList<int> list = new CustomList<int>();
            list.Add(13);
            list.Add(19);
            list.Add(26);

            Console.WriteLine("Elementler:");
            list.PrintAll();

            list.Remove(20);
            Console.WriteLine("26 silindi:");
            list.PrintAll();

            Console.WriteLine("13 var? " + list.Contains(10));
            Console.WriteLine("19 indexi: " + list.IndexOf(30));
            Console.WriteLine("count: " + list.Count);

            list.Clear();
            Console.WriteLine("siyahi temizlendi. Bosdur? " + list.IsEmpty);
  
            list.Insert(0, 14); 
            Console.WriteLine("Insert (1,15):");
            list.PrintAll();

            list.RemoveAt(0); 
            Console.WriteLine("RemoveAt(2):");
            list.PrintAll();

        }
    }
}
