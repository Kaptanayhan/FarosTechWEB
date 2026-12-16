namespace G_Office.Blazor.Server.Models
{
    public class KpiCardModel
    {
        public string Title { get; set; }         // Örn: "Aktif Görevler"
        public string DataTitle { get; set; }     // Örn: "Tamamlanmayı Bekleyen"
        public object Value { get; set; }         // Dinamik Hesaplanan Veri (12, 1.500 TL, %85 vb.)
        public string Theme { get; set; } = "primary"; // primary, success, danger, warning, info
        public string IconCss { get; set; }       // Örn: "fa-solid fa-check-circle" (Opsiyonel)
    }
}