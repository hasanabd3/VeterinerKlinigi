namespace VeterinerKlinigi.DTOs
{
    public class AsiDto
    {
        public int Id { get; set; }

        public string? HayvanAdi { get; set; }

        public string AsiAdi { get; set; } = string.Empty;

        public DateTime AsiTarihi { get; set; }

        public DateTime SonrakiDozTarihi { get; set; }
    }
}