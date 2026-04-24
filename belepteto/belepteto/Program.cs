using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Belepteto
{
    struct Rekord
    {
        public string Kod;
        public string Ido;
        public int Esemeny;
    }

    static int IdoPercben(string ido)
    {
        string[] reszek = ido.Split(':');
        return int.Parse(reszek[0]) * 60 + int.Parse(reszek[1]);
    }

    static void Main()
    {
        List<Rekord> rekordok = new List<Rekord>();

        foreach (string sor in File.ReadLines("bedat.txt"))
        {
            string[] reszek = sor.Trim().Split(' ');
            if (reszek.Length == 3)
            {
                rekordok.Add(new Rekord
                {
                    Kod = reszek[0],
                    Ido = reszek[1],
                    Esemeny = int.Parse(reszek[2])
                });
            }
        }

        Rekord elsobelepes = rekordok.First(r => r.Esemeny == 1);
        Rekord utolsokilepes = rekordok.Last(r => r.Esemeny == 2);

        Console.WriteLine("2. feladat");
        Console.WriteLine($"Az elso tanulo {elsobelepes.Ido}-kor lepett be a fokapun.");
        Console.WriteLine($"Az utolso tanulo {utolsokilepes.Ido}-kor lepett ki a fokapun.");
        Console.WriteLine();

        int kesoTol = IdoPercben("07:50");
        int kesoIg = IdoPercben("08:15");

        using (StreamWriter sw = new StreamWriter("kesok.txt"))
        {
            foreach (Rekord r in rekordok)
            {
                if (r.Esemeny == 1)
                {
                    int t = IdoPercben(r.Ido);
                    if (t > kesoTol && t <= kesoIg)
                        sw.WriteLine($"{r.Ido} {r.Kod}");
                }
            }
        }

        HashSet<string> menzasok = new HashSet<string>();
        foreach (Rekord r in rekordok)
            if (r.Esemeny == 3)
                menzasok.Add(r.Kod);

        Console.WriteLine("4. feladat");
        Console.WriteLine($"A menzan aznap {menzasok.Count} tanulo ebedelt.");
        Console.WriteLine();

        HashSet<string> konyvtarosok = new HashSet<string>();
        foreach (Rekord r in rekordok)
            if (r.Esemeny == 4)
                konyvtarosok.Add(r.Kod);

        Console.WriteLine("5. feladat");
        Console.WriteLine($"Aznap {konyvtarosok.Count} tanulo kolcsonzott a konyvtarban.");
        if (konyvtarosok.Count > menzasok.Count)
            Console.WriteLine("Tobben voltak, mint a menzan.");
        else
            Console.WriteLine("Nem voltak tobben, mint a menzan.");
        Console.WriteLine();
        int tSzunetKezd = IdoPercben("10:45");
        int tHatsoZarva = IdoPercben("10:50");
        int tSzunetVege = IdoPercben("11:00");

        List<string> erintett = new List<string>();

        for (int i = 0; i < rekordok.Count; i++)
        {
            Rekord r = rekordok[i];
            if (r.Esemeny != 1) continue;

            int t = IdoPercben(r.Ido);
            if (t < tHatsoZarva || t > tSzunetVege) continue;


            int utolsoKapu = -1;
            for (int j = 0; j < i; j++)
            {
                Rekord prev = rekordok[j];
                if (prev.Kod == r.Kod && (prev.Esemeny == 1 || prev.Esemeny == 2))
                    if (IdoPercben(prev.Ido) < tSzunetKezd)
                        utolsoKapu = prev.Esemeny;
            }
            if (utolsoKapu != 1) continue; 

            bool szabalyosKilepes = false;
            foreach (Rekord prev in rekordok)
            {
                if (prev.Kod == r.Kod && prev.Esemeny == 2)
                {
                    int pt = IdoPercben(prev.Ido);
                    if (pt >= tSzunetKezd && pt < t)
                    {
                        szabalyosKilepes = true;
                        break;
                    }
                }
            }
            if (szabalyosKilepes) continue;

            erintett.Add(r.Kod);
        }

        Console.WriteLine("6. feladat");
        Console.WriteLine("Az erintett tanulok:");
        Console.WriteLine(string.Join(" ", erintett));
        Console.WriteLine();

        Console.WriteLine("7. feladat");
        Console.Write("Egy tanulo azonositoja=");
        string azonosito = Console.ReadLine();

        List<int> belepesTidok = rekordok
            .Where(r => r.Kod == azonosito && r.Esemeny == 1)
            .Select(r => IdoPercben(r.Ido))
            .ToList();

        List<int> kilepesTidok = rekordok
            .Where(r => r.Kod == azonosito && r.Esemeny == 2)
            .Select(r => IdoPercben(r.Ido))
            .ToList();

        if (belepesTidok.Count == 0)
        {
            Console.WriteLine("Ilyen azonositoju tanulo aznap nem volt az iskolaban.");
        }
        else
        {
            int elsobeBe = belepesTidok.Min();
            int utolsoKi = kilepesTidok.Max();
            int kulonbseg = utolsoKi - elsobeBe;
            int ora = kulonbseg / 60;
            int perc = kulonbseg % 60;

            if (ora > 0 && perc > 0)
                Console.WriteLine($"A tanulo erkezese es tavozasa kozott {ora} ora {perc} perc telt el.");
            else if (ora > 0)
                Console.WriteLine($"A tanulo erkezese es tavozasa kozott {ora} ora telt el.");
            else
                Console.WriteLine($"A tanulo erkezese es tavozasa kozott {perc} perc telt el.");
        }
    }
}