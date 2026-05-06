using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alvin_pseudocodeToCSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program panggil = new Program();

            panggil.SoalJawaban1();
            //panggil.SoalJawaban2();
            //panggil.SoalJawaban3();
            //panggil.SoalJawaban4();
            //panggil.SoalJawaban5();
            //panggil.SoalJawaban6();
            //panggil.SoalJawaban7();
            //panggil.SoalJawaban8();
            //panggil.SoalJawaban9();
            //panggil.SoalJawaban10();
        }

        public void SoalJawaban1()
        {
            Console.WriteLine("Nomor 1");
            int tangki = 0;
            for (int menit = 0; menit <= 8; menit++)
            {
                tangki += 5;
                Console.WriteLine($"Menit {menit}: {tangki} liter");
            }
        }

        public void SoalJawaban2()
        {
            Console.WriteLine("Nomor 2");
            int meter = 0;
            for(int langkah = 1; langkah <= 12;  langkah++)
            {
                meter += 2;
                Console.WriteLine($"Langkah Ke-{langkah}: {meter} meter");
            }
        }

        public void SoalJawaban3()
        {
            Console.WriteLine("Nomor 3");
            int tabungan = 0;
            for (int hari = 1; hari <= 10; hari++)
            {
                tabungan += 2000;
                Console.WriteLine($"Hari ke-{hari}: Rp {tabungan}");
            }
        }

        public void SoalJawaban4()
        {
            Console.WriteLine("Nomor 4");
            int suhu = 90;
            for (int menit = 0; menit <= 7; menit++)
            {
                suhu -= 3;
                Console.WriteLine($"Menit {menit}: {suhu}°C");
            }
        }

        public void SoalJawaban5()
        {
            Console.WriteLine("Nomor 5");
            int angka = 5;
            int penambahan = 2;

            for (int langkah = 1; langkah <= 6; langkah++)
            {
                angka += penambahan;
                penambahan += 3;
                Console.WriteLine($"Langkah {langkah}: {angka}");
            }
        }

        public void SoalJawaban6()
        {
            Console.WriteLine("Nomor 6");
            int totalTangga = 0;
            int naik = 1;

            for (int langkah = 1; langkah <= 7; langkah++)
            {
                totalTangga += naik;
                naik += 1;
                Console.WriteLine($"Langkah {langkah}: {totalTangga} anak tangga");
            }
        }


        public void SoalJawaban7()
        {
            Console.WriteLine("Nomor 7");
            int baterai = 10;
            int tambah = 5;

            for (int menit = 0; menit <= 5; menit++)
            {
                baterai += tambah;
                tambah += 5;
                Console.WriteLine($"Menit {menit}: {baterai}%");
            }
        }

        public void SoalJawaban8()
        {
            Console.WriteLine("Nomor 8");
            int jarak = 100;

            for (int putaran = 1; putaran <= 6; putaran++)
            {
                jarak += putaran;
                jarak += 50;
                Console.WriteLine($"Putaran {putaran}: {jarak} meter");
            }
        }

        public void SoalJawaban9()
        {
            Console.WriteLine("Nomor 9");
            int suhu = 120;
            int turun = 3;

            for (int menit = 0; menit <= 6; menit++)
            {
                suhu -= turun;
                turun += 2;
                Console.WriteLine($"Menit {menit}: {suhu}°C");
            }
        }

        public void SoalJawaban10()
        {
            Console.WriteLine("Nomor 10");
            int energi = 50;
            int penggunaan = 4;

            for (int siklus = 1; siklus <= 8; siklus++)
            {
                energi -= siklus;
                energi += penggunaan;
                penggunaan += 2;
                Console.WriteLine($"Siklus {siklus}: Sisa energi = {energi}");
            }
        }
    }
}
