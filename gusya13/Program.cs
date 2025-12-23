using System;

internal class Program
{
    private static void Main()
    {
        Passport p1 = new Passport("1234", "RU");
        Passport p2 = new Passport("5678", "RU");

        Console.WriteLine(p1 == p2);
    }
}

internal class Passport
{
    private string v1;
    private string v2;

    public Passport(string v1, string v2)
    {
        this.v1 = v1;
        this.v2 = v2;
    }
}
