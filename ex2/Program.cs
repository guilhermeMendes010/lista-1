public class Program
{
    public static void Main(string[] args)
    {
        double n1, n2, n3, media;

        Console.Write("digite o primeiro número: ");
        n1 = double.Parse(Console.ReadLine());

        Console.Write("digite o segundo número:");
        n2 = double.Parse(Console.ReadLine());

        Console.Write("digite o teceiro número:");
        n3 = double.Parse(Console.ReadLine());

        media = (n1 + n2 + n3) / 3;

        Console.WriteLine("a média artimética é:" + media);
    }
}