using System;
using System.Collections.Generic;

namespace OOPFood
{
    public class RiwayatPesanan
    {
        private string kategoriPaket;
        private int jumlahPorsi;
        private string tanggalPesan;

        public RiwayatPesanan(string kategoriPaket, int jumlahPorsi, string tanggalPesan)
        {
            this.kategoriPaket = kategoriPaket;
            this.jumlahPorsi = jumlahPorsi;
            this.tanggalPesan = tanggalPesan;
        }

        public string GetFormatRiwayat(int nomor)
        {
            return $"{nomor}. {kategoriPaket} | {jumlahPorsi} porsi | {tanggalPesan}";
        }
    }

    public abstract class PesananMakanan
    {
        private string namaPemesan;
        private string nomorMeja;
        private string menuUtama;
        private List<RiwayatPesanan> daftarRiwayat = new List<RiwayatPesanan>();

        public string NamaPemesan
        {
            get { return namaPemesan; }
            set { namaPemesan = value; }
        }

        public string NomorMeja
        {
            get { return nomorMeja; }
            set { nomorMeja = value; }
        }

        public string MenuUtama
        {
            get { return menuUtama; }
            set { menuUtama = value; }
        }

        public PesananMakanan(string namaPemesan, string nomorMeja, string menuUtama)
        {
            this.namaPemesan = namaPemesan;
            this.nomorMeja = nomorMeja;
            this.menuUtama = menuUtama;
        }

        public abstract double HitungTotalBill();

        public virtual void TampilInfo()
        {
            Console.WriteLine($"Pemesan: {namaPemesan} | Meja: {nomorMeja} | Menu: {menuUtama}");
            Console.WriteLine($"Total Bill: Rp {HitungTotalBill()}");
        }

        public void TambahPesanan(string kategori, int jumlahPorsi, string tanggal)
        {
            RiwayatPesanan riwayatBaru = new RiwayatPesanan(kategori, jumlahPorsi, tanggal);
            daftarRiwayat.Add(riwayatBaru);
        }

        public void CetakRiwayat()
        {
            int no = 1;
            foreach (var riwayat in daftarRiwayat)
            {
                Console.WriteLine(riwayat.GetFormatRiwayat(no));
                no++;
            }
        }
    }

    public class PaketHemat : PesananMakanan
    {
        private double hargaPerPorsi;
        private int jumlahPorsi;

        public PaketHemat(string namaPemesan, string nomorMeja, string menuUtama, double hargaPerPorsi, int jumlahPorsi, string tanggal)
            : base(namaPemesan, nomorMeja, menuUtama)
        {
            this.hargaPerPorsi = hargaPerPorsi;
            this.jumlahPorsi = jumlahPorsi;
            TambahPesanan("Hemat", jumlahPorsi, tanggal);
        }

        public override double HitungTotalBill()
        {
            return jumlahPorsi * hargaPerPorsi;
        }
    }

    public class PaketPrasmanan : PesananMakanan
    {
        private double hargaPerPorsi;
        private double biayaService;
        private int jumlahPorsi;

        public PaketPrasmanan(string namaPemesan, string nomorMeja, string menuUtama, double hargaPerPorsi, int jumlahPorsi, double biayaService, string tanggal)
            : base(namaPemesan, nomorMeja, menuUtama)
        {
            this.hargaPerPorsi = hargaPerPorsi;
            this.jumlahPorsi = jumlahPorsi;
            this.biayaService = biayaService;
            TambahPesanan("Prasmanan", jumlahPorsi, tanggal);
        }

        public override double HitungTotalBill()
        {
            return (jumlahPorsi * hargaPerPorsi) + biayaService;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            PaketPrasmanan pesananRini = new PaketPrasmanan(
                namaPemesan: "Rini",
                nomorMeja: "M05",
                menuUtama: "Ayam Bakar",
                hargaPerPorsi: 30000,
                jumlahPorsi: 5,
                biayaService: 40000,
                tanggal: "13-10-2025"
            );

            pesananRini.TampilInfo();
            pesananRini.CetakRiwayat();

            Console.ReadLine();
        }
    }
}