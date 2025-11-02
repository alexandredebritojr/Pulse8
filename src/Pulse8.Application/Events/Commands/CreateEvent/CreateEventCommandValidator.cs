using FluentValidation;

namespace Pulse8.Application.Events.Commands.CreateEvent;

public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Event name is required.")
            .MaximumLength(200).WithMessage("Event name cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Event description is required.")
            .MaximumLength(1000).WithMessage("Event description cannot exceed 1000 characters.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Event location is required.")
            .MaximumLength(200).WithMessage("Event location cannot exceed 200 characters.");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Event capacity must be greater than 0.")
            .When(x => x.Capacity.HasValue);

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Event start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("Event end date is required.")
            .GreaterThan(x => x.StartDate).WithMessage("Event end date must be after start date.");

        RuleFor(x => x.TicketPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Ticket price cannot be negative.")
            .When(x => x.TicketPrice.HasValue);

        RuleFor(x => x.TotalBudget)
            .GreaterThanOrEqualTo(0).WithMessage("Total budget cannot be negative.")
            .When(x => x.TotalBudget.HasValue);
    }
}

