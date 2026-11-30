using System.ComponentModel.DataAnnotations;

namespace HotelProject.WebUI.Dtos.RegisterDto
{
    public class CreateNewUserDto
    {
        [Required(ErrorMessage ="İsim alanı zorunlu")]
        [StringLength(20,ErrorMessage ="İsim en fazla {1} karekter olabilir")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyadı alanı zorunlu")]
        [StringLength(30, ErrorMessage = "Soyisim en fazla {1} karekter olabilir")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Kullanıcı adı  zorunlu")]
        [StringLength(15, ErrorMessage = "İsim en fazla {1} karekter olabilir")]
        public string UserName { get; set; }
        [Display(Name = "Email")]
        [Required(ErrorMessage = "{0}  zorunlu")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Şifre zorunlu")]
        [StringLength(100, ErrorMessage = "Şifre en fazla {0} karekter olabilir")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Şifre tekrarı zorunlu")]
        [Compare("Password",ErrorMessage ="Şifreler uyuşmuyor")]
        public string ConfirmPassword { get; set; }
    }
}
