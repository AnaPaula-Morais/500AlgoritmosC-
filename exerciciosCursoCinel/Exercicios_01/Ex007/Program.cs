namespace Ex007
{
    internal class Program
    {
        /*Crie uma aplicação que obtenha os valores a, b, c e d dando de seguida os resultados das seguintes expessões:
         2b, 3c**2(9-5), (2c+b**)/3d, 3ac(25+6)
         */
        static void Main(string[] args)
        {
            //Variáveis
            double valorA, valorB, valorC, valorD, expoente = 2, primeiraExpressao, segundaExpressao, terceiraExpressao, quartaExpressao;

            //Entrada de dados
            Console.Write("Digite um valor inteiro: ");
            valorA = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite um segundo valor inteiro: ");
            valorB = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite um terceiro valor inteiro: ");
            valorC = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite um quarto valor inteiro: ");
            valorD = Convert.ToInt32(Console.ReadLine());

            //Processamento
        
            primeiraExpressao = 2 * valorB;
            segundaExpressao = 3 * (Math.Pow(valorC, expoente) * (9 - 5));
            terceiraExpressao = ((2 * valorC) + Math.Pow(valorB, expoente)) / (3 * valorD);
            quartaExpressao = 3 * valorA * valorC * (25 + 6);

            //Saida de dados
            Console.WriteLine($"Resultado da primeira expressão: {primeiraExpressao}");
            Console.WriteLine($"Resultado da segunda expressão: {segundaExpressao}");
            Console.WriteLine($"Resultado da terceira expressão: {terceiraExpressao}");
            Console.WriteLine($"Resultado da quarta expressão: {quartaExpressao}");



        }
    }
}
