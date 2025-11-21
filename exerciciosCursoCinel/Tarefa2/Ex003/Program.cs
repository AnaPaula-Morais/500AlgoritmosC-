namespace Ex003
{
    //Escreva um programa que peça dois núemros ao utilizador e diga qual é o maior.
    internal class Program
    {
        static void Main(string[] args)
        {
            //variáveis
            int num1, num2;

            //Entrada de dados
            Console.Write("Digite um número inteiro: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite outro número inteiro: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            //Processamento e saía de dados
            if (num1 > num2)
            {
                Console.WriteLine($"{num1} é maior que {num2}");

            }
            else
            {
                Console.WriteLine($"{num2} é maior que {num1}");
            }
        }
    }
}
