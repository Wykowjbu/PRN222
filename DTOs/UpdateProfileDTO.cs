using System.ComponentModel.DataAnnotations;

namespace TravelManagementApp.DTOs
{
    public class UpdateProfileDTO
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100, ErrorMessage = "Tên tối đa 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string Fullname { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Range(1, 120, ErrorMessage = "Tuổi phải từ 1-120")]
        [Display(Name = "Tuổi")]
        public int? Age { get; set; }
    }
}
