namespace Api1.Models
{
    public class Sales
    {
        public int id { get; set; }
        public string? nama { get; set; }
        public string? harga { get; set; }
        public int? qty { get; set; }
        public int? id_produk { get; set; }
        public DateTime? tanggal { get; set; }
        public int? jumlah { get; set; }
    }
}
