using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Danigyak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.feladat
            /*            1) Átfogó számítás(pitagorasz)
            Kérje be egy derékszögű háromszög két befogójának hosszát, majd számítsa ki az átfogó
            hosszát! Az eredményt írassa ki két tizedesre kerekítve!
            átfogó =√(befogó1 2 + befogó2 2 )*/
            /*
                        Console.WriteLine("Add meg az első befogót: ");
                        double elso = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Add meg a második számot: ");
                        double masodik = Convert.ToDouble(Console.ReadLine());

                        double atfogo = Math.Sqrt((masodik * masodik) + (elso * elso));

                        Console.WriteLine("Az átfogó hossza: {0:F2}",atfogo);*/

            //2.feladat

            /*            2) Fogyasztás(fogyasztas)
            Kérje be egy autó fogyasztását(tört szám lehet, literben 100 km - re értendő), az út hosszát
            (km - ben, egész szám lehet) és az üzemanyagárát(Ft - ban két tizedes hosszú lehet –
            feltételezzük, hogy a felhasználó helyesen viszi be az adatot!).Számolja ki, hogy hány liter
            lesz az autó fogyasztása az út során, és mennyibe kerül. Az eredményeket írassa ki, a
            fogyasztást egy tizedesre, az árat egészre kerekítve!*/

            /*
                        Console.WriteLine("Add meg az autó fogyasztását 100km-re: ");
                        double fogyasztas = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Add meg az út hosszát: ");
                        int hossz = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Add meg a üzemanyagárat: ");
                        double uzemanyag = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Az autó fogyasztása literben: {0:F1}",(fogyasztas/100)*hossz);

                        Console.WriteLine("És ez {0:F0} Ft kerül",(fogyasztas/100)*hossz*uzemanyag);*/

            //3.feladat
            /*            3) Hiányzások
            Programod kérje be egy tanuló igazolatlan óráinak számát(egész szám), és az alábbi táblázat alapján tájékoztassa a felhasználót, hogy mi a teendője az iskolának!(használj elágazást!)

            0 óra   "Nincs teendő!"
            1 óra   "Hivatalos levél a szülőnek!"
            10 és 30 óra között "Hivatalos levél a szülőnek és a Kormányhivatalnak!"
            30 óra felett   "Tanulói jogviszonya megszűnik!"
            */

            /*            Console.Write("Add meg a tanuló igazolatlan óráinak a számát: ");
                        int hianyzas = Convert.ToInt32(Console.ReadLine());

                        if (hianyzas < 1)
                        {
                            Console.WriteLine("Nincs teendő!");
                        }
                        else if (hianyzas < 2 && hianyzas > 0)
                        {
                            Console.WriteLine("Hivatalos levél a szülőnek!");
                        }
                        else if (hianyzas < 30 && hianyzas > 10)
                        {
                            Console.WriteLine("Hivatalos levélk a szülőnek és a Kormányhivatalnak!");
                        }
                        else if (hianyzas > 30)
                        {
                            Console.WriteLine("Tanuló jogviszonya megszünik!");
                        }
                        else {
                            Console.WriteLine("1-10 óra között nem kapsz semmit xd!");
                        }
            */
            //4.feladat
            /*
                        Kérjük be egy nap sorszámát(1 - 7), a program írja ki szövegesen, hogy milyen nap(hétfő, kedd,..)*/
            /*
                        Console.Write("Add meg a nap sorszámát: ");
                        int nap = Convert.ToInt32(Console.ReadLine());

                        switch (nap)
                        {
                            case 1:
                                {
                                    Console.WriteLine("Hétfő");
                                    break;
                                }
                                case 2: {
                                    Console.WriteLine("Kedd");
                                    break;
                                }
                                case 3: {
                                    Console.WriteLine("Szerda");
                                    break;
                                }
                                case 4: {
                                    Console.WriteLine("Csütörtök");
                                    break;
                                }
                                case 5: {
                                    Console.WriteLine("Pének");
                                    break;
                                }
                                case 6: {
                                    Console.WriteLine("Szombat");
                                    break;
                                }
                                case 7: {
                                    Console.WriteLine("Vasárnap");
                                    break;
                                }
                        }
            */
            /*
                        5) Koordináta - rendszer
            Kérjünk be egy tetszőleges pontot a koordinátáival, határozzuk meg, hogy melyik sík negyedben
            van!(1.síknegyed: +,+; 2.síknegyed: -,+; 3.síknegyed: -,-; 4.síknegyed: +,-; origo: 0,0)*/
            /*
                        Console.Write("Adj meg egy tetszőleges pontot a kordinátarendszerben: ");
                        string kordinata = Console.ReadLine();

                        string[] t = kordinata.Split(',');
                        char x = t[0][0];
                        char y = t[1][0];

                        if (x == '+' && y == '+')
                        {
                            Console.WriteLine("1.síktengely");
                        }
                        else if (x == '-' && y == '+')
                        {
                            Console.WriteLine("2.síktengely");
                        }
                        else if (x == '-' && y == '-')
                        {
                            Console.WriteLine("3.síktengely");
                        }
                        else if (x == '+' && y == '-')
                        {
                            Console.WriteLine("4.síknegyed");
                        }
                        else if (x == '0' && y == '0')
                        {
                            Console.WriteLine("Origó");
                        }*/

            /*            6) Párosok belovasása(parosbeolvasas)
            Írj egy programot, amely a felhasználótól páros számot kér be.Amennyiben a megadott szám
            páratlan, újra és újra megtörténik az adatbekérés mindaddig, amíg végül páros számot nem
            ad meg a felhasználó. A végén írja ki a felhasználó által megadott páros számot!*/
            /*
                        Console.WriteLine("Adjon meg egy páros számot: ");
                        int szam = Convert.ToInt32(Console.ReadLine());


                        while (szam % 2 != 0)
                        {
                            Console.WriteLine("Adjon meg egy páros számot: ");
                            szam = Convert.ToInt32(Console.ReadLine());
                            if (szam % 2 == 0) {
                                Console.WriteLine("Az ön által megadott szám: {0}",szam);
                            }
                        }
            */
            /*
                        7) Változó véletlen emelése(valtozo_emeles)
            Egy változó értékét növeljük véletlenszerűen 1 - gyel, 2 - vel vagy 3 - mal, amíg a változó értéke kisebb,
            mint 50.Minden lépésben írjuk ki a változó értékét, a kezdőértéke 0 legyen.*/
            /*
                        Console.Write("Adj meg egy változót: ");
                        int ertek = Convert.ToInt32(Console.ReadLine());
                        Random vsz = new Random();

                        do {
                            Console.Write("{0} ",ertek);
                            ertek += vsz.Next(1,4);
                        } while (ertek!=50);*/


            /*            8) Ellenőrzött adatbevitel(adatbevitel)
            Készíts egy statikus listát, mely egész számok tárolására alkalmas.
            a.Kérd be a felhasználótól az egész számokat, mely számokat addig adja a listához,
            amíg az „x”-t nem adja meg!
            b.Hatáozd meg és írasd ki a legnagyobb elem helyét és értékét!*/
            /*
                        List<int> szamok = new List<int>();
                        string beker = "";

                        do
                        {
                            Console.Write("Ad meg a számokat: ");
                            beker = Convert.ToString(Console.ReadLine());
                            if (int.TryParse(beker, out int szam))
                            {
                                szamok.Add(szam);
                            }
                            else if (beker != "X" && beker != "x") {
                                Console.WriteLine("Ez nem egy szám!");
                            }

                        } while (beker != "X" && beker != "x");


                        int max = 0;
                        for (int i = 0; i < szamok.Count; i++) {
                            if (szamok[i] > szamok[max]) {
                                max = i;
                            }
                        }

                        Console.WriteLine("A legnagyobb szám a listában: {0} és a helye: {1}", szamok[max],max+1);*/

            /*            9) Készítsünk egy programot, amely bekéri a felhasználótól, hogy hány elemű tört típusú(egy
            tizedes) tömböt szeretne létrehozni, és milyen egész számok közé essenek az értékek!
            a) Hozzuk létre a tömböt!
            b) Írassuk ki a tömb elemeit!
            c) Írassuk ki, hogy van - e 15 - nél kisebb elem a tömbben, illetve hanyadik helyen található(az
            első)!
            d) Válogassuk ki a 20 - nál nagyobb értékű elemeket, majd írassuk ki!
            e) Egyszerű cserés rendezéssel rendezzük növekvő sorrendbe a tömb elemeit, majd írasd ki!
            */


