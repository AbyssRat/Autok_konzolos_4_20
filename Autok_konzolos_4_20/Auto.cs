using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autok_konzolos_4_20
{
    internal class Auto
    {
        public Auto(int sorszam, string marka, string modell, int gyartasiEv, string szin, int eladottDarabszam, int atlagosEladasiAr)
        {
            Sorszam = sorszam;
            Marka = marka;
            Modell = modell;
            GyartasiEv = gyartasiEv;
            Szin = szin;
            EladottDarabszam = eladottDarabszam;
            AtlagosEladasiAr = atlagosEladasiAr;
        }

        //Sorszám;Márka;Modell;Gyártási év;Szín;Eladott darabszám;Átlagos eladási ár;

        public int Sorszam { get; set; }
        public string Marka { get; set; }
        public string Modell { get; set; }
        public int GyartasiEv { get; set; }
        public string Szin { get; set; }
        public int EladottDarabszam { get; set; }
        public int AtlagosEladasiAr { get; set; }

    }
}
