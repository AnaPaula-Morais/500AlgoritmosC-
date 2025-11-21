namespace Ex005
{
    //Escreva um programa que peça três números ou utilizador e indique qual é o menor.
    internal class Program
    {
        static void Main(string[] args)
        {
            //variáveis
            int num1, num2, num3;

            //Entrada de dados
            Console.Write("Digite um número inteiro: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Digite outro número inteiro: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Digite mais um número inteiro: ");
            num3 = Convert.ToInt32(Console.ReadLine());


            if(num1 < num2)
            {
                if (num1 < num3) 
                {
                    Console.WriteLine($"O número menor é {num1}"); 
                }
                else
                {
                    Console.WriteLine($"O número menor é o {num3}");
                }
            }
            else if(num2 < num1)
            {
                if (num2 < num3)
                {
                    Console.WriteLine($"O número menor é o {num2}");
                }
                else
                {
                    Console.WriteLine($"O número menor é o {num3}");
                }
            }
            
        }
    }
}
