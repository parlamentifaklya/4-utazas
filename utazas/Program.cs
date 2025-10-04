using System;
using System.Collections.Generic;
using System.Linq;

class Utazas
{
    private int _tavolsag;
    private int _repjegyAr;

    public Utazas(int tavolsag, int repjegyAr)
    {
        _tavolsag = tavolsag;
        _repjegyAr = repjegyAr;
    }

    public int Tavolsag { get { return _tavolsag; } }
    public int RepjegyAr { get { return _repjegyAr; } }
}

class Program
{
    public static void Main(string[] args)
    {

        int utazasSzam;
        int.TryParse(Console.ReadLine(), out utazasSzam);
        var utazasok = Enumerable.Range(1, utazasSzam).Select(index =>
        {
            var line = Console.ReadLine();
            var parts = line.Split(' ');
            if (parts.Length == 2 && int.TryParse(parts[0], out int tavolsag) && int.TryParse(parts[1], out int repjegyAr))
            {
                return new { Index = index, Utazas = new Utazas(tavolsag, repjegyAr) };
            }
            else
            {
                throw new ArgumentException("Invalid input format");
            }
        }).ToDictionary(x => x.Index, x => x.Utazas);

        //1 feladat
        Console.WriteLine($"{utazasok.OrderByDescending(x => x.Value.Tavolsag).ThenBy(x => x.Key).First().Key}");

        //2 feladat
        Console.WriteLine($"{utazasok.Where(x => x.Value.Tavolsag < 1000).Select(x => x.Value.RepjegyAr).DefaultIfEmpty(-1).Max()}");

        //3 feladat
        Console.WriteLine($"{utazasok.GroupBy(x => x.Value.RepjegyAr).Where(x => x.Count() == 1).Count()}");

        //4 feladat
        List<int> Dragak(Dictionary<int, Utazas> input) => input.Where(x => x.Value.RepjegyAr / x.Value.Tavolsag > 100).OrderBy(x => x.Key).Select(x => x.Key).ToList();
        Console.WriteLine(string.Join(" ", Dragak(utazasok).Count, string.Join(" ", Dragak(utazasok))));
    }
}