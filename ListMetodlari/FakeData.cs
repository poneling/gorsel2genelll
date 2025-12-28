using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListMetodlari
{
    public class FakeData
    {
        public static List<Person> Persons = new List<Person> {

        new Person{
            Id = 1,Name = "Foo",Lastname = "Bar",Age=29,Approved=true
        },
        new Person{
            Id = 2,Name = "berivan",Lastname = "kaya",Age=22,Approved=true
        },
        new Person{
            Id = 3,Name = "mustafa",Lastname = "biçkin",Age=21,Approved=false
        },
        new Person{
            Id = 4,Name = "irem şevval",Lastname = "baş",Age=22,Approved=false
        },
        new Person{
            Id = 5,Name = "kadir",Lastname = "aba",Age=35,Approved=true
        },
        new Person{
            Id = 6,Name = "ali",Lastname = "atasoy",Age=21,Approved=false
        },
        new Person{
            Id = 7,Name = "fatma",Lastname = "birkaç",Age=20,Approved=true
        },
        new Person{
            Id = 8,Name = "beyza",Lastname = "yıldız",Age=19,Approved=false
        },
        new Person{
            Id = 9,Name = "yeşim",Lastname = "yıldırım",Age=24,Approved=true
        },
        new Person{
            Id = 10,Name = "kezban",Lastname = "yobaz",Age=28,Approved=false
        }



        };
    }
}
