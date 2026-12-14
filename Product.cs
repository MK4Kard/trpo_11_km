using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace trpo_11
{
    public class Product
    {
        public string Name { get; set; } = null!;
        public int Count { get; set; }
        public double Price { get; set; }
    }
}
