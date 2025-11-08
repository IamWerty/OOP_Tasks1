using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Tasks
{
    public class Product
    {
        public string Name { get; set; }
        public Money Price { get; set; }

        public Product(string name, Money price)
        {
            Name = name;
            Price = price;
        }

        public void IncreasePrice(int h, int k)
        {
            int totalK = (Price.Hryvnias * 100 + Price.Kopecks) + (h * 100 + k);
            Price.Hryvnias = totalK / 100;
            Price.Kopecks = totalK % 100;
        }

        public void DecreasePrice(int h, int k)
        {
            int totalK = (Price.Hryvnias * 100 + Price.Kopecks) - (h * 100 + k);
            if (totalK < 0) totalK = 0;
            Price.Hryvnias = totalK / 100;
            Price.Kopecks = totalK % 100;
        }

        public override string ToString() => $"{Name}: {Price}";
    }
}
