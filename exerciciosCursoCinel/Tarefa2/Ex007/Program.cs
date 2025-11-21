namespace Ex007
{
    /*Uma fruteira está a vender frutas com a seguinte tabela de preços:
                     Até 5 kg             Acima de 5kg
       morango      2,50 euros por kg     2,20 euros por kg
       maçã         1,80 euros por kg     1,50 euros por kg
    Se o cliente comprar mais de 8kg em frutas ou o valor total da compra ultrapassar 25 euros,
    receberá ainda um desconto de 10% sobre o total. Escreva um programa para ler a quantidade(kg)
    de morangos e a quantidade(kg) de maças adquiridas e escreva o valor a ser pago pelo cliente.
     
    */
    
    internal class Program
    {
        static void Main(string[] args)
        {
            //variáveis
            double qtdMorangos, qtdMacas, totalKg, valorMorangos = 0.0, valorMacas = 0.0, desconto = 0.1,  totalPagar = 0.0, precoFinal = 0.0;

            //Entrada de dados
            Console.Write("Digite a quantidade em kg de morangos: ");
            qtdMorangos = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a quantidade em kg de maças: ");
            qtdMacas = Convert.ToDouble(Console.ReadLine());

            //Processamento e saida de dados
            totalKg = qtdMorangos + qtdMacas;
            

            if (qtdMorangos <= 5)
            {
                valorMorangos = qtdMorangos * 2.50;
                
            }
            else
            {
                valorMorangos = qtdMorangos * 2.20;
            }

            if (qtdMacas <= 5)
            {
                valorMacas = qtdMacas * 1.80;

            }
            else
            {
                valorMacas = qtdMacas * 1.50;
            }

            totalPagar = valorMorangos + valorMacas;

            if ( (qtdMorangos + qtdMacas) > 8 || totalPagar > 25)
            {
                precoFinal = (desconto * totalPagar) - totalPagar;
            }
            else
            {
                precoFinal = totalPagar;
            }
            Console.WriteLine(precoFinal);
            
        }
    }
}