/*
            double[] tortek = new double[] { 55.11, 1.22, 3.22, 66.79, 4.56, 7.77, 17.11 };

            int min = 0;
            for (int i = 0; i < tortek.Length; i++) {
                Console.WriteLine($"{tortek[i]}");

                if (tortek[i] < tortek[min] && tortek[i] < 15) {
                    min = i;
                }
                if (tortek[i] > 20) {
                    Console.WriteLine("(20).nagyobb: {0}", tortek[i]);
                }
            }
            if (tortek[min] < 15)
            {
                Console.WriteLine("Van 15-nél kisseb szám az a: {0} és a helye: {1}", tortek[min], min);
            }
*/
            //Hibás

            /*
                        double j2 = 0;

                        for (int i = 0; i < tortek.Length; i++) {
                            for (int j = 1; j < tortek.Length; j++) {
                                if (tortek[i] > tortek[j]) {
                                    j2 = tortek[i];
                                    tortek[i] = tortek[j];
                                    tortek[j]=j2;
                                }
                            }
                        }

                        for (int i = 0; i < tortek.Length; i++) {
                            Console.Write("{0} ", tortek[i]);
                        }*/


            /*            double j2 = 0;

                        for (int i = 0; i < tortek.Length; i++)
                        {
                            for (int j = tortek.Length-1; j >= 0; j--)
                            {
                                if (tortek[i] > tortek[j])
                                {
                                    j2 = tortek[i];
                                    tortek[i] = tortek[j];
                                    tortek[j] = j2;
                                }
                            }
                        }

                        for (int i = 0; i < tortek.Length; i++)
                        {
                            Console.Write("{0} ", tortek[i]);
                        }*/

