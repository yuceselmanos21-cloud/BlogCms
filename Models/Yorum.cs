using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogCms.Models;

public class Yorum
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Yorumcu adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Yorumcu adı 2-100 karakter arasında olmalıdır.")]
    [Display(Name = "Yorumcu Adı")]
    public string YorumcuAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yorum metni zorunludur.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Yorum 5-1000 karakter arasında olmalıdır.")]
    [Display(Name = "Yorum Metni")]
    [DataType(DataType.MultilineText)]
    public string Metin { get; set; } = string.Empty;

    [Display(Name = "Tarih")]
    [DataType(DataType.DateTime)]
    public DateTime Tarih { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Makale seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir makale seçiniz.")]
    [Display(Name = "Makale")]
    public int MakaleId { get; set; }

    [ForeignKey(nameof(MakaleId))]
    public Makale? Makale { get; set; }
}
