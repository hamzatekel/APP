using System.ComponentModel.DataAnnotations;

namespace API.Models.DTOs
{
    public class TransactionCreateDto
    {
        [Required(ErrorMessage = "Hesap seçimi zorunludur.")]
        public Guid AccountId { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateTime Date { get; set; }

        [MaxLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
        public string Description { get; set; }
    }

    public class TransactionUpdateDto
    {
        [Required(ErrorMessage = "Hesap seçimi zorunludur.")]
        public Guid AccountId { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateTime Date { get; set; }

        [MaxLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
        public string Description { get; set; }
    }

    public class TransactionResponseDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string AccountName { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}