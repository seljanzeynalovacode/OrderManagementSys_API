using System.ComponentModel.DataAnnotations;

namespace OrderManagmentSys.BLL.DTOs
{
    public record UserDto : BaseDto

    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Username should be between 3-20")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Şifrə boş buraxıla bilməz.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password should be at least 6 characters")]
        public string Email { get; set; }
    }
}
