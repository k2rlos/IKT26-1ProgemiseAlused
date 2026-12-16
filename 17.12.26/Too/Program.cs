namespace Too
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Vali kujund");
            Console.WriteLine("1. Püramiid");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Ruut");
            Console.WriteLine("4. Trapets");

            string valik = Console.ReadLine();

            if (valik == "1")
            {
                Console.WriteLine("Loome tärnidest püramiidi: \n");
                Console.WriteLine("-----------------------------");
                Console.Write("\n\n");
                Console.WriteLine("Sisesta suurus: ");

                int i, j, n;
                n = Convert.ToInt32(Console.ReadLine());

                for (i = 0; i <= n; i++)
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
            else if (valik == "2") ;
            {
                Console.WriteLine("Loome tärnidest ristküliku: ");
                Console.WriteLine("-----------------------------");
                Console.WriteLine("Sisesta ristküliku kahe külje mõõdud");
                Console.WriteLine("Pikkus");
                double height = double.Parse(Console.ReadLine());
                Console.WriteLine("Laius");
                double width = double.Parse(Console.ReadLine());

                for (int row = 1; row <= width; row++)
                {
                    for (int column = 1; column <= height; column++)
                    {
                        string mark;
                        if (row == column || row + column <= +1)
                        {
                            mark = "*";
                        }
                        else
                        {
                            mark = "*";
                        }
                        Console.Write(mark);
                    }
                    Console.WriteLine();
                }
            }
            else if (valik == "3") ;
            {
                Console.WriteLine("n");
            }
        }
    }
}

