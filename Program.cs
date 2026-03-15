using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;

class Program
{
    static string logYolu = "debug_log.txt";
    static int oyuncuX = 20;
    static int oyuncuY = 18;
    static int skor = 0;
    static Random rnd = new Random();
    static List<int> yildizX = new List<int>();
    static List<int> yildizY = new List<int>();

    static void Main(string[] args)
    {
        if (File.Exists(logYolu)) File.Delete(logYolu);
        LogYaz("SISTEM", "Oyun Baslatildi");
        Console.CursorVisible = false;

        int donguSayaci = 0;

        while (true)
        {
            Console.Clear();

            if (donguSayaci % 20 == 0)
            {
                int yeniX = rnd.Next(1, 40);
                yildizX.Add(yeniX);
                yildizY.Add(0);
                LogYaz("UPDATE", $"itemSpawned x={yeniX} y=0");
            }

            for (int i = 0; i < yildizX.Count; i++)
            {
                if (donguSayaci % 2 == 0) yildizY[i]++; 
                
                if (yildizY[i] < 22)
                {
                    Console.SetCursorPosition(yildizX[i], yildizY[i]);
                    Console.Write("*");
                }

                if (yildizX[i] == oyuncuX && yildizY[i] == oyuncuY)
                {
                    skor++;
                    LogYaz("COLLISION", $"score={skor}");
                    yildizX.RemoveAt(i);
                    yildizY.RemoveAt(i);
                    i--;
                    continue;
                }

                if (yildizY[i] >= 20)
                {
                    yildizX.RemoveAt(i);
                    yildizY.RemoveAt(i);
                    i--;
                }
            }

            Console.SetCursorPosition(oyuncuX, oyuncuY);
            Console.Write("@");

            Console.SetCursorPosition(0, 21);
            Console.Write($"Skor: {skor} / 10");

            if (Console.KeyAvailable)
            {
                var tus = Console.ReadKey(true).Key;
                if (tus == ConsoleKey.LeftArrow && oyuncuX > 0) oyuncuX--;
                if (tus == ConsoleKey.RightArrow && oyuncuX < 39) oyuncuX++;
                LogYaz("INPUT", $"key={tus} playerX={oyuncuX} playerY={oyuncuY}");
            }

            if (skor >= 10)
            {
                LogYaz("SISTEM", "Oyun Bitti");
                Console.Clear();
                Console.WriteLine("TEBRIKLER!");
                Console.WriteLine($"Skor: {skor}");
                break;
            }

            donguSayaci++;
            Thread.Sleep(50);
        }
    }

    static void LogYaz(string etiket, string mesaj)
    {
        string satir = $"{etiket} -> {mesaj}";
        File.AppendAllLines(logYolu, new[] { satir });
    }
}