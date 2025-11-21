using System;

namespace Ex008
{
    /*Imagine que era solicitado a efetuar um programa para ser utilizado no consurso "O preço certo em euros".
     Neste concurso, os concorrentes tentam adivinhar o preço de um determinado artigo, sendo que ganha quem der 
     o palpite mais próximo do preço certo, mas que não ultrapasse o seu valor.
     O programa tem como valores de entrada o preço em questão e as respostas dos concorrente A, B e C. Como resultado
     deve indicar qual dos concorrentes ganhou(caso tenha ganho algum) 
    */
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variáveis
            double precoProduto, participanteA, participanteB, participanteC, diferenca1, diferenca2, diferenca3;

            
            Console.Write("Preço do produto: ");
            precoProduto = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Palpite participante A ");
            participanteA = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Palpite participante B: ");
            participanteB = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Palpite participante C: ");
            participanteC = Convert.ToDouble(Console.ReadLine());

            diferenca1 = precoProduto - participanteA;
            diferenca2 = precoProduto - participanteB;
            diferenca3 = precoProduto - participanteC;

            if(participanteA < precoProduto && participanteB < precoProduto && participanteC < precoProduto)
            {
                 if (diferenca1 < diferenca2)
                 {
                     if(diferenca1 < diferenca3)
                    {
                        Console.WriteLine("Participante A ganhou");

                    }

                 }
                 else if (diferenca2 < diferenca3)
                 {
                     Console.WriteLine("Participante B ganhou");
                 }

                 else 
                 {
                     Console.WriteLine("Participante C ganhou");
                 }

            }
            else
            {
                Console.WriteLine("Os palpites ultrapassaram o valor");
            }

        }    
    }   
         
}
