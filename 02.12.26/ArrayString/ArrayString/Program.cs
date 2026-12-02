namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            //näide 1
            var cities = Tuple.Create("Tallin", "Pariis", "Rooma", "London", "Helsingi");
            //masiiv e array on muutuja, kus on mitu väärtust sees

            //tuple all on viis erinevat väärtust ja sellepärast saab atnud
            //juhul 5 item-it sisestada
            Console.WriteLine("Euroopa linn: " + cities.Item4);
            Console.WriteLine("-----------------------------");

            //näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            //panna muutuja city for loopi sisse ja peab kuvama kõiki väärtusi masiivis

            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linn: " + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad väärtused konsooli.
            //Kui lisan [], siis see tähendab, et muutuja on massiiv e array
            Console.WriteLine("-----------------------------");

            //näide 3
            Console.WriteLine("Euroopa linn: " + city[4]);
            Console.WriteLine("-----------------------------");

            //näide 4
            //kasutada randomit ja kuvada konsoolis linna nimi
            Random rnd = new Random();
            int choice = rnd.Next(5);
            Console.WriteLine("Euroopa suvaline linn: " + city[choice]);

        }
    }
}
