using DocumentManagemenet.UserDomain.Libraries.Entities;

using FluentValidation;

namespace DocumentManagemenet.UserDomain.Repositories.Validators;

public class UsersValidator : AbstractValidator<UsersEntity>
{
    public UsersValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Ünvan zorunludur")
            .MaximumLength(20).WithMessage("Ünvan en fazla 20 karakter olabilir");

        RuleFor(x => x.NameSurname)
            .NotEmpty().WithMessage("Ad Soyad zorunludur")
            .MaximumLength(150).WithMessage("Ad Soyad en fazla 150 karakter olabilir");

        RuleFor(x => x.GsmNo)
            .NotEmpty().WithMessage("GSM numarası zorunludur")
            .Matches(@"^(\+90|0)?5\d{9}$").WithMessage("Geçerli bir GSM numarası giriniz");

        RuleFor(x => x.EMail)
            .NotEmpty().WithMessage("E-posta adresi zorunludur")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz")
            .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir");

        RuleFor(x => x.UserRole)
            .IsInEnum().WithMessage("Geçerli bir kullanıcı rolü seçiniz");
    }
}