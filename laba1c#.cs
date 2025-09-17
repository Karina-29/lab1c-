using System;
using System.Text;
class Program
{
    static void Main(string[] args)
    {
        string originalGene = "AAAAAAAATATTTCGCTTTTCAAAAATTGTCAGATGAGAGAAAAAATAAAA";
        string encoded = CompressGene(originalGene);
        string decoded = DecompressGene(encoded);

        Console.WriteLine("Ген мухи:    " + originalGene);
        Console.WriteLine("Закодированный ген:    " + encoded);
        Console.WriteLine("Раскодированный ген: " + decoded);
    }

    static string CompressGene(string geneSequence)
    {
        if (string.IsNullOrEmpty(geneSequence))
            return "";


        StringBuilder compressedBuilder = new StringBuilder();

        StringBuilder str1= new StringBuilder("Hello my word!", 14);

        //str1 = "Hello My World"; 

        int repeatCount = 1;

        for (int i = 1; i <= geneSequence.Length; i++)
        {
            if (i < geneSequence.Length && geneSequence[i] == geneSequence[i - 1])
            {
                repeatCount++;
            }
            else
            {
                if (repeatCount >= 3)
                {
                    compressedBuilder.Append(repeatCount);
                    compressedBuilder.Append(geneSequence[i - 1]);
                }
                else
                {
                    compressedBuilder.Append(geneSequence[i - 1], repeatCount);
                }
                repeatCount = 1;
            }
        }
        return compressedBuilder.ToString();
    }
    static int max_int(int value, int value2)
    {
        //int max=0;
        //if (value < 0) 
        //    max = value2;
        //else
        //    max = value;

        return value > value2 ? value2 : value;

    }

    static string DecompressGene(string encoded)
    {
        if (string.IsNullOrEmpty(encoded))
            return "";
        StringBuilder result = new StringBuilder();
        int count = 1;
        int i = 0;
        while (i < encoded.Length)
        {
            if (char.IsDigit(encoded[i]))
            {
                count = int.Parse(encoded[i].ToString());
            }
            else
            {
                result.Append(new string(encoded[i], count));
                count = 1;
            }
            i++;
        }
        return result.ToString();
    }
}