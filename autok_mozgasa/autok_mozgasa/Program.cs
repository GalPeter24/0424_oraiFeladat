using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AutokUtja
{
    class AutoAdat
    {
        public string Rendszam { get; set; }
        public int Ora { get; set; }
        public int Perc { get; set; }
        public int Sebesseg { get; set; }
       

        public AutoAdat(string sor)
        {
            string[] s = sor.Split('\t');
            Rendszam = s[0];
            Ora = int.Parse(s[1]);
            Perc = int.Parse(s[2]);
            Sebesseg = int.Parse(s[3]);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<AutoAdat> jeladasok = new List<AutoAdat>();
            using (StreamReader sr = new StreamReader("jeladas.txt"))
            {
                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine();
                    if (!string.IsNullOrWhiteSpace(sor))
                    {
                        jeladasok.Add(new AutoAdat(sor));
                    }
                }
            }
            Console.WriteLine("2. feladat:");
            AutoAdat utolsoJeladas = jeladasok[jeladasok.Count - 1];
            Console.WriteLine($"Az utolsó jeladás időpontja: {utolsoJeladas.Ora}:{utolsoJeladas.Perc}, a jármű rendszáma {utolsoJeladas.Rendszam}");

            Console.WriteLine("3. feladat:");
            AutoAdat elsoJeladas = jeladasok[0];
            Console.WriteLine("Az első jármű: "+elsoJeladas.Rendszam);
            Console.Write("Jeladasi idopontok: ");
            foreach (var j in jeladasok)
            {
                if (j.Rendszam == elsoJeladas.Rendszam)
                {
                    Console.Write($"{j.Ora}:{j.Perc} ");
                }
            }
            Console.WriteLine();
            Console.WriteLine("4. feladat:");


            Console.Write("Kérem, adja meg az órát: ");
            int beOra = int.Parse(Console.ReadLine());
            Console.Write("Kérem, adja meg a percet: ");
            int bePerc = int.Parse(Console.ReadLine());

            int darab = 0;
            foreach (var j in jeladasok)
            {
                if (j.Ora == beOra && j.Perc == bePerc)
                {
                    darab++;
                }
            }
            Console.WriteLine("A jeladások száma: "+darab);

            Console.WriteLine("5. feladat");
            int maxSebesseg = 0;
            foreach (var j in jeladasok)
            {
                if (j.Sebesseg > maxSebesseg)
                {
                    maxSebesseg = j.Sebesseg;
                }
            }

            // 2. Kigyűjtjük az összes olyan objektumot, aminek ennyi a sebessége
            List<AutoAdat> leggyorsabbak = new List<AutoAdat>();
            foreach (var j in jeladasok)
            {
                if (j.Sebesseg == maxSebesseg)
                {
                    leggyorsabbak.Add(j);
                }
            }
            Console.WriteLine($"A legnagyobb sebesség: {maxSebesseg} km/h");
            Console.Write("A járművek: ");
            foreach (var auto in leggyorsabbak)
            {
                Console.Write(auto.Rendszam + " ");
            }
            Console.WriteLine();

            Console.WriteLine("6. feladat");
            Console.Write("Kérem a rendszámot: ");
            string keresett = Console.ReadLine();

   
            List<AutoAdat> autoAdatai = new List<AutoAdat>();
            foreach (var j in jeladasok)
            {
                if (j.Rendszam == keresett)
                {
                    autoAdatai.Add(j);
                }
            }

         
            if (autoAdatai.Count == 0)
            {
                Console.WriteLine("Nincs ilyen rendszámú jármű az adatok között.");
            }
            else
            {
                double osszesTavolsag = 0.0;

              
                Console.WriteLine($"{autoAdatai[0].Ora}:{autoAdatai[0].Perc:D2} 0,0 km");

            
                for (int i = 0; i < autoAdatai.Count - 1; i++)
                {
                    int t1 = autoAdatai[i].Ora * 60 + autoAdatai[i].Perc;
                    int t2 = autoAdatai[i + 1].Ora * 60 + autoAdatai[i + 1].Perc;
                    int eltertPerc = t2 - t1;

                   
                    double szakaszTavolsag = autoAdatai[i].Sebesseg * (eltertPerc / 60.0);

                    osszesTavolsag += szakaszTavolsag;

                    Console.WriteLine($"{autoAdatai[i + 1].Ora}:{autoAdatai[i + 1].Perc:D2} {osszesTavolsag:F1} km");
                }
            }

            Console.WriteLine("7. feladat");

          
            List<string> rendszamok = new List<string>();
            foreach (var j in jeladasok)
            {
                if (!rendszamok.Contains(j.Rendszam))
                {
                    rendszamok.Add(j.Rendszam);
                }
            }


            using (StreamWriter sw = new StreamWriter("ido.txt"))
            {
                foreach (string rsz in rendszamok)
                {
                    AutoAdat elso = null;
                    AutoAdat utolso = null;


                    foreach (var j in jeladasok)
                    {
                        if (j.Rendszam == rsz)
                        {
                            if (elso == null)
                            {
                                elso = j;
                            }
                            utolso = j;
                        }
                    }
                    sw.WriteLine($"{rsz} {elso.Ora} {elso.Perc} {utolso.Ora} {utolso.Perc}");
                }
            }
        }
    }
}