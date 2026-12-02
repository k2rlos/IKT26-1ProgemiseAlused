namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] loomad = { "Koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            string pikimNimi = "";
            int suurimPikkus = 0;

            for (int i = 0; i < loomad.Length; i++)
            {
                string praeguneLoom = loomad[i];

                int pikkus = LeiaNimePikkus(praeguneLoom);

                Console.WriteLine($"{praeguneLoom} - nime pikkus on {pikkus} tähte.");

                if (pikkus > suurimPikkus)
                {
                    suurimPikkus = pikkus;
                    pikimNimi = praeguneLoom;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Kõige pikem loomanimi on: {pikimNimi} ({suurimPikkus} tähte).");
        }

        static int LeiaNimePikkus(string nimi)
        {
            return nimi.Length;
        }
    }
}

//Koer, kass, jänes, sipelgasiil ja lendorav hakkasid vaidlema,
//kellel on kõige pikem nimetus.Koosta programm, kus on antud loomanimede järjend.
//Loo meetod, mis saab argumendina ette looma nime ja tagastab(mitte ei trüki!)
//selle pikkuse. Lase programmil kutsuda meetod välja
//iga loomanimede järjendi elemendiga ja trükib ekraanile nime pikkuse.
//Pärast pikkuste kontrollimist peab programm väljastama kõige pikema loomanime
//(võrdsete pikkuste puhul võib esitada vaid ühe pikimatest).'

//1. masiivi tegemine


//2. programm peab aru saama sõna pikkusest

//3. for loop tuleb teha, et saaks nimede pikkust omavahel võrrelda
//for loopi see tuleks kasutada if-1

//4. teed meetodi


