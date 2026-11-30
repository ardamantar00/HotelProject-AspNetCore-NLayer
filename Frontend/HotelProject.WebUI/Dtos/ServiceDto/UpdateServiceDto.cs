using System.ComponentModel.DataAnnotations;

namespace HotelProject.WebUI.Dtos.ServiceDto
{
    public class UpdateServiceDto
    {
        public int ServiceID { get; set; }
        public string ServiceIcon { get; set; }
        [Required(ErrorMessage = "Hizmet başlığı giriniz.")]
        [StringLength(100, ErrorMessage = "Hizmet başlığı en fazla {0} karakter olmalı.")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Hizmet açıklaması giriniz.")]
        [StringLength(500, ErrorMessage = "Hizmet başlığı en fazla {0} karakter olmalı.")]

        public string Description { get; set; }
    }
}
