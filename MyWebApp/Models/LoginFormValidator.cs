
using FluentValidation;


namespace MyWebApp.Models

{
    public class LoginFormValidator : AbstractValidator<LoginViewModel>
    {
        public LoginFormValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Поле не должно быть пустым");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Поле не должно быть пустым");
        }

    }
}
