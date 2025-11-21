namespace Ex009
{
    internal class Program
    {
        /*Uma parede em formato rectangular, cuja altura é hp(altura da parede) e a largura lp(largura da parede) 
         precisa ser coberta por azulejos também rectangulares. O azulejo rectangular tem dimensões ha(altura do azulejo) e
         la(largura do azulejo). Escreva um programa que leia as quatro medidas hp,lp,ha,la, 
         calcule e imprima quantos azulejos com as medidas dadas são necessários para cobrir a parede dada.
        */ 
        static void Main(string[] args)
        {
            //variáveis
            double alturaParede, larguraParede, alturaAzulejo, larguraAzulejo, areaParede, areaAzulejo, azulejosNecessarios;

            //Entrada de dados
            Console.Write("Digite a altura da parede(metros): ");
            alturaParede = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite a largura da parede(metros): ");
            larguraParede = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite a altura do azulejo(metros): ");
            alturaAzulejo = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite a largura do azulejo(metros): ");
            larguraAzulejo = Convert.ToDouble(Console.ReadLine());

            //Processamento
            areaParede = alturaParede * larguraParede;
            areaAzulejo = alturaAzulejo * larguraAzulejo;
            azulejosNecessarios = areaParede / areaAzulejo;


            //Saida de dados
            Console.WriteLine($"A quantidade de azulejos necessários será de {Math.Round(azulejosNecessarios)} azulejos.");
        }
    }
}