/*            double j2 = 0;

            for (int i = 0; i < tortek.Length - 1; i++)
            {
                for (int j = 0; j < tortek.Length - 1 - i; j++)
                {
                    if (tortek[j] > tortek[j + 1])
                    {
                        // csere
                        j2 = tortek[j];
                        tortek[j] = tortek[j + 1];
                        tortek[j + 1] = j2;
                    }
                }
            }


            for (int i = 0; i < tortek.Length; i++) {
                Console.Write("{0} ", tortek[i]);
            }


            //Egy hasonló buborékos rendezés
            int[] t = new int[] { 5, 4, 9, 3, 7 };
            int n = t.Length;
            //Kiíratás rendezés előtt
            for (int i = 0; i < n; i++) { 
            Console.Write("{0} ", t[i]); 
            }

            Console.WriteLine();
            //Buborék rendezés
            for (int i = n - 1; i > 0; i--)
            {
                for (int j = 0; j < i; j++)
                {
                    if (t[j] > t[j + 1])
                    {
                        int tmp = t[j + 1];
                        t[j + 1] = t[j];
                        t[j] = tmp;
                    }
                }
            }*/


            Random vsz = new Random();

            int rand = vsz.Next(1, 11);

            Console.WriteLine("A random szám: {0}",rand);

            int szam = rand >= 3 && rand <= 5 ? 100 : 50;

            Console.WriteLine("100 ha igaz 50 ha hamis: {0}",szam);


            Console.ReadKey();
        }
    }
}
