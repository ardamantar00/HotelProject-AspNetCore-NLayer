using FluentValidation;
using HotelProject.EntityLayer.Concrete;
using HotelProject.WebUI.Dtos.GuestDto;

namespace HotelProject.WebUI.ValidationRules.GuestValidationRules
{
    public class CreateGuestValidator:AbstractValidator<CreateGuestDto>
    {
        public CreateGuestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("İsim alanı boş geçilemez");
            RuleFor(x => x.Surname).NotEmpty().WithMessage("Soyisim alanı boş geçilemez");
            RuleFor(x => x.City).NotEmpty().WithMessage("Şehir alanı boş geçilemez");

            RuleFor(x => x.Name).MinimumLength(3).WithMessage("En az 3 karekter veri girişi yapınız");
            RuleFor(x => x.Surname).MinimumLength(3).WithMessage("En az 3 karekter veri girişi yapınız");
            RuleFor(x => x.City).MinimumLength(3).WithMessage("En az 3 karekter veri girişi yapınız");

            RuleFor(x => x.Name).MaximumLength(20).WithMessage("En fazla 20 karekter veri girişi yapınız");
            RuleFor(x => x.Surname).MaximumLength(20).WithMessage("En fazla 20 karekter veri girişi yapınız");
            RuleFor(x => x.City).MaximumLength(20).WithMessage("En fazla 20  karekter veri girişi yapınız");
        }
    }
}