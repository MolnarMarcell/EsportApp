
using EsportApp;


List<Jatekos> jatekosok = new List<Jatekos>();

var beolvas = File.ReadAllLines("jatekosok.txt").Skip(1);

foreach (var sor in beolvas)
{
    string[] data = sor.Split('|');
    Jatekos j = new Jatekos(data[0], data[1], data[2], data[3], int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6]));
    jatekosok.Add(j);
}

Console.WriteLine($"Beolvasott jatekosok szama: {jatekosok.Count} fo");

Console.WriteLine("\n1. Szures es egyedi ertekek:");

int aktivPont = jatekosok.Where(j => j.Aktiv && j.Pontszam >= 2500).Count();
Console.WriteLine($"Aktiv, legalabb 2500 pontos jatekosok: {aktivPont} fo");

var egyedijatek = jatekosok.Select(j => j.Jatek).Distinct().ToList();
Console.WriteLine("Versenyben szereplo jatekok: " + string.Join(", ", egyedijatek));

Console.WriteLine("\n2. Top 3 ranglista:");

var top3 = jatekosok.OrderByDescending(j => j.Pontszam).Take(3);

foreach (var j in top3)
{
    Console.WriteLine(j);
}

Console.WriteLine("\n3. Aggregacios statisztikak:");

Console.WriteLine("Osszes gyozelem: " + jatekosok.Sum(j => j.Gyozelmek));
Console.WriteLine("Atlagos pontszam: " + jatekosok.Average(j => j.Pontszam).ToString("F1"));
Console.WriteLine("Legmagasabb pontszam: " + jatekosok.Max(j => j.Pontszam));
Console.WriteLine("Legalacsonyabb pontszam: " + jatekosok.Min(j => j.Pontszam));

