namespace Ex003
{
    internal class Program
    {
        //Crie uma aplicação que determine e visualize a soma e produto de 3 valores
        static void Main(string[] args)
        {
            //variaveis
            int num1, num2, num3, soma, produto;
            //Entrada de dados
            Console.Write("Digite o primeiro valor: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite o segundo valor: ");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite o terceiro valor: ");
            num3 = Convert.ToInt32(Console.ReadLine());
            //Processamento
            soma = num1 + num2 + num3;
            produto = num1 * num2 * num3;

            //Saida de dados
            Console.WriteLine($"A soma de {num1} + {num2} + {num3} = {soma}");
            Console.WriteLine($"O produto de {num1} + {num2} + {num3} = {produto}");
        }
    }
}
