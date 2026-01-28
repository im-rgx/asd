using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        string inputFile = "In0204.txt";
        string outputFile = "Out0204.txt";

        string[] lines = File.ReadAllLines(inputFile);
        int n = int.Parse(lines[0]);
        string T = lines[1];

        // Generuj nieskończony ciąg T
        StringBuilder infiniteT = new StringBuilder();
        int totalNeeded = n * n * n;
        while (infiniteT.Length < totalNeeded)
        {
            infiniteT.Append(T);
        }
        string textStream = infiniteT.ToString();

        // Twórz kostkę n×n×n
        char[,,] cube = new char[n, n, n];
        int charIndex = 0;

        // Wypełnij każdą tablicę
        for (int i = 0; i < n; i++)
        {
            if (i % 2 == 0)
            {
                // Tablica parzysta - od obwodu do środka
                charIndex = FillTableEven(cube, i, n, textStream, charIndex);
            }
            else
            {
                // Tablica nieparzysta - od środka do obwodu
                charIndex = FillTableOdd(cube, i, n, textStream, charIndex);
            }
        }

        // Zapisz wynik
        using StreamWriter writer = new StreamWriter(outputFile);

        for (int i = 0; i < n; i++)
        {
            writer.WriteLine($"Tablica {i}");
            for (int row = 0; row < n; row++)
            {
                writer.Write("[");
                for (int col = 0; col < n; col++)
                {
                    writer.Write(cube[i, row, col]);
                    if (col < n - 1) writer.Write(", ");
                }
                writer.WriteLine("]");
            }
            writer.WriteLine();
        }
    }

    static int FillTableEven(char[,,] cube, int tableIndex, int n, string text, int startIndex)
    {
        int charIndex = startIndex;
        int layer = 0;

        while (layer < (n + 1) / 2)
        {
            int top = layer;
            int bottom = n - 1 - layer;
            int left = layer;
            int right = n - 1 - layer;

            if (top == bottom && left == right)
            {
                // Środkowy element (dla nieparzystych n)
                cube[tableIndex, top, left] = text[charIndex++];
                break;
            }

            // Górna krawędź (od lewej do prawej)
            for (int col = left; col <= right; col++)
            {
                cube[tableIndex, top, col] = text[charIndex++];
            }

            // Prawa krawędź (od góry do dołu, pomijając narożnik górny)
            for (int row = top + 1; row <= bottom; row++)
            {
                cube[tableIndex, row, right] = text[charIndex++];
            }

            // Dolna krawędź (od prawej do lewej, pomijając narożnik prawy)
            if (bottom > top)
            {
                for (int col = right - 1; col >= left; col--)
                {
                    cube[tableIndex, bottom, col] = text[charIndex++];
                }
            }

            // Lewa krawędź (od dołu do góry, pomijając oba narożniki)
            if (right > left)
            {
                for (int row = bottom - 1; row > top; row--)
                {
                    cube[tableIndex, row, left] = text[charIndex++];
                }
            }

            layer++;
        }

        return charIndex;
    }

    static int FillTableOdd(char[,,] cube, int tableIndex, int n, string text, int startIndex)
    {
        // Zbierz pozycje w kolejności spirali (od zewnątrz)
        List<(int row, int col)> positions = new List<(int, int)>();
        int layer = 0;

        while (layer < (n + 1) / 2)
        {
            int top = layer;
            int bottom = n - 1 - layer;
            int left = layer;
            int right = n - 1 - layer;

            if (top == bottom && left == right)
            {
                positions.Add((top, left));
                break;
            }

            // Górna krawędź (od lewej do prawej)
            for (int col = left; col <= right; col++)
            {
                positions.Add((top, col));
            }

            // Prawa krawędź (od góry do dołu, pomijając narożnik górny)
            for (int row = top + 1; row <= bottom; row++)
            {
                positions.Add((row, right));
            }

            // Dolna krawędź (od prawej do lewej, pomijając narożnik prawy)
            if (bottom > top)
            {
                for (int col = right - 1; col >= left; col--)
                {
                    positions.Add((bottom, col));
                }
            }

            // Lewa krawędź (od dołu do góry, pomijając oba narożniki)
            if (right > left)
            {
                for (int row = bottom - 1; row > top; row--)
                {
                    positions.Add((row, left));
                }
            }

            layer++;
        }

        // Wypełnij w odwrotnej kolejności (od środka)
        int charIndex = startIndex;
        for (int i = positions.Count - 1; i >= 0; i--)
        {
            var (row, col) = positions[i];
            cube[tableIndex, row, col] = text[charIndex++];
        }

        return charIndex;
    }
}
