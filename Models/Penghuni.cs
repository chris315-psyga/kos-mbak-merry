namespace KosMbakMerry.Models
{
    public class Penghuni
    {
        public int Id {get; set; }
        public String Nama {get; set; } ="";
        public String NoHp {get; set; } ="";
        public DateTime TanggalMasuk {get; set; } = DateTime.Today;
        public int Pembayaran {get; set; }
        public int KamarId {get; set;}
        public Kamar? Kamar {get; set; }
    }
}