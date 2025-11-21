namespace Ex004
{
    /*Escreva um programa que mediante a entrada de uma nota entre 0 e 20 valores e indique a respetiva classificação qualitativa usando a seguinte tabela:
      Entre 0 e 5   Fraco
      Entre 6 e 9   Insuficiente
      Entre 10 e 14 Satisfaz
      Entre 15 e 18 Bom
      Entre 19 e 20 Muito bom
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variável
            int nota;

            //Entrada de dados
            Console.Write("Digite o valor da nota(número inteiro) entre 0 e 20: ");
            nota = Convert.ToInt32(Console.ReadLine());


            //Processamento e saida de dados
            if(nota >= 0 && nota <= 20)
            {
                if(nota <= 5)
                {
                    Console.WriteLine("Fraco");
                }
                else if(nota <= 9)
                {
                    Console.WriteLine("Insuficiente");
                }
                else if(nota <= 14)
                {
                    Console.WriteLine("Satisfaz");
                }
                else if(nota <= 18)
                {
                    Console.WriteLine("Bom");
                }
                else
                {
                    Console.WriteLine("Muito bom"); 
                }
            }
            else
            {
                Console.WriteLine("A nota inserida não é válida.");
            }
        }
    }
}
