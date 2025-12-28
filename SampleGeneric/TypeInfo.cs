using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleGeneric
{
    public class TypeInfo<T>
    {
        private T _value;
        public TypeInfo(T value)
        {
            _value = value;
        }
        public void PrintTypeDetails()
        {
            Type type = typeof(T);
            Console.WriteLine("=== Tip Bilgileri===");
            Console.WriteLine($"Tip Adı:{type.Name}");
            Console.WriteLine($"Tam Adı:{type.FullName}");
            Console.WriteLine($"Namespace:{type.Namespace}");
            Console.WriteLine($"Tip mi?:{type.IsClass}");
            Console.WriteLine($"Struct mi?:{type.IsValueType}");
            Console.WriteLine($"Generic mi? Adı:{type.IsGenericType}");
            Console.WriteLine($"Assembly:{type.Assembly.FullName}");
            Console.WriteLine($"Verilen Değer: {_value}");
        }
    }
   
}
