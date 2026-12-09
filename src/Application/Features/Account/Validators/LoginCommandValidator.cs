using Application.Features.Account.Commands.LoginUser;
using FluentValidation;

namespace Application.Features.Account.Validators;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("لطفا شماره همراه خود را وارد کنید");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("لطفا کلمه عبور خود را وارد کنید");
    }
}
