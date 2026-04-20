using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Autok_konzolos_4_20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Auto> autok = new List<Auto>();
            string[] sorok = File.ReadAllLines("autok.csv");
            for (int i = 1; i < sorok.Length; i++)
            {
                string[] adatok = sorok[i].Split(';');
                Auto auto = new Auto(
                    int.Parse(adatok[0]),
                    adatok[1],
                    adatok[2],
                    int.Parse(adatok[3]),
                    adatok[4],
                    int.Parse(adatok[5]),
                    int.Parse(adatok[6])
                );
                autok.Add(auto);
            }
            Console.WriteLine($"5. feladat: {autok.Count} autó van a listában.");
            // 6. feladat: átlagosan eladott autók száma
            double atlagEladottDarabszam = autok.Average(a => a.EladottDarabszam);
            Console.WriteLine($"6. feladat: Átlagosan eladott autók száma: {atlagEladottDarabszam:F2}");
            // 7. feladat: az elmúlt 5 évben gyártott autók listája márka szerint
            int aktualisEv = DateTime.Now.Year;
            var elmúlt5EvAutok = autok.Where(a => a.GyartasiEv >= aktualisEv - 5)
                                      .GroupBy(a => a.Marka)
                                      .Select(g => new { Marka = g.Key, Autok = g.ToList() });
            Console.WriteLine("7. feladat: Az elmúlt 5 évben gyártott autók márka szerint:");
            foreach (var marka in elmúlt5EvAutok)
            {
                Console.WriteLine($"   {marka.Marka}:");
                foreach (var auto in marka.Autok)
                {
                    Console.WriteLine($"      {auto.Modell} ({auto.GyartasiEv}) - Eladott darabszám: {auto.EladottDarabszam}");
                }
            }
            // 8. feladat: legsikeresebb autók márkák listája a eladott darabszám alapján
            var legsikeresebbMarkak = autok
                .GroupBy(a => a.Marka)
                .Select(g => new { Marka = g.Key, OsszesEladottDarabszam = g.Sum(a => a.EladottDarabszam) })
                .OrderByDescending(m => m.OsszesEladottDarabszam)
                .Take(15);
            Console.WriteLine("8. feladat: Legsikeresebb autók márkák:");
            foreach (var marka in legsikeresebbMarkak)
            {
                Console.WriteLine($"   {marka.Marka} - {marka.OsszesEladottDarabszam} eladott darab");

            }
    }
}
}
