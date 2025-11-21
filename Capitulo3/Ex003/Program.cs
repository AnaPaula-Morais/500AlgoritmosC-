namespace Ex003
{
    internal class Program
    {
        //Escreva um programa que peça dois números ao utilizador e indique qual é o maior.
        static void Main(string[] args)
        {
            //variáveis
            int num1, num2;

            //Entrada de dados
            Console.Write("Digite o primeiro número: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite o segundo número: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            //Processamento e saída de dados
            if(num1 > num2)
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
