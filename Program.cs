using System;
using System.Collections.Generic;

class Karyawan
{
    public string Nama { get; set; }
    public double Gaji { get; set; }

    public Karyawan(string nama, double gaji)
    {
        Nama = nama;
        Gaji = gaji;
    }

    public virtual void Kerja()
    {
        Console.WriteLine($"{Nama} sedang bekerja.");
    }

    public virtual void InfoKaryawan()
    {
        Console.WriteLine($"Nama  : {Nama}");
        Console.WriteLine($"Gaji  : Rp {Gaji:N0}");
    }
}

class Tetap : Karyawan
{
    public double Tunjangan { get; set; }

    public Tetap(string nama, double gaji, double tunjangan)
        : base(nama, gaji)
    {
        Tunjangan = tunjangan;
    }

    public double HitungGajiTotal()
    {
        return Gaji + Tunjangan;
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai karyawan tetap.");
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine($"Tunjangan     : Rp {Tunjangan:N0}");
        Console.WriteLine($"Gaji Total    : Rp {HitungGajiTotal():N0}");
    }
}

class Kontrak : Karyawan
{
    public int Durasi { get; set; } 

    public Kontrak(string nama, double gaji, int durasi)
        : base(nama, gaji)
    {
        Durasi = durasi;
    }

    public void CekKontrak()
    {
        Console.WriteLine($"{Nama} memiliki kontrak selama {Durasi} bulan.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai karyawan kontrak.");
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine($"Durasi Kontrak: {Durasi} bulan");
    }
}

class Manager : Tetap
{
    public Manager(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan)
    {
    }

    public void Memimpin()
    {
        Console.WriteLine($"{Nama} sedang memimpin rapat tim.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Manager — mengelola tim dan proyek.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("[ Manager ]");
        base.InfoKaryawan();
    }
}

class Staff : Tetap
{
    public Staff(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan)
    {
    }

    public void KerjakanTugas()
    {
        Console.WriteLine($"{Nama} sedang mengerjakan tugas harian.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Staff — menyelesaikan tugas operasional.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("[ Staff ]");
        base.InfoKaryawan();
    }
}

class Magang : Kontrak
{
    public Magang(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi)
    {
    }

    public void Belajar()
    {
        Console.WriteLine($"{Nama} sedang belajar dan menyerap ilmu baru di perusahaan.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Magang — belajar sambil bekerja.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("[ Magang ]");
        base.InfoKaryawan();
    }
}

class Freelancer : Kontrak
{
    public Freelancer(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi)
    {
    }

    public void AmbilProyek()
    {
        Console.WriteLine($"{Nama} sedang mengambil proyek baru dari klien.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Freelancer — mengerjakan proyek lepas.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("[ Freelancer ]");
        base.InfoKaryawan();
    }
}

class Perusahaan
{
    private List<Karyawan> daftarKaryawan = new List<Karyawan>();

    public void TambahKaryawan(Karyawan karyawan)
    {
        daftarKaryawan.Add(karyawan);
        Console.WriteLine($"Karyawan '{karyawan.Nama}' berhasil ditambahkan.");
    }

    public void DaftarKaryawan()
    {
        Console.WriteLine("\nDAFTAR SELURUH KARYAWAN");
        foreach (var k in daftarKaryawan)
        {
            k.InfoKaryawan();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("SISTEM MANAJEMEN KARYAWAN - PBO C\n");

        Perusahaan perusahaan = new Perusahaan();

        Manager manager = new Manager("Budi Santoso", 15_000_000, 5_000_000);
        Staff staff = new Staff("Siti Rahayu", 8_000_000, 1_500_000);
        Magang magang = new Magang("Andi Pratama", 1_500_000, 3);
        Freelancer freelancer = new Freelancer("Rina Dewi", 5_000_000, 6);

        Console.WriteLine(" Menambahkan Karyawan ");
        perusahaan.TambahKaryawan(manager);
        perusahaan.TambahKaryawan(staff);
        perusahaan.TambahKaryawan(magang);
        perusahaan.TambahKaryawan(freelancer);

        perusahaan.DaftarKaryawan();

        Console.WriteLine("\n SOAL 1: Kerja() pada Manager & Freelancer");
        manager.Kerja();
        freelancer.Kerja();

        Console.WriteLine("\nSOAL 2: Memimpin() pada Manager");
        manager.Memimpin();

        Console.WriteLine("\nSOAL 3: Info Lengkap Manager");
        manager.InfoKaryawan();
        Console.WriteLine($"Akses langsung — Nama: {manager.Nama}, " +
                          $"Gaji: Rp {manager.Gaji:N0}, " +
                          $"Tunjangan: Rp {manager.Tunjangan:N0}, " +
                          $"Total: Rp {manager.HitungGajiTotal():N0}");

        Console.WriteLine("\n=SOAL 4: Belajar() pada Magang");
        magang.Belajar();
   
        Console.WriteLine("\nSOAL 5: Polymorphism — Karyawan = Staff ");
        Karyawan karyawanPoly = new Staff("Doni Saputra", 7_000_000, 1_200_000);
        karyawanPoly.Kerja();
 
        Console.WriteLine("\n SOAL 6: KESIMPULAN ");
        Console.WriteLine("Lihat jawaban tertulis di bawah.");

        Console.WriteLine("\n DEMONSTRASI POLYMORPHISM (Kerja() semua karyawan) ");
        List<Karyawan> semuaKaryawan = new List<Karyawan> { manager, staff, magang, freelancer };
        foreach (var k in semuaKaryawan)
        {
            k.Kerja(); 
        Console.WriteLine("\n METHOD KHUSUS TIAP SUBCLASS ");
        manager.Memimpin();
        staff.KerjakanTugas();
        magang.Belajar();
        magang.CekKontrak();
        freelancer.AmbilProyek();
        freelancer.CekKontrak();

        Console.WriteLine("\n[Program selesai. Tekan Enter untuk keluar...]");
        Console.ReadLine();
    }
}
