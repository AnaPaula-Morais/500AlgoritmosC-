namespace Ex004
{
    internal class Program
    {
        /*A condição física de uma pessoa pode ser medida como base no calculo do índice de Massa Corporal(IMC).
          O mesmo é calculado dividindo-se o peso desta pessoa pelo quadrado da altura em metros. 
          Escreva um programa que leia o peso em kg e a altura de uma pessoa em metros, calcule e mostre o IMC.
        */
        static void Main(string[] args)
        {
            //variaveis
            double peso, altura, imc;
            //Entrada de dados
            Console.Write("Digite seu peso: ");
            peso = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite sua Altura: ");
            altura = Convert.ToDouble(Console.ReadLine());
            //Processamento
            imc = peso / (altura * altura);

            //Saida de dados
            Console.WriteLine($"O valor do IMC de uma pessoa que tem {peso}kg e {altura} metros é {Math.Round(imc,2)}");

        }
    }
}
