using System;

namespace TP_MODUL6_NIM // Ganti dengan NIM kamu
{
    public class MemberVIP
    {
        private int idMember;
        private string totalPoin;
        private string namaMember;

        public MemberVIP(string nama)
        {
            this.namaMember = nama;

            // Generate ID Unik 5 digit
            Random rnd = new Random();
            this.idMember = rnd.Next(10000, 100000);

            // Inisialisasi poin
            this.totalPoin = "0";
        }

        public void TambahPoin(int poin)
        {
            // Versi dasar: langsung konversi dan tambah tanpa pelindung
            int currentPoin = int.Parse(this.totalPoin);
            currentPoin += poin;
            this.totalPoin = currentPoin.ToString();
        }

        public void PrintInfo()
        {
            Console.WriteLine($"ID Member   : {this.idMember}");
            Console.WriteLine($"Nama Member : {this.namaMember}");
            Console.WriteLine($"Total Poin  : {this.totalPoin}");
            Console.WriteLine("-----------------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SIMULASI NORMAL ===");
            MemberVIP member1 = new MemberVIP("Anugrah Palesang Pasinggi");
            member1.TambahPoin(500);
            member1.PrintInfo();
        }
    }
}