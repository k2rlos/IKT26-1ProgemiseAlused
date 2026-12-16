using System.Xml.Serialization;

namespace idk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("meetodi kutsumine");

            //vaja teha meetod nimega ForLoop
            //meetodi sees tehakse for Loopiga kolm korda Tere Tulemast
            //kasutaja saab valida if ja else kahe meetodi vahel
            Console.WriteLine("ForLoop või WhileLoop");
            string valik = Console.ReadLine();

            if (valik == "ForLoop")
            {
                ForLoop();
            }
            else if (valik == "WhileLoop")
            {
                WhileLoop();
            }
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {

                Console.WriteLine("tere tulemast for loop");
            }
        }

        //meetod nimega WhileLoop ja kolm korda ütleb
        //, et Tere tulemas while loop

        static void WhileLoop()
        {
            int nr = 0;

            do
            {
                Console.WriteLine("Tere tulemast while loop");
                nr++;
            } while (nr > 3);  
        }
    }
}
