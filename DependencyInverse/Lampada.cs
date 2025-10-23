namespace DependencyInverse
{
    public class Lampada : IDispositivo
    {
        public void Ligar() => Console.WriteLine("Lampada Ligada");
    }
}