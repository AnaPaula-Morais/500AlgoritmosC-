namespace Ex012
{
    internal class Program
    {
        /*Elabore um programa que leia uma temperatura em graus Fahrenheit e apresente convertida
         em graus Celsius. A fórmula de conversão de temperatura a ser utilizada é C = (F-32)*5/9,
        em que a variável F é a temperatura em graus Fahrenheit e a variável C é a temperatura em garus
        Celsius.*/
        static void Main(string[] args)
        {
            //variáveis
            double fahrenheit, celsius;
            Console.Write("Digite a temperatura em ºF para converter para ºC: ");
            fahrenheit = Convert.ToDouble(Console.ReadLine());

            //Porcessamento
            celsius = (fahrenheit - 32) * (5 / 9);

            Console.WriteLine($"{fahrenheit}ºF em ºC é {celsius}ºC");
        }
    }
}
