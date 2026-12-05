using System.ComponentModel.DataAnnotations;

namespace Library.Entities.Entities.DTO
{
    public class RegisterAuthorRequest
    {
        [Required(ErrorMessage = "Ensure you input User name")]
        [MaxLength(30, ErrorMessage = "Maximum length for the Name is 30 characters.")]
        public string Username { get; set; }
    }
}