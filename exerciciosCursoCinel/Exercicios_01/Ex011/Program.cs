namespace Ex011
{
    internal class Program
    {
        /*Elabore um programa que calcule e apresente o valor do volume de uma lata de óleo,
         utilizando a fórmua: V = 3.14159 * R  * R * A, em que as variáveis: V, R e A representam 
         respectivamente volume, raio e altura.*/
        static void Main(string[] args)
        {
            //variaveis
            double volume, raio, altura;

            //Entrada de dados
            Console.Write("Digite so valor do raio de uma garrafa de óleo: ");
            raio = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite so valor da altura de uma garrafa de óleo: ");
            altura = Convert.ToDouble(Console.ReadLine());

            //Processamento
            volume = 3.14159 * raio * raio * altura;

            //Saida de dados
            Console.WriteLine($"O valor do volome da lata de óleo é {Math.Round(volume, 2)}");
        }
    }
}
