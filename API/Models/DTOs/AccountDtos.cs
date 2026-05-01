using System.ComponentModel.DataAnnotations;

namespace API.Models.DTOs
{
    public class AccountCreateDto
    {
        [Required(ErrorMessage = "Hesap adı zorunludur.")]
        [MaxLength(50, ErrorMessage = "Hesap adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; }
    }

    public class AccountUpdateDto
    {
        [Required(ErrorMessage = "Hesap adı zorunludur.")]
        [MaxLength(50, ErrorMessage = "Hesap adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; }
    }

    public class AccountResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}