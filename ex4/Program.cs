public class program
{
    public static void Main(string[] args)
    {
        Console.Write("digite a base do retângulo:");
        double b = double.Parse(Console.ReadLine());

        Console.Write("digite a altura do retâgula: ");
        double h = double.Parse(Console.ReadLine());

        double area = b * h;
        Console.WriteLine("Area do retâgula: " + area);
    }
}  
