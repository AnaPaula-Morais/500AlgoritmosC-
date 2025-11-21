namespace Ex010
{
    internal class Program
    {
        /*Numa determinada região, o imposto sobre propriedade é calculado a partir de duas informações:
         - área total do terreno(m2)
         - área contrída do terreno(m2)
         O imposto é cobrado da seguinte maneira:
         - 50,00 Euros para cada metro quadrado contrído
         - 5,80 Euros para cada metro quadrado não construído
         Faça um programa que leia a área total do terreno, a área constrída do terreno, 
         calcule e indique o valor total a ser pago.
         */
        static void Main(string[] args)
        {
            //Variáveis
            double areaTotalTerreno, areaConstruida, areaNaoConstruida;

            //Entrada de dados
            Console.Write("Digite a área total do terreno em metros: ");
            areaTotalTerreno = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite a área contruída do terreno em metros: ");
            areaConstruida = Convert.ToDouble(Console.ReadLine());

            //Processamento
          
            areaNaoConstruida = areaTotalTerreno - areaConstruida;

            //Saida de dados
            Console.WriteLine($"O valor do imposto a ser pago será de {(areaConstruida * 50.00) + ( 5.80 * areaNaoConstruida)} Euros");
        }
    }
}
