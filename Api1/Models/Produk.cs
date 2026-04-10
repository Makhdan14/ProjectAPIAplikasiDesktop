namespace Api1.Models
{
    public class Produk
    {
        public int id { get; set; }
        public string nama { get; set; }
        public string deskripsi { get; set; }
        public int stock { get; set; }
        public string harga { get; set; }
        public byte[] gambar { get; set; }
    }
}
