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