using System;

namespace YeniUygulama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintProjectSteps();
        }

        private static void PrintProjectSteps()
        {
            string[] steps =
            {
                "1) Flutter mobil istemci: Kullanıcı etkileşimi ve formlar",
                "2) ASP.NET Core Web API: İstekleri karşılama ve iş kuralları",
                "3) EF Core + SQL veritabanı: Verileri kalıcı saklama",
                "4) Kural tabanlı öneri algoritması: Kullanıcı verisine göre puanlama",
                "5) Admin paneli: İşletmeleri yönetme ve onaylama"
            };

            Console.WriteLine("Proje Yol Haritası (Özet):\n");

            for (int index = 0; index < steps.Length; index++)
            {
                Console.WriteLine($"Adım {index + 1}: {steps[index]}");
            }

            Console.WriteLine("\nBu adımları ilerledikçe detaylandıracağız.");
        }
    }
}
