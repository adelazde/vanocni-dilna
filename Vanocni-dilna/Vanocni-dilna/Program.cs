namespace Vanocni_dilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        List<string> darky = new List<string>();
        NacteniDarku(darky);
        
    }

    static void NacteniDarku(List<string> darky)
    {
        int p = 0;
        do
        {
            Console.WriteLine("Napis darecky(konec pri 0 a null): " );
            string dar = Console.ReadLine();
            if (dar == "0"||dar==null)
            {
                p = 1;
            }
            else
            {
                darky.Add(dar); 
            }
        } while (p == 0);

        Console.WriteLine(VypisDarku(darky));
        PocetDarku(darky);
    }

    
    private static string VypisDarku(List<string> darky)
    {
        int j = 1;
        string result= "";
        foreach (var i in darky)
        {
            result+=j+"."+i+"\n";
            j++;
        }
        return result;
    }

    private static void PocetDarku(List<string> darky)
    {
        Console.WriteLine("Pocet darku: "+darky.Count);
        Console.ReadKey();
    }
    
}