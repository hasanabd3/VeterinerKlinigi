namespace VeterinerKlinigi.Models
{
    public class UyePanelViewModel
    {
        public int HayvanSayisi { get; set; }

        public int AsiSayisi { get; set; }

        public int YaklasanAsiSayisi { get; set; }

        public List<EvcilHayvan> Hayvanlar { get; set; }
            = new List<EvcilHayvan>();

        public List<AsiKaydi> YaklasanAsilar { get; set; }
            = new List<AsiKaydi>();
    }
}