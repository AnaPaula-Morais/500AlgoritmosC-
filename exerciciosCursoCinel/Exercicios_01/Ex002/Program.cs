namespace Ex002
{
    internal class Program
    {
        //Crie um programa que  receba um valor em euros e converta em dólares. Use o câmbio do dia de hoje.
        //Cotação do dia 31/10 = 1,16
        static void Main(string[] args)
        {
            //variaveis
            double valorEuro;
            //Entrada de dados
            Console.Write("Digite o valor em euros que você quer converter em dólares: ");
            valorEuro = Convert.ToDouble(Console.ReadLine());

            //Saida de dados
            Console.WriteLine($"O valor de {valorEuro} EUR será de {valorEuro * 1.16} Dólares");


        }
    }
}
