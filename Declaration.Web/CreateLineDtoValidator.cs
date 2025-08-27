using Declaration.Web.ApiClient;
using FluentValidation;

namespace Declaration.Web.Validators
{
    public class CreateLineDtoValidator : AbstractValidator<CreateLineDto>
    {
        public CreateLineDtoValidator()
        {
            RuleFor(x => x.NameLine).NotEmpty().WithMessage("Le nom de la ligne est requis.");
            RuleFor(x => x.Customer).NotEmpty().WithMessage("Le client est requis.");
            RuleFor(x => x.TeamLeader).NotEmpty().WithMessage("Le chef de ligne est requis.");
        }
    }
}