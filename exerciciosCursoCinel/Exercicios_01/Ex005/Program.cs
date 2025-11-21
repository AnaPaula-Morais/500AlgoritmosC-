namespace Ex005
{
    internal class Program
    {
        /*Faça um programa que, a partir da leitura das medidas dos lados de um rectângulo(comprimento e largura),
          lidos do teclado, calcule e imprima a área e o perímetro do rectângulo. A fórmula da área do rectângulo é
          A = C * L e o perímetro é P = 2 * C + 2 * L.
        */
        static void Main(string[] args)
        {
            //Variaveis
            double comprimento, largura, area, perimetro;
            Console.Write("Digite o valor do comprimento do rectângulo: ");
            comprimento = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor da largura do rectângulo: ");
            largura = Convert.ToDouble(Console.ReadLine());

            //Processsamento
            area = comprimento * largura;
            perimetro = (2 * comprimento) + (2 * largura);

            //Saida de dados
            Console.WriteLine($"A área do rectângulo é {Math.Round(area,2)} e o perímetro é {Math.Round(perimetro,2)}");
        }
    }
}
