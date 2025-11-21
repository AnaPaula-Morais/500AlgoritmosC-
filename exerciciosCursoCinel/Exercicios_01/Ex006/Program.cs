namespace Ex006
{
    internal class Program
    {
        //Crie uma aplicação que mediante a introdução pelo utilizador dos valores da base e altura de um triângulo, apresente a área.
        static void Main(string[] args)
        {
            //variáveis
            double baseTriangulo, alturaTriangulo, areaTriangulo;

            //Entrada de dados
            Console.Write("Digite o valor da base do triângulo: ");
            baseTriangulo = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor da altura do triângulo: ");
            alturaTriangulo = Convert.ToDouble(Console.ReadLine());

            //Processamento
            areaTriangulo = (baseTriangulo * alturaTriangulo) / 2;

            //Saida de dados
            Console.WriteLine($"O valor da área do triângulo é {Math.Round(areaTriangulo,2)}");
        }
    }
}
