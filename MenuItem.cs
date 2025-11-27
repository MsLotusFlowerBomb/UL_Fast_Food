using System;

namespace ULFastFood
{
    public class MenuItem
    {
        public int Id { get; }
        public string Name { get; }
        public string Category { get; }
        public decimal Price { get; }

        public MenuItem(int id, string name, string category, decimal price)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Id}. {Name} - {Price:C}";
        }
    }
}
using System;

namespace ULFastFood
{
    public class MenuItem
    {
        public int Id { get; }
        public string Name { get; }
        public string Category { get; }
        public decimal Price { get; }

        public MenuItem(int id, string name, string category, decimal price)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Id}. {Name} - {Price:C}";
        }
    }
}
