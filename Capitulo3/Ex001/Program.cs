namespace Ex001
{
    //Ler um número e imprimir se ele é positivo, negativo ou zero
    internal class Program
    {
        static void Main(string[] args)
        {
            //variáveis
            int num;
            //Entrada de dados
            Console.Write("Digite um número inteiro: ");
            num = Convert.ToInt32(Console.ReadLine());
            //Processamento e saída de dados
            if(num > 0)
            {
                Console.WriteLine($"O número {num} é positivo");
            }
            else 
            {
                if (num < 0)
                {
                    Console.WriteLine($"O número {num} é negativo");
                }
                else
                {
                    Console.WriteLine($"O número {num} é nulo");
                }
            }

        }
    }
}
