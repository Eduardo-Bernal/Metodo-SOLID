namespace AbertoFechado;

class Program
{
    static void Main(string[] args)
    {
        Desconto D1 = new DescontoNatal();
        Desconto D2 = new DescontoBlackFriday();

        Console.WriteLine($"Natal: {D1.Calcular(1000):C}");
        Console.WriteLine($"Black Friday: {D2.Calcular(1000).ToString("C")}");
        Console.WriteLine($"Black Friday: {D2.Calcular(500)}");
    }
}
