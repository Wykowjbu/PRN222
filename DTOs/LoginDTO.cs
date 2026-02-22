using System.ComponentModel.DataAnnotations;

namespace TravelManagementApp.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage ="Code ko dc de trong")]
        public string Code { get; set; } = null!;

        [Required(ErrorMessage ="Mat khau khogn dc de trong")]
        public string Password { get; set; } = null!;

    }
}
