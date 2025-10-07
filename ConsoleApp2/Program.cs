using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sayi1, sayi2, sonuc;
            char islem;
            Console.Write("1. Sayiyi Giriniz:");
            sayi1 = int.Parse(Console.ReadLine());
            Console.Write("2. Sayiyi Giriniz:");
            sayi2 = int.Parse(Console.ReadLine());
            Console.Write("yapmak istediginiz islemi giriniz(+,-,*,/):");
            islem=char.Parse(Console.ReadLine());

            switch (islem)
            {
                case '+':
                    sonuc = sayi1 + sayi2;
                    Console.WriteLine("Sonuc:" + sonuc);
                    break;

                case '-':
                    sonuc = sayi1 - sayi2;
                    Console.WriteLine("sonuc: " + sonuc);
                    break;

                case '*':
                    sonuc = sayi1 * sayi2;
                    Console.WriteLine("sonuc: " +sonuc);
                    break;

                case '/':
                    sonuc = sayi1 / sayi2;
                    Console.WriteLine("sonuc:" + sonuc);
                    break;

            }

            Console.Read();
        }
    }
}
