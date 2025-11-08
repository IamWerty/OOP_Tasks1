using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Tasks
{
    public class Money
    {
        private int hryvnias;
        private int kopecks;

        public int Hryvnias
        {
            get => hryvnias;
            set
            {
                if (value < 0) throw new ArgumentException("Сума не може бути від’ємною");
                hryvnias = value;
            }
        }

        public int Kopecks
        {
            get => kopecks;
            set
            {
                if (value < 0 || value > 99) throw new ArgumentException("Копійки мають бути 0–99");
                kopecks = value;
            }
        }

        public Money(int hryvnias, int kopecks)
        {
            Hryvnias = hryvnias;
            Kopecks = kopecks;
        }

        public void SetAmount(int hryvnias, int kopecks)
        {
            Hryvnias = hryvnias;
            Kopecks = kopecks;
        }

        public override string ToString() => $"{Hryvnias}.{Kopecks:00} грн";

        public override bool Equals(object obj)
        {
            if (obj is Money other)
                return Hryvnias == other.Hryvnias && Kopecks == other.Kopecks;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Hryvnias, Kopecks);
    }
}
