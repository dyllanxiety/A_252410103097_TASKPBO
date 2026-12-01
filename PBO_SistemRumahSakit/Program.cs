using System;
using System.Collections.Generic;

namespace SistemRumahSakit
{
    // ===== KELAS ORANG (Superclass) =====
    public class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }

        public Orang(string nama, int umur)
        {
            Nama = nama;
            Umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang melakukan aktivitas umum.");
        }

        public virtual void InfoOrang()
        {
            Console.WriteLine($"Nama : {Nama}");
            Console.WriteLine($"Umur : {Umur} tahun");
        }
    }

    // ===== PASIEN =====
    public class Pasien : Orang
    {
        public string Keluhan { get; set; }

        public Pasien(string nama, int umur, string keluhan) : base(nama, umur)
        {
            Keluhan = keluhan;
        }

        public void CekKeluhan()
        {
            Console.WriteLine($"Keluhan pasien {Nama}: {Keluhan}");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (Pasien) sedang menunggu pemeriksaan.");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Keluhan : {Keluhan}");
        }
    }

    // ===== TENAGA MEDIS =====
    public class TenagaMedis : Orang
    {
        public string Spesialisasi { get; set; }

        public TenagaMedis(string nama, int umur, string spesialisasi) : base(nama, umur)
        {
            Spesialisasi = spesialisasi;
        }

        public void CekSpesialis()
        {
            Console.WriteLine($"{Nama} memiliki spesialisasi: {Spesialisasi}");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (Tenaga Medis) sedang bertugas di rumah sakit.");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Spesialisasi : {Spesialisasi}");
        }
    }

    // ===== DOKTER =====
    public class Dokter : TenagaMedis
    {
        public Dokter(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }

        public void Diagnosa()
        {
            Console.WriteLine($"Dokter {Nama} sedang mendiagnosa penyakit pasien.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Dokter {Nama} sedang memeriksa dan mendiagnosa pasien.");
        }
    }

    // ===== PERAWAT =====
    public class Perawat : TenagaMedis
    {
        public Perawat(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }

        public void CekPasien()
        {
            Console.WriteLine($"Perawat {Nama} sedang mengecek kondisi pasien.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"Perawat {Nama} sedang merawat dan memantau pasien.");
        }
    }

    // ===== PASIEN ANAK =====
    public class PasienAnak : Pasien
    {
        public PasienAnak(string nama, int umur, string keluhan) : base(nama, umur, keluhan) { }

        public void Menangis()
        {
            Console.WriteLine($"{Nama} (anak) menangis karena takut disuntik.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (Pasien Anak) sedang bermain sambil menunggu giliran.");
        }
    }

    // ===== PASIEN DEWASA =====
    public class PasienDewasa : Pasien
    {
        public PasienDewasa(string nama, int umur, string keluhan) : base(nama, umur, keluhan) { }

        public void Konsultasi()
        {
            Console.WriteLine($"{Nama} (dewasa) sedang berkonsultasi dengan dokter.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (Pasien Dewasa) sedang mengisi formulir dan berkonsultasi.");
        }
    }

    // ===== RUMAH SAKIT =====
    public class RumahSakit
    {
        private List<Orang> daftarOrang = new List<Orang>();

        public void TambahOrang(Orang orang)
        {
            daftarOrang.Add(orang);
            Console.WriteLine($"{orang.Nama} berhasil ditambahkan ke rumah sakit.");
        }

        public void DaftarOrang()
        {
            int no = 1;
            foreach (Orang o in daftarOrang)
            {
                Console.WriteLine($"--- Orang ke-{no++} ({o.GetType().Name}) ---");
                o.InfoOrang();
                Console.WriteLine();
            }
        }

        public List<Orang> GetDaftar() => daftarOrang;
    }

    // ===== MAIN =====
    class Program
    {
        static void Main(string[] args)
        {
            // 6a. Buat objek rumah sakit
            RumahSakit rs = new RumahSakit();

            // 6b. Buat beberapa objek orang
            Dokter dokter = new Dokter("dr. Budi", 40, "Penyakit Dalam");
            Perawat perawat = new Perawat("Siti", 28, "Perawat Umum");
            PasienAnak anak = new PasienAnak("Rina", 7, "Demam dan batuk");
            PasienDewasa dewasa = new PasienDewasa("Andi", 35, "Sakit kepala");

            // 6c. Tambahkan ke rumah sakit
            Console.WriteLine("=== MENAMBAHKAN DATA ===");
            rs.TambahOrang(dokter);
            rs.TambahOrang(perawat);
            rs.TambahOrang(anak);
            rs.TambahOrang(dewasa);

            // 6d. Tampilkan semua data
            Console.WriteLine("\n=== DAFTAR SEMUA ORANG DI RUMAH SAKIT ===");
            rs.DaftarOrang();

            // 6e. Demonstrasi polymorphism
            Console.WriteLine("=== POLYMORPHISM: Aktivitas() ===");
            foreach (Orang o in rs.GetDaftar())
            {
                o.Aktivitas();
            }

            // 6f. Panggil method khusus
            Console.WriteLine("\n=== METHOD KHUSUS ===");
            dokter.Diagnosa();
            dokter.CekSpesialis();
            perawat.CekPasien();
            anak.CekKeluhan();
            anak.Menangis();
            dewasa.Konsultasi();

            // ===== JAWABAN SOAL 1-5 =====
            Console.WriteLine("\n=== SOAL 1: Aktivitas() Dokter dan Pasien ===");
            dokter.Aktivitas();
            Pasien pasien = new Pasien("Dewi", 30, "Flu");
            pasien.Aktivitas();

            Console.WriteLine("\n=== SOAL 2: Diagnosa() pada Dokter ===");
            dokter.Diagnosa();

            Console.WriteLine("\n=== SOAL 3: Info lengkap Dokter ===");
            dokter.InfoOrang();

            Console.WriteLine("\n=== SOAL 4: Menangis() pada PasienAnak ===");
            anak.Menangis();

            Console.WriteLine("\n=== SOAL 5: Variabel Orang berisi Perawat ===");
            Orang orangPerawat = new Perawat("Rani", 26, "Perawat Anak");
            orangPerawat.Aktivitas();

            Console.ReadKey();
        }
    }
}