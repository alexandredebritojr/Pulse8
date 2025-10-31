using FluentValidation;

namespace Pulse8.Application.Organizations.Commands.CreateOrganization;

public class CreateOrganizationCommandValidator : AbstractValidator<CreateOrganizationCommand>
{
    public CreateOrganizationCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome da organização é obrigatório.")
            .MaximumLength(200).WithMessage("Nome da organização não pode exceder 200 caracteres.");

        RuleFor(x => x.Cnpj)
            .NotEmpty().WithMessage("CNPJ é obrigatório.")
            .Matches(@"^\d{2}\.\d{3}\.\d{3}\/\d{4}\-\d{2}$").WithMessage("CNPJ deve estar no formato 00.000.000/0000-00.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Endereço é obrigatório.")
            .MaximumLength(300).WithMessage("Endereço não pode exceder 300 caracteres.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("Cidade é obrigatória.")
            .MaximumLength(100).WithMessage("Cidade não pode exceder 100 caracteres.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("Estado é obrigatório.")
            .Length(2).WithMessage("Estado deve ter 2 caracteres.");

        RuleFor(x => x.ZipCode)
            .NotEmpty().WithMessage("CEP é obrigatório.")
            .Matches(@"^\d{5}\-\d{3}$").WithMessage("CEP deve estar no formato 00000-000.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefone é obrigatório.")
            .MaximumLength(20).WithMessage("Telefone não pode exceder 20 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório.")
            .EmailAddress().WithMessage("Email deve ter um formato válido.")
            .MaximumLength(100).WithMessage("Email não pode exceder 100 caracteres.");
    }
}

