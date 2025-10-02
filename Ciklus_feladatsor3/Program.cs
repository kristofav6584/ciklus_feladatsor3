List<int> lista = new List<int>();
Random rnd = new Random();
for (int i = 0; i < 50; i++)
{
    lista.Add(rnd.Next(1, 101));
}
foreach (var i in lista)
{
    Console.Write(i + " ");
}
Console.WriteLine(" ");
int osszeg = 0;
foreach (var i in lista)
{
    osszeg += i;
}
Console.WriteLine("A számok összege: " + osszeg);
double atlag = osszeg / lista.Count;
Console.WriteLine("A számok átlaga: " + atlag);
int legkisebb = lista[0];
int max = lista[0];
foreach (var i in lista)
{
    if (i < legkisebb)
    {
        legkisebb = i;
    }
    if (i > max)
    {
        max = i;
    }
}
Console.WriteLine("A legkisebb szám: " + legkisebb);
Console.WriteLine("A legnagyobb szám: " + max);
bool otnelkisebb = false;
foreach (var i in lista)
{
    if (i < 5)
    {
        otnelkisebb = true;
        break;
    }
}
if (otnelkisebb)
{
    Console.WriteLine("Van 5-nél kisebb szám a listában.");
}
else
{
    Console.WriteLine("Nincs 5-nél kisebb szám a listában.");
}
int db = 0;
Console.Write("A 90-nél nagyobb számok: ");
foreach (var i in lista)
{
    if (i > 90)
    {
        db++;
        Console.Write(i + " ");
    }
}