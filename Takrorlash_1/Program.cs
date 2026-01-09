using System;
class Program
{
    static void Main()
    {
           //1-vazifa:   

        int i = 1;
        int yigindi = 0;

        while (i <= 1000)
        {
            if (i % 2 != 0)  
            {
                yigindi += i;
            }
            i++;
        }
        Console.WriteLine("1 dan 1000 gacha bo‘lgan toq sonlar yig‘indisi: " + yigindi);
        Console.WriteLine();
       
          // 2-vazifa:      
        int[] sonlar = { 4, 9, 2, 15, 6, 1, 8 };
        int engKatta = sonlar[0];
        int engKichik = sonlar[0];

        for (int j = 1; j < sonlar.Length; j++)
        {
            if (sonlar[j] > engKatta)
                engKatta = sonlar[j];

            if (sonlar[j] < engKichik)
                engKichik = sonlar[j];
        }

        int kopaytma = engKatta * engKichik;

        Console.WriteLine("Eng katta son: " + engKatta);
        Console.WriteLine("Eng kichik son: " + engKichik);
        Console.WriteLine("Ularning ko‘paytmasi: " + kopaytma);
        Console.WriteLine();

           //3-vazifa:
           

        Console.Write("Butun son kiriting: ");
        int x = int.Parse(Console.ReadLine());
        long faktorial = 1;

        for (int k = 1; k <= x; k++)
        {
            faktorial *= k;
        }

        Console.WriteLine(x + "! = " + faktorial);
    }
}
