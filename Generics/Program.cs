using System;
namespace Generics
{
    class program
    {
        static void Main(string[] args)
        {

           var people = new gen<person>();
            people.add(new person { name = "John", age = 30 });
            people.add(new person { name = "Jane", age = 25 });
            people.display();


            Console.ReadKey();
        }

    }

    class person { 
      public string name { get; set; }
       public int age { get; set; }

        public override string ToString()
         {
              return $"name: {name}, age: {age}";
        }
    }

    class gen<T> where T : class
    {

        private T[] items;
        public void add(T item)
        {
            if (items is null)
            {
                items = new T[] { item };
            }
            else
            {
                var length = items.Length;
                var dest = new T[length + 1];
                for (var i = 0; i < length; i++)
                {
                    dest[i] = items[i];
                }
                dest[dest.Length - 1] = item;

                items = dest;
            }
        }

        public void remove(int index)
        {
            if (index < 0 || index >= items.Length)
                return;
            var pos = 0;
            var dest = new T[items.Length - 1];
            for (int i = 0; i < items.Length; i++)
            {
                if ((index == i))
                {
                    continue;
                    dest[index++] = items[i];
                }
            }
            items = dest;
        }

        public bool empty => items == null || items.Length == 0;

        public void display()
        {
            Console.Write("[");
            for (int i = 0; i < items.Length; i++)
            {
                {
                    Console.Write(items[i]);
                    if (i != items.Length - 1)
                        Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }
    }
}
