using Orszagok.Model;

namespace Orszagok
{
    internal class Program
    {
        private static List<List<string>> adatok = new List<List<string>>();
        private static List<Orszag> orszagokListaja = new List<Orszag>();
        private static FileReadDLLL.ReadFromFile reader = new FileReadDLLL.ReadFromFile();
        private static int valasztottOrszagTerulete = 0;
        private static FileReadDLLL.WriteToFile writer = new FileReadDLLL.WriteToFile();

        static void Main(string[] args)
        {
            Fajlbeolvasas("orszagok.csv", 8, ';', true);
            Adatbetoltes(adatok);
            Console.WriteLine($"Összesen {orszagokListaja.Count} ország van a bolygón.");
            LineSplitter();
            Magyarorszag(orszagokListaja);
            OrszagTerulete("INDIA", ref valasztottOrszagTerulete, orszagokListaja);
            NagyobbOrszagok(orszagokListaja);
            OsszesOrszagTerulete(orszagokListaja);
            EuropaiOrszagok(orszagokListaja);
            DollarEsAmerika(orszagokListaja);
            FajlbaIras();

        }

        private static void FajlbaIras()
        {
            List<string> writeList = new List<string>();
            foreach (var item in orszagokListaja)
            {
                if (item.OrszagNev.Substring(0, 1).ToLower() == "a")
                {
                    writeList.Add($"{item.OrszagNev};{item.OrszagFovaros}");
                }
            }

            try
            {
                writer.FileWrite("testfile.txt", writeList);
                Console.WriteLine("Fájl írása sikeres!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private static void DollarEsAmerika(List<Orszag> orszagokListaja)
        {
            int dollarEsAmerikaDB = 0;
            foreach (var orszag in orszagokListaja)
            {
                if (orszag.OrszagFoldrajziHely.ToLower().Contains("amerika") && orszag.OrszagPenznem.ToLower().Contains("dollár"))
                {
                    dollarEsAmerikaDB++;
                    Console.WriteLine($"{orszag.OrszagNev} ({orszag.OrszagFoldrajziHely} + {orszag.OrszagPenznem})");
                }
            }
            Console.WriteLine($"{dollarEsAmerikaDB} ilyen ország van!");
            LineSplitter();
        }

        private static void EuropaiOrszagok(List<Orszag> orszagokListaja)
        {
            int euDB = 0;
            foreach (var orszag in orszagokListaja)
            {
                if (orszag.OrszagFoldrajziHely.ToLower().Contains("európa"))
                {
                    euDB++;
                    Console.WriteLine($"{orszag.OrszagNev} ({orszag.OrszagFoldrajziHely})");
                }
            }
            Console.WriteLine($"{euDB} európai ország van!");
            LineSplitter();
        }

        private static void OsszesOrszagTerulete(List<Orszag> orszagokListaja)
        {
            int sumTer = 0;
            foreach (var orszag in orszagokListaja)
            {
                sumTer += orszag.Terulet;
            }
            Console.WriteLine($"Az összes ország területe: {sumTer.ToString("N0")}");

            //var sumTerulet = orszagokListaja.Sum(t => t.Terulet);
            //Console.WriteLine(sumTerulet);
            LineSplitter();
        }

        private static void NagyobbOrszagok(List<Orszag> orszagokListaja)
        {
            Console.WriteLine("Országok melynek nagyobb a területe mint a választott országé: ");
            foreach (var orszag in orszagokListaja)
            {
                if (orszag.Terulet > valasztottOrszagTerulete)
                {
                    Console.WriteLine(orszag.OrszagNev);
                }
            }

            //orszagokListaja // 1. kiindulási pont, teljes lista
            //    .Where(orszag => orszag.Terulet > valasztottOrszagTerulete) // szűrünk, csak a nagyobb területű országok maradnak
            //    .ToList()  // "anyagosítás" ténylegesen lefut a lekérdezés, bekerül a memóriába! 
            //    .ForEach(orszag => Console.WriteLine(orszag.OrszagNev)); //kiírja minden névre, 
            // // where szűr, select alakít, tolist futtat, foreach kiir

            LineSplitter();
        }

        private static void OrszagTerulete(string v, ref int valasztottOrszagTerulete, List<Orszag> orszagokListaja)
        {
            foreach (var orszag in orszagokListaja)
            {
                if (orszag.OrszagNev == v)
                {
                    valasztottOrszagTerulete = orszag.Terulet;
                }
            }

            //var x = orszagokListaja   // kiindulási lista 
            //.Where(t => t.OrszagNev == v)  //szűrés név alapján ami egy stringből jön
            //.Select(o => o.Terulet)   // transzofrmálás, csak terület adat
            //.FirstOrDefault();   //első találat adja vissza, különben lehet több és akkor IEnumerable az eredmény, int lesz a kimenet
            //valasztottOrszagTerulete = x;
            //// szűr, átalakít, visszaad

        }

        private static void Magyarorszag(List<Orszag> orszagokListaja)
        {
            foreach (var orszag in orszagokListaja)
            {
                if (orszag.OrszagNev == "MAGYARORSZÁG")
                {
                    Console.WriteLine(orszag.ToString());
                }
            }

            //LINQ-val: 
            //Orszag magyar = orszagokListaja.FirstOrDefault(x => x.OrszagNev == "MAGYARORSZÁG");
            //Console.WriteLine(magyar.ToString());


            LineSplitter();
        }

        private static void LineSplitter()
        {
            Console.WriteLine("------------------------------");
        }

        private static void Adatbetoltes(List<List<string>> adatok)
        {
            foreach (var orszag in adatok)   // Ezt most "objektum inicializációval" írjuk fel. Ebben az esetben nem kell a paraméteres konstruktor sem,
                                             // és az üres konstruktor sem. 
            {
                var o = new Orszag
                {
                    OrszagNev = orszag[0],
                    OrszagAllamforma = orszag[1],
                    OrszagFovaros = orszag[2],
                    Lakossag = Convert.ToInt32(orszag[3]),
                    OrszagPenznem = orszag[4],
                    Terulet = Convert.ToInt32(orszag[5]),
                    OrszagAutojel = orszag[6],
                    OrszagFoldrajziHely = orszag[7]
                };

                orszagokListaja.Add(o);
            }
        }

        private static void Fajlbeolvasas(string v1, int v2, char v3, bool v4)
        {
            adatok = reader.FileRead(v1, v2, v3, v4);
        }
    }
}
