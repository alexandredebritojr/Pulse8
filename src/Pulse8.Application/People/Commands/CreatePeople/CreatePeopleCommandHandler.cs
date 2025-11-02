using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.People.Commands.CreatePeople;

public class CreatePeopleCommandHandler : IRequestHandler<CreatePeopleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreatePeopleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreatePeopleCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        // Verificar se o evento existe e pertence à organização
        var @event = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == request.EventId && 
                                    e.OrganizationId == _currentUserService.OrganizationId.Value, 
                                cancellationToken);

        if (@event == null)
        {
            return Result<Guid>.Failure("Event not found.");
        }

        // Verificar se já existe uma pessoa com o mesmo email na organização
        var existingPeople = await _context.People
            .Include(p => p.Event)
            .FirstOrDefaultAsync(p => p.Email == request.Email && 
                                    p.Event.OrganizationId == _currentUserService.OrganizationId.Value, 
                                cancellationToken);

        if (existingPeople != null)
        {
            return Result<Guid>.Failure("A person with this email already exists in the organization.");
        }

        var people = new Person
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Document = request.Document,
            PixKey = request.PixKey,
            Address = request.Address,
            City = request.City,
            State = request.State,
            ZipCode = request.ZipCode,
            BirthDate = request.BirthDate,
            ProfilePicture = request.ProfilePicture,
            Role = request.Role,
            Status = string.IsNullOrWhiteSpace(request.Status) || !Enum.TryParse<PersonStatus>(request.Status, true, out var parsedStatus) 
                ? PersonStatus.Active 
                : parsedStatus,
            OrganizationId = _currentUserService.OrganizationId.Value,
            EventId = request.EventId
        };

        _context.People.Add(people);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(people.Id);
    }
}
