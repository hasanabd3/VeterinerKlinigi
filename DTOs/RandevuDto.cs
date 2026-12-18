namespace VeterinerKlinigi.DTOs
{
    public class RandevuDto
    {
        public int Id { get; set; }
        public string EvcilHayvan { get; set; } = string.Empty;
        public string Veteriner { get; set; } = string.Empty;
        public string Hizmet { get; set; } = string.Empty;
        public DateTime TarihSaat { get; set; }
        public int Sure { get; set; }
        public decimal Ucret { get; set; }
        public string Durum { get; set; } = string.Empty;
    }
}