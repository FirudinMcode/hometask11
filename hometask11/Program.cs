namespace hometask11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CustomList<string> list = new CustomList<string>();

            list.Add("Elgun");
            list.Add("Firudin");
            list.AddRange(new string[] { "User1", "User2", "User3" });

            list.ShowAll();
            Console.WriteLine("\nInsert User5 at index 2:");
            list.Insert(2, "User5");
            list.ShowAll();

            Console.WriteLine("\nInsertRange at index 1:");
            list.InsertRange(1, new string[] { "User11", "User12" });
            list.ShowAll();

            Console.WriteLine("\nRemoveAt(4):");
            list.RemoveAt(4);
            list.ShowAll();

            Console.WriteLine("\nRemove(\"User1\"):");
            list.Remove("User1");
            list.ShowAll();

            Console.WriteLine("\nClearing list:");
            list.Clear();
            list.ShowAll();
        }
    }
}
