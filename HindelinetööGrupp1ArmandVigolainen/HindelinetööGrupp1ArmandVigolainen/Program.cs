using System.ComponentModel.Design;

namespace HindelinetööGrupp1ArmandVigolainen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali number 1-3");
            Console.WriteLine("1. Tagurpidi püramiid");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Ruutvõrrand");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                UpsidedownTriangle();
            }
            else if (choice == "2")
            {
                rectangle();
            }
            else if (choice == "3")
            {
                QuadraticFormula();
            }
            else
            {
                Console.WriteLine("\n");
                Console.WriteLine("ERROR");
            }
        }

        static void UpsidedownTriangle()
        {
            Console.WriteLine("Mis sa enda püramiidi kõrguseks tahad?");
            int j, i, n;
            n = Convert.ToInt32(Console.ReadLine());

            for (i = n - 1; i >= 1; i--)
            {
                for (j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write('\n');
            }
        }


            static void rectangle()
            {
                Console.WriteLine("Sisesta ristküliku kahe külje mõõdud");
                Console.WriteLine("Sisesta pikkus");
                int row = int.Parse(Console.ReadLine());
                Console.WriteLine("Sisesta laius");
                int col = int.Parse(Console.ReadLine());

                for (int i = 0; i < row; i++)
                {
                    for (int j = 0; j < col; j++)
                    {
                        Console.Write("* ");
                    }
                    Console.WriteLine();
                }

                int area = row * col;
                int around = 2 * (row + col);

                Console.WriteLine("Ristküliku pindala on " + area);
                Console.WriteLine("Ristküliku ümbermõõt on " + around);
            }
         

            static void QuadraticFormula()
            {
                Console.Write("Sisesta a väärtus: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Sisesta b väärtus: ");
                double b = double.Parse(Console.ReadLine());

                Console.Write("Sisesta c väärtus: ");
                double c = double.Parse(Console.ReadLine());
                double d = (b * b) - (4 * a * c);

            Console.WriteLine($"x1 = {(-b + Math.Sqrt(d)) / (2 * a)}, x2 = {(-b + Math.Sqrt(d)) / (2 * a)}");

        }
    }
}