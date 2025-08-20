public class Program
{
    public static void Main(string[] args)
    {
        int numero1, numero2, soma;

        Console.WriteLine("Digite o primeiro numero int");
        numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo numero int");
        numero2 = int.Parse(Console.ReadLine());

        soma = numero1 + numero2;

        Console.WriteLine("o valor da soma é" + soma);

    }
}


