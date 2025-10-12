namespace dotnet_crud_api.Models.Entities
{
    public class Kategori
    {
        public int Id { get; set; }
        public string Nama { get; set; }

        // Relasi ke Produk
        public ICollection<Produk> Produks { get; set; }
    }
}
