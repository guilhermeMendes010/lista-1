public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("digite um número:");
        double n = double.Parse(Console.ReadLine());

        Console.WriteLine("dobro:" + (n * 2));
        Console.WriteLine("triplo:" + (n * 3));
        Console.WriteLine("raiz quadrada: " + Math.Sqrt(n));
    }
}


