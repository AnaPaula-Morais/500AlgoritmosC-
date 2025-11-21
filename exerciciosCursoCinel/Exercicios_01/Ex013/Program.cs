namespace Ex013
{
    /*Crie um programa que leia dois valores inteiros para variáveis A e B, e efectue a troca dos
     valores de modo que a variável A passa a possuir o valor da variável B, e a variável B passe
    a possuir o valor da variável A. Apresentar os valores trocados.*/
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variaveis
            int valorA, valorB, aux;
            //Entrada de dados
            Console.Write("Digite um valor para a variável A: ");
            valorA = Convert.ToInt32(Console.ReadLine());
            Console.Write("Digite um valor para a variável B: ");
            valorB = Convert.ToInt32(Console.ReadLine());

            //Processamento
            aux = valorA;
            valorA = valorB;
            valorB = aux;            
           

            //Saída de dados
            Console.WriteLine($"Os valores trocados são A = {valorA} B = {valorB}");
            
        }
    }
}
