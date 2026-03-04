using System.ComponentModel.DataAnnotations;

namespace TravelManagementApp.DTOs
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Vui lòng nhập mã code")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Code phải từ 3-20 ký tự")]
        [Display(Name = "Mã Code")]
        public string Code { get; set; } = null!;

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

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
