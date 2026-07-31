using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperatorOverload
{
    public class TestGenericClass<T>
    {
        public T ClassValue { get; set; }

        public TestGenericClass(T Value)
        {
            this.ClassValue = Value;
        }

        public void PrintValue()
        {
            Console.WriteLine(this.ClassValue);
        }
    }
}
