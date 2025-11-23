using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;//usingler her bir kod kütüphaneye aittir

namespace _01_MainSubjects //projenin ismi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yazdırma Komutları
            //Console.WriteLine("Hello World");
            //Console.Write("Selam");

            //Console.WriteLine("***** Yemek Katagorileri *****");
            //Console.WriteLine();
            //Console.WriteLine("1-Çorbalar");
            //Console.WriteLine("2-Ana Yemekler");
            //Console.WriteLine("3-Soğuk Başlangıçlar");
            //Console.WriteLine("4-Salatalar");
            //Console.WriteLine("5-Tatlılar");
            //Console.WriteLine("6-Içecekler");
            //Console.WriteLine("");
            //Console.WriteLine("***** Yemek Katagorileri *****");
            //Console.Read();// enter basıldıgınde consolu kapatır
            #endregion

            #region String Degiskenler
            //string
            //degisken_turu degisken_adı;

            //string name;
            //name = "Furkan";
            //Console.Write(name);

            //string customerName;
            //string customerSurname;
            //string customerPhone;
            //string customerEmail, district, city;

            //customerName = "Ali";
            //customerSurname = "Veli";
            //customerPhone = "+90 555 555 55 55";
            //customerEmail = "deneme@mail.com";
            //district = "Kadiköy";
            //city = "İstanbul";

            //Console.WriteLine("**** Rezervasyon Kartı ***");
            //Console.WriteLine("");
            //Console.WriteLine("--------------------------------");
            //Console.WriteLine("Müşteri: " + customerName + " " +customerSurname );
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("Mail: "+customerEmail);
            //Console.WriteLine("Adres: " + district + "/" + city);
            //Console.WriteLine("--------------------------------");

            //Console.WriteLine();

            //customerName = "Ayşegül";
            //customerSurname = "Çınar";
            //customerPhone = "+90 000 000 00 00";
            //customerEmail = "test@mail.com";
            //district = "sapanca";
            //city = "Sakarya";


            //Console.WriteLine("--------------------------------");
            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("Mail: " + customerEmail);
            //Console.WriteLine("Adres: " + district + "/" + city);
            //Console.WriteLine("--------------------------------");




            #endregion

            #region Int Degiskenler

            //int number = 24;
            //Console.WriteLine(number);

            int hamburgerPrice = 300;
            int cokePrice = 30;
            int waterPrice = 10;
            int friesPrice = 50;
            int pizzaPrice = 250;
            int lemonadePrice = 30;

            Console.WriteLine("**** Restronat Menu ****");
            Console.WriteLine();
            Console.WriteLine("----Hamburger:" + hamburgerPrice+" TL");
            Console.WriteLine("----Coke :" + cokePrice+" TL");
            Console.WriteLine("----Kızartma :" + friesPrice+" TL");
            Console.WriteLine("----Pizza :" + pizzaPrice+" TL");
            Console.WriteLine("----Limonata :" + lemonadePrice+" TL");
            Console.WriteLine("----Su:" + waterPrice+" TL");
            Console.WriteLine();
            Console.WriteLine("**** Restronat Menu ****");


            Console.WriteLine();
            int hamburgerCount;
            int cokeCount;
            int waterCount;
            int friesCount;
            int pizzaCount;
            int lemonadeCount;

            int totalHamburgerPrice;
            int totalCokePrice;
            int totalWaterPrice;
            int totalFriesPrice;
            int totalPizzaPrice;
            int totalLemonadePrice;

            hamburgerCount = 3;
            cokeCount = 3;
            waterCount = 3;
            friesCount = 1;
            pizzaCount = 0;
            lemonadeCount = 0;

            totalHamburgerPrice =hamburgerCount * hamburgerPrice;
            totalCokePrice =cokeCount * cokePrice;
            totalWaterPrice =waterCount * waterPrice;
            totalFriesPrice =friesCount * friesPrice;
            totalPizzaPrice =pizzaCount * pizzaPrice;
            totalLemonadePrice = lemonadeCount * lemonadePrice;
            Console.WriteLine("---------");
            Console.WriteLine("Hamburger Tutarı: "+totalHamburgerPrice+"TL");
            Console.WriteLine("Kola Tutarı: "+totalCokePrice+"TL");
            Console.WriteLine("Su Tutarı: "+totalWaterPrice+"TL");
            Console.WriteLine("Kızartma Tutarı: "+totalFriesPrice+"TL");
            Console.WriteLine("Pizza Tutarı: "+totalPizzaPrice+"TL");
            Console.WriteLine("Lİmonata Tutarı: "+totalLemonadePrice+"TL");
            Console.WriteLine();
            int totalPrice = totalHamburgerPrice + totalCokePrice + totalWaterPrice + totalFriesPrice + totalPizzaPrice + totalLemonadePrice;
            Console.WriteLine("Toplan ödencek tutar"+totalPrice) ;

            #endregion
            
            Console.Read();

        }
    }
}



//Yazdırma Komutları