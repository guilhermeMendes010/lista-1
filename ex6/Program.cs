public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("digite um número inteiro:");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("antecessor:" + (n - 1));
        Console.WriteLine("sucessor:" + (n + 1));
    }
}
