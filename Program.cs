using System;

namespace TP_MODUL5_103022400055
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T user)
        {
            Console.WriteLine($"Halo user {user}");
        }
    }

    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine($"Data yang tersimpan adalah: {this.data}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            string namaPraktikan = "Muhammad Radhi Haidar Rafi";
            halo.SapaUser(namaPraktikan);

            string nimPraktikan = "103022400055";
            DataGeneric<string> dataNIM = new DataGeneric<string>(nimPraktikan);
            dataNIM.PrintData();

            Console.WriteLine("\nProgram selesai. Tekan sembarang tombol untuk keluar...");
            Console.ReadKey();
        }
    }
}