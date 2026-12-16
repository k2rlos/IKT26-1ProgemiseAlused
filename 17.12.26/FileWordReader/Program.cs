namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }
        
        static void FileWordReader()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int count = 0;
                    while (sr.EndOfStream == false)
                    {
                        int Row = 1;

                        line = sr.ReadLine();

                        ++count;  // lisab ühe numbri juurde
                        //length loeb tähemärkide arvu 
                        Console.WriteLine($"{Row} {line} {line.Length}");
                    }
                    sr.Close(); //faili lugemise lõpetamine 
                }
            }
            catch (Exception e)
            {

                throw;
            }
        }
    }
}
