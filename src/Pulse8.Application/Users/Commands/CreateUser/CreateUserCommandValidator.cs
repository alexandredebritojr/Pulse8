using FluentValidation;

namespace Pulse8.Application.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(100).WithMessage("Nome não pode exceder 100 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Sobrenome é obrigatório.")
            .MaximumLength(100).WithMessage("Sobrenome não pode exceder 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório.")
            .EmailAddress().WithMessage("Email deve ter um formato válido.")
            .MaximumLength(100).WithMessage("Email não pode exceder 100 caracteres.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Senha é obrigatória.")
            .MinimumLength(6).WithMessage("Senha deve ter pelo menos 6 caracteres.")
            .MaximumLength(100).WithMessage("Senha não pode exceder 100 caracteres.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefone é obrigatório.")
            .MaximumLength(20).WithMessage("Telefone não pode exceder 20 caracteres.");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("Documento é obrigatório.")
            .MaximumLength(20).WithMessage("Documento não pode exceder 20 caracteres.");

        RuleFor(x => x.OrganizationId)
            .NotEmpty().WithMessage("Organização é obrigatória.");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role é obrigatório.");
    }
}

