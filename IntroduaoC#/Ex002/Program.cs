namespace Ex002
{
    //Crie um programa que receba um valor em euros e converta-o em dólares. Use o câmbio do dia 
    //de hoje. cambio = 1,17
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variaveis
            double num, conversao;

            //Entrada de dados
            Console.Write("Insira um valor: ");
            num = Convert.ToDouble(Console.ReadLine());

            //Processameento e saída de dados
            conversao = num * 1.17;

            Console.WriteLine($"O valor convertido para dolar é: {Math.Round(conversao,2)} Dólares");
        }
    }
}
