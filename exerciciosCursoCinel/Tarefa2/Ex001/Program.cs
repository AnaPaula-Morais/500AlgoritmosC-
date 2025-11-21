namespace Ex001
{
    
    internal class Program
    {
        //A = v, B = v, C = f, D = f
        static void Main(string[] args)
        {
            //Variáveis
            bool a = true, b = true, c = false, d = false;
            /*Expressao A
            A || B || C || D
            V || V || F || F
            V || F || F
            V || F
            V

            */
            Console.WriteLine(a || b || c || d);

            /* 
            Expressao B
            A && B && C && D
            V && V && F && F
            V && F && F
            F && F
            F
            */

            Console.WriteLine(a && b && c && d);

            /*
            Expressao C
            !C && !D
            !F && !F
            V && V
            V
             
            */

            Console.WriteLine(!c && !d);

            /*
            Expressao D
            !((A && B) || (B && !C)) || !(C && D)
            !((V && V ) || (V && !F)) || !(F && F)
            !((V) || (V && V)) || !(F)
            !(V || V) || V
            !V || V
            F || V
            V
            */

            Console.WriteLine(!((a && b) || (b && !c)) || !(c && d));

            /*
            Expressao E
            !(!((A && !D) && (B || C)))
            !(!((V && !F) && (V || F)))
            !(!((V && V) && V))
            !(!V && V)
            !(F && V)
            !F
            V
            */

            Console.WriteLine(!(!((a && !d) && (b || c))));
        }
    }
}
