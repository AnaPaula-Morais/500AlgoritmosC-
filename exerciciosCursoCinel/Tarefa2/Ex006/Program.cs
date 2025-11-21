namespace Ex006
{
    //Escreva um programa que mediante a entrada de umnúmero indique se este é par ou ímpar
    internal class Program
    {
        static void Main(string[] args)
        {
            //variáveis
            int num;

            //Entrada de dados
            Console.Write("Digite um número inteiro: ");
            num = Convert.ToInt32(Console.ReadLine());

            //Processamento e saida de dados
            if(num % 2 == 0)
            {
                Console.WriteLine($"O número {num} é par");
            }
            else
            {
                Console.WriteLine($"O número {num} é ímpar");
            }
        }
    }
}
