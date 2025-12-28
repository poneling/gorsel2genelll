using SampleGeneric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleGeneric
{
    public class Program
    {
        static void Main(string[] args)
        {
            //var intInfo = new TypeInfo<int>(42);
            //intInfo.PrintTypeDetails();
            //Console.WriteLine();
            //var stringInfo = new TypeInfo<string>("Merhaba");
            //stringInfo.PrintTypeDetails();
            //Console.WriteLine();
            //var listInfo = new TypeInfo<List<int>>(new List<int> {2 , 3 });
            //listInfo.PrintTypeDetails();

            Person p= new Person();
            p.Name = "Ali";
            p.Lastname = "Yılmaz";

            Department d= new Department();
            d.Name = "Satış";
            d.Code = "Sll";

            Product pr= new Product();
            pr.Name = "Ürün 1";
            pr.Price = 100;

            BaseService bs= new BaseService();
            
            Console.WriteLine("Person : ");
            bs.WriteData(p);
            Console.WriteLine("Deparment : ");
            bs.WriteData(d);

            Console.WriteLine("---------------------------------");

            bs.ScopedWriteData(p);
            bs.ScopedWriteData(pr);

            Console.ReadLine();


        }
    }
}
