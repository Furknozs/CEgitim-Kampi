using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Değişkenler

            //double number = 4.56;
            //Console.WriteLine(number);

            //double applePrice, orangePrice,strawberryPrice, potatoPrice, tomatoPrice ;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 45;
            //potatoPrice = 9.74;
            //tomatoPrice = 6.88;

            //Console.WriteLine("----Elma birim fiyatı: " + applePrice);
            //Console.WriteLine("----Portakal birim fiyatı: " + orangePrice);
            //Console.WriteLine("----Çilek birim fiyatı: " + strawberryPrice);
            //Console.WriteLine("----Patates birim fiyatı: " + potatoPrice);
            //Console.WriteLine("----Domates birim fiyatı: " + tomatoPrice);

            //Console.WriteLine("");
            //Console.WriteLine("");

            //double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram ;
            //appleGram = 1.245;
            //orangeGram = 2.650;
            //strawberryGram = 0.750;
            //potatoGram = 4.859;
            //tomatoGram = 3.745;


            //double appleTotalPrice = appleGram * applePrice;
            //double orangeTotalPrice = orangeGram * applePrice;
            //double strawberryTotalPrice = strawberryGram * applePrice;
            //double potatoTotalPrice = potatoGram * applePrice;
            //double tomatoTotalPrice = tomatoGram * applePrice;

            //Console.WriteLine("Alınan Ürün: ELma-"+"Birim Fiyatı:"+applePrice +" -Grmaj:"+appleGram+" -Toplam Tutar:"+appleTotalPrice);
            //Console.WriteLine("Alınan Ürün: Portakal-"+"Birim Fiyatı:"+orangePrice + "-Grmaj:"+orangeGram+" -Toplam Tutar:"+orangeTotalPrice);
            //Console.WriteLine("Alınan Ürün: Çilek-"+"Birim Fiyatı:"+strawberryPrice +" -Grmaj:"+strawberryGram+" -Toplam Tutar:"+strawberryTotalPrice);
            //Console.WriteLine("Alınan Ürün: Patates-"+"Birim Fiyatı:"+potatoPrice +" -Grmaj:"+potatoGram+" -Toplam Tutar:"+potatoTotalPrice);
            //Console.WriteLine("Alınan Ürün: Domates-"+"Birim Fiyatı:"+tomatoPrice +" -Grmaj:"+tomatoGram+" -Toplam Tutar:"+tomatoTotalPrice);

            //double totalShoppingPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;
            //Console.WriteLine("");
            //Console.WriteLine("");
            //Console.WriteLine("");
            //Console.WriteLine("Alışverişin tutar "+totalShoppingPrice+"TL");





            #endregion

            #region Char değişkenler
            //ABCDEF
            //Char değişkenler tek tırnak ile tanımlanır

            //char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);



            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler
            //Console.WriteLine("Hava Yolları Yolcu Bilgisi");
            //Console.WriteLine("");

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;
            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("Yolcu İlçe: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Yolcu Şehir: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("Yolcu Yaşı: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Yolcu TC NO: ");
            //passengerIdentityNumber = Console.ReadLine();

            //Console.WriteLine("");
            //Console.WriteLine("-------------");
            //Console.WriteLine("Yolcu TC No: "+passengerIdentityNumber+" Yolcu: "+passengerName+" "+passengerSurname+" "+passengerDistrict+"/"+passengerCity+" "+passengerAge );



            #endregion

            #region Klavyeden Tam Sayı Girişleri Ve Dönüşümler
            //int shousPrice, computerPrice, chairParice, tvPrice;
            //shousPrice = 1000;
            //computerPrice = 20000;
            //chairParice = 5000;
            //tvPrice = 12000;

            //int shousCount, computerCount, chairCount, tvCount;

            //Console.Write("ayakkabı adeti: ");
            //shousCount = int.Parse(Console.ReadLine());
            //Console.Write("PC adeti: ");
            //computerCount = int.Parse(Console.ReadLine());
            //Console.Write("sandalye adeti: ");
            //chairCount = int.Parse(Console.ReadLine());
            //Console.Write("TV adeti: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = shousCount*shousPrice+ computerCount*computerPrice+ chairCount*chairParice+ tvCount*tvPrice;
            //Console.WriteLine("");
            //Console.WriteLine("Toplam ödeme:"+totalPrice );



            #endregion


            #region Klavyeden ondalıklı saı işlemleri
            //double exam1, exam2, exam3, result;

            //Console.Write("1.sınav: ");
            //exam1 = double.Parse(Console.ReadLine());
            //Console.Write("2.sınav: ");
            //exam2 = double.Parse(Console.ReadLine());
            //Console.Write("3.sınav: ");
            //exam3 = double.Parse(Console.ReadLine());

            //Console.WriteLine("sınav ortalamınız: " + (exam1 + exam2 + exam3) / 3);
            #endregion


            #region Klavyeden Karakter Girişileri

            //char gender;
            //Console.WriteLine("Kütfen cinsyetini girniz:");
            //gender = char.Parse(Console.ReadLine());
            //Console.WriteLine(gender);
            #endregion
            Console.Read();
        }
    }
}
