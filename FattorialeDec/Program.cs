namespace FattorialeDec
{
    internal class Program
    {
        static int fattoriale(int Num)
        {
            int num = 1;
            int prodotto = 0;

            for (int i = 0; i < Num; i++)
            {
                prodotto = num * (Num - i);
            }
            return prodotto;
        }
        static int SommFat(int Num)
        {
            int somma = 0;
            for (int i = 1; i <= Num; i++)
            {
                somma = fattoriale((int)Num) + ( fattoriale(Num) - i);
            }

            return somma;
        }

        static void Main(string[] args)
        { 
           Console.WriteLine("dimmi un numero ");
           int Num = Convert.ToInt32(Console.ReadLine());
           int risult = SommFat(Num);
           Console.WriteLine("la somma del tuo fattoriale e' " + risult);
        }
        
    }
}
