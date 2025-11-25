using System;
using System.Collections.Generic;
using System.IO;

namespace es20_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserire il comando con formato (temperatura filePath città (sogliaTemperatura))");
            string comando = Console.ReadLine().ToLower();
            while (string.IsNullOrWhiteSpace(comando))
            {
                Console.WriteLine("Comando non può essere vuoto. Inserire un comando valido:");
                comando = Console.ReadLine();
            }
            while (!comando.StartsWith("temperatura "))
            {
                Console.WriteLine("Comando non valido. Inserire un comando valido che inizi con 'temperatura':");
                comando = Console.ReadLine();
            }
            while (comando.Split(' ').Length < 3)
            {
                Console.WriteLine("Comando incompleto. Inserire un comando valido con almeno 3 argomenti:");
                comando = Console.ReadLine();
            }
            string[] partiComando = comando.Split(' ');
            string filePath = partiComando[1];
            string SogliaTemperatura = "";
            if (partiComando.Length > 3)
                SogliaTemperatura = partiComando[3];

            while (!File.Exists(filePath))
            {
                Console.WriteLine("Path non valido. Inserire un path valido:");
                filePath = Console.ReadLine();
            }

            List<double> temperatures = new List<double>();
            List<string> luoghi = new List<string>();

            using (StreamReader sr = new StreamReader(filePath))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] parts = line.Split(' ');

                    if (parts.Length != 2)
                    {
                        Console.WriteLine($"Riga non valida: {line}");
                        continue;
                    }

                    string luogo = parts[1];

                    if (!double.TryParse(parts[0], out double temp))
                    {
                        Console.WriteLine($"Temperatura non valida nella riga: {line}");
                        continue;
                    }

                    luoghi.Add(luogo);
                    temperatures.Add(temp);
                }
            }
            string luogoInput = partiComando[2];

            double somma;
            int count;
            double media = CalcoloMedia(temperatures, luoghi, luogoInput);
            if (media == 0)
            {
                Console.WriteLine($"Nessuna temperatura trovata per il luogo {luogoInput}.");
                return;
            }
            Console.WriteLine($"La temperatura media per il luogo {luogoInput} è {media}");
            int countSopraSoglia = 0;
            if (SogliaTemperatura != "")
            {
                if (double.TryParse(SogliaTemperatura, out double soglia))
                {
                    countSopraSoglia = ContaSopraSoglia(temperatures, luoghi, luogoInput, countSopraSoglia, soglia);

                    Console.WriteLine($"Numero di temperature sopra la soglia {soglia}: {countSopraSoglia}");
                }
                else
                {
                    Console.WriteLine("Soglia temperatura non valida.");
                }
            }
        }

        private static int ContaSopraSoglia(List<double> temperatures, List<string> luoghi, string luogoInput, int countSopraSoglia, double soglia)
        {
            for (int i = 0; i < luoghi.Count; i++)
            {
                if (luoghi[i].ToLower() == luogoInput.ToLower())
                {
                    if (temperatures[i] > soglia)
                    {
                        countSopraSoglia++;
                    }
                }
            }

            return countSopraSoglia;
        }

        private static double CalcoloMedia(List<double> temperatures, List<string> luoghi, string luogoInput)
        {
            double somma = 0;
            int count = 0;
            for (int i = 0; i < luoghi.Count; i++)
            {
                if (luoghi[i].ToLower() == luogoInput.ToLower())
                {
                    somma += temperatures[i];
                    count++;
                }
            }
            if (count == 0)
                return 0;
            return somma / count;
        }
    }
}
