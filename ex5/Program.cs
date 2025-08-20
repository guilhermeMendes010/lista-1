public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("digite o valor da hora trabalhada:");
        double valorHora = double.Parse(Console.ReadLine());

        Console.Write("digite o número de horas no mês:");
        double horas = double.Parse(Console.ReadLine());

        double salario = valorHora * horas;
        Console.WriteLine("salário do mes:" + salario);
    }
}

