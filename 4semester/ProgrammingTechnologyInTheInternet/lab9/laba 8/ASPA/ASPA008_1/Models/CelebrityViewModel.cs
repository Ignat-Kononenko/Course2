using System.ComponentModel.DataAnnotations;
namespace ASPA008_1.Models
{
    public class CelebrityViewModel
    {
        [Required(ErrorMessage = "Полное имя обязательно")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Национальность обязательна")]
        public string Nationality { get; set; }

        [Required(ErrorMessage = "Фото обязательно")]
        public IFormFile Upload { get; set; }

        public bool IsCorrect { get; set; } = false;
    }
}
