
using Test1;

class Program

{
    static void Main()
    {
        string original = "aaabbcccdde";

       
        string compressed = CompressorClass.Compress(original);
        Console.WriteLine(compressed); 

    }
}