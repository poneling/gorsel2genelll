using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListMetodlari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var kisiler = FakeData.Persons;
            var uygunKisi = kisiler.FirstOrDefault(x => x.Id == 10);
            Console.WriteLine($"kişinin adı: {uygunKisi.Name}");
            //var uygunKisi2 = kisiler.First(x => x.Id == 3);
            //Console.WriteLine($"ikinci kişinin adı : {uygunKisi2.Name}");

            var buyukOlanlar24 = kisiler.Where(x => x.Age > 24).ToList();
            Console.WriteLine($"24 yaşından büyük olanlar {buyukOlanlar24.Count} adettir.");
            for (int i = 0; i < buyukOlanlar24.Count; i++)
            {
                buyukOlanlar24[i].BilgiYazdir();
            }
            var buyukOlanlar24veOnaylilar = kisiler.Where(x => x.Age > 24 && x.Approved).ToList();
            Console.WriteLine($"24 yaşından büyük ve onaylı olanlar {buyukOlanlar24veOnaylilar.Count} adettir. ");
            for (int i = 0; i < buyukOlanlar24veOnaylilar.Count; i++)
            {
                buyukOlanlar24veOnaylilar[i].BilgiYazdir();

            }

            Console.WriteLine("****************SELECT*******************");
            var isimler = kisiler.Select(k=>k.Name).ToList();
            Console.WriteLine("KİŞİLERİN İSİMLERİ:");
            for (int i = 0; i < isimler.Count; i++)
            {
                Console.WriteLine(isimler[i]);
            }
            var isimler2 = kisiler.Select(t=>$"{t.Name} {t.Lastname}").ToList();
            Console.WriteLine("KİŞİLERİN TAM İSİMLERİ:");
            for (int i = 0; i < isimler2.Count; i++)
            {
                Console.WriteLine(isimler2[i]);
            }

            var kisiler3 = kisiler.Select(t => new yenisinif()
            {
                isim = t.Name,
                yas = t.Age,
                onayDurumu=t.Approved ? "onaylı" : "onaysız",



            }).ToList();

            for (int i = 0;i < kisiler3.Count;i++)
            {
                var k=kisiler3[i];
                Console.WriteLine($"{k.isim} {k.yas} {k.onayDurumu}");
            }
            var secmece = kisiler.Where(k => k.Id > 6).Select(k => new yenisinif
            {
                isim = k.Name,
                yas = k.Age,
                onayDurumu = k.Approved ? "ONAYLI" : "ONAYSIZ",
            }).ToList();
            Console.WriteLine("***************secmece*****************");
            for (int i = 0; i < secmece.Count; i++)
            {
                var k = secmece[i];
                Console.WriteLine($"{k.isim} {k.yas} {k.onayDurumu}");
            }

        }
    }
}
