using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogCms.Models;

public class Makale
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık alanı zorunludur.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Başlık 5-200 karakter arasında olmalıdır.")]
    [Display(Name = "Başlık")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "İçerik alanı zorunludur.")]
    [StringLength(10000, MinimumLength = 20, ErrorMessage = "İçerik en az 20 karakter olmalıdır.")]
    [Display(Name = "İçerik")]
    [DataType(DataType.MultilineText)]
    public string Icerik { get; set; } = string.Empty;

    [Display(Name = "Yayın Tarihi")]
    [DataType(DataType.Date)]
    public DateTime YayinTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Yazar seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir yazar seçiniz.")]
    [Display(Name = "Yazar")]
    public int YazarId { get; set; }

    [ForeignKey(nameof(YazarId))]
    public Yazar? Yazar { get; set; }

    public ICollection<Yorum> Yorumlar { get; set; } = new List<Yorum>();
}
