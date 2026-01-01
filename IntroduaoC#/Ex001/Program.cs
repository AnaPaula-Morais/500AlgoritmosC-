namespace Ex001
{
    internal class Program
    {
        //Crie uma aplicação que peça o nome e apelido e responda com “Olá, nome e apelido. Como 
        //Vai?
        static void Main(string[] args)
        {
            //variáveis
            string nome, apelido;

            //Entrada de dados
            Console.Write("Insira seu nome: ");
            nome = Console.ReadLine();
            Console.Write("Insira seu apelido: ");
            apelido = Console.ReadLine();

            //Saida de dados
            Console.WriteLine($"Olá {nome} {apelido}. Como vai?");
        }
    }
}
