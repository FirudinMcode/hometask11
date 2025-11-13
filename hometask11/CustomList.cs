namespace hometask11
{
    public class CustomList<T>
    {
        private T[] items;
        private int count;

        public CustomList(int capacity = 2)
        {
            items = new T[capacity];
            count = 0;
        }

        public int Count => count;

        public void Add(T item)
        {
            EnsureCapacity();
            items[count++] = item;
        }

        public void AddRange(T[] newItems)
        {
            foreach (var item in newItems)
            {
                Add(item);
            }
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > count)
            {
                Console.WriteLine("Invalid index!");
                return;
            }

            EnsureCapacity();

            for (int i = count; i > index; i--)
            {
                items[i] = items[i - 1];
            }

            items[index] = item;
            count++;
        }

        public void InsertRange(int index, T[] newItems)
        {
            if (index < 0 || index > count)
            {
                Console.WriteLine("Invalid index!");
                return;
            }

            foreach (var item in newItems)
            {
                Insert(index, item);
                index++;
            }
        }

        public void Remove(T item)
        {
            int index = Array.IndexOf(items, item, 0, count);
            if (index == -1)
            {
                Console.WriteLine("Item not found!");
                return;
            }

            RemoveAt(index);
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Invalid index!");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }

            count--;
        }


        public void Clear()
        {
            for (int i = 0; i < count; i++)
                items[i] = default(T);

            count = 0;
        }

        public void ShowAll()
        {
            if (count == 0)
            {
                Console.WriteLine("List is empty!");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i]}");
            }
        }

        private void EnsureCapacity()
        {
            if (count == items.Length)
            {
                Array.Resize(ref items, items.Length * 2);
            }
        }
    }
}
