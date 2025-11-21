namespace Ex002
{
    //Escreva um programa que peça um número inteiro ao utilizador e diga se este é positivo ou negativo
    
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variáveis
            int num;

            //Entrada de dados
            Console.Write("Digite um número inteiro: ");
            num = Convert.ToInt32(Console.ReadLine());


            //Processamento e saida de dados
            if(num >= 0)
            {
                Console.WriteLine($"O {num} é positivo");
            }
            else
            {
                Console.WriteLine($"O {num} é negativo");
            }
        
        }
    }
}
