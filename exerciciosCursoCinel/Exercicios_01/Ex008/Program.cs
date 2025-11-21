namespace Ex008
{
    internal class Program
    {
        /*Faça um programa para calcular a média final de quatro notas. A média é caalculada através de uma média aritmática simples
         (todas tem o mesmo peso)*/
        static void Main(string[] args)
        {
            //variável
            double nota1, nota2, nota3, nota4, media;

            //Entrada de dados
            Console.WriteLine("Digite a primeira nota: ");
            nota1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a segunda nota: ");
            nota2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a terceira nota: ");
            nota3 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a quarta nota: ");
            nota4 = Convert.ToDouble(Console.ReadLine());

            //Processamento
            media = (nota1 + nota2 + nota3 + nota4) / 4;

            //Saìda de dados
            Console.WriteLine($"A média final é: {Math.Round(media,2)}");

        }
    }
}
