using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Введите автора")]
        public string Author { get; set; } = "";
        
        [Required(ErrorMessage = "Введите дату")]
        [DataType(DataType.Date)]
        public DateTime? LastTakeDate { get; set; }

        [Required(ErrorMessage = "Введите ФИО")]
        public string ReaderName { get; set; } = "";

        public bool IsTaken { get; set; }
    }
}