using MediatR;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.People.Commands.CreatePeople;

public record CreatePeopleCommand : IRequest<Result<Guid>>
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
    public string? PixKey { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? ProfilePicture { get; init; }
    public string? Role { get; init; }
    public string Status { get; init; } = "Active";
    public Guid EventId { get; init; }
}
