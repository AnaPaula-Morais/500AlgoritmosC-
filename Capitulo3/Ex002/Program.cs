namespace Ex002
{
    internal class Program
    {
        //Calculadora
        static void Main(string[] args)
        {
            //variáveis
            double num1, num2, resposta;
            char operacao;
            //Entrada de dados
            Console.WriteLine("Calculadora");
            Console.WriteLine("Digite o primeiro número: ");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite o segundo número: ");
            num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a operação que deseja");
            Console.WriteLine("(+) Adição");
            Console.WriteLine("(-) Subtração");
            Console.WriteLine("(*) Multiplicação");
            Console.WriteLine("(/) Divisão");
            operacao = Console.ReadKey().KeyChar;

            //Processamento e saída de dados
            if (operacao == '+')
            {
                resposta = num1 + num2;
            }
            else if(operacao == '-')
            {
                resposta = (num1 - num2);
            }
            else if(operacao == '*')
            {
                resposta = num1 * num2;
            }
            else if(operacao ==  '/') 
            {
                resposta= (num1 / num2);
            }
            else 
            {
                Console.WriteLine("Operação incorreta");   
            }
            Console.WriteLine($"\n{num1} {operacao} {num2} = {resposta}");
        }
    }
}
