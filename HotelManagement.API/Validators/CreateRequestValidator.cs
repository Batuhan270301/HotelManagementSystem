
using FluentValidation;
using HotelManagement.API.DTOs;

namespace HotelManagement.API.Validators
{
    public class CreateRequestValidator : AbstractValidator<CreateRequestDto>
    {
        public CreateRequestValidator()
        {
            RuleFor(x => x.RequestType)
                .NotEmpty()
                .WithMessage("Talep türü boş bırakılamaz.")
                .Must(x => x == "Temizlik" ||
                           x == "Teknik Destek" ||
                           x == "İkram")
                .WithMessage("Geçersiz talep türü.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Açıklama boş bırakılamaz.")
                .MinimumLength(10)
                .WithMessage("Açıklama en az 10 karakter olmalıdır.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Açıklama en fazla 500 karakter olabilir.");
        }
    }
}
