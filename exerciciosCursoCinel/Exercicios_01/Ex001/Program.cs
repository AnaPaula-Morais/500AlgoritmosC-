namespace Ex001
{
    internal class Program
    {
        //Crie uma aplicação que peça o nome e apelido e responda"Olá, nome e apelido.Como vai?
        static void Main(string[] args)
        {
            //variáveis
            string primeiroNome, apelido;
            //Entrada de dados
            Console.Write("Digite seu primeiro nome:");
            primeiroNome = Console.ReadLine();
            Console.Write("Digite seu apelido:");
            apelido = Console.ReadLine();

            //Saida de dados
            Console.WriteLine($"Olá {primeiroNome} {apelido}. Como vai?");

        }
    }
}
