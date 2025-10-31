using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Domain.Entities;

namespace Pulse8.Application.People.Commands.UpdatePeople;

public class UpdatePeopleCommandHandler : IRequestHandler<UpdatePeopleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdatePeopleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(UpdatePeopleCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<Guid>.Failure("User not authenticated or organization not found.");
        }

        var people = await _context.People
            .Include(p => p.Event)
            .FirstOrDefaultAsync(p => p.Id == request.Id && 
                                    p.Event.OrganizationId == _currentUserService.OrganizationId.Value, 
                                cancellationToken);

        if (people == null)
        {
            return Result<Guid>.Failure("People not found.");
        }

        // Verificar se já existe outra pessoa com o mesmo email na organização
        var existingPeople = await _context.People
            .Include(p => p.Event)
            .FirstOrDefaultAsync(p => p.Id != request.Id && 
                                    p.Email == request.Email && 
                                    p.Event.OrganizationId == _currentUserService.OrganizationId.Value, 
                                cancellationToken);

        if (existingPeople != null)
        {
            return Result<Guid>.Failure("A person with this email already exists in the organization.");
        }

        people.FirstName = request.FirstName;
        people.LastName = request.LastName;
        people.Email = request.Email;
        people.Phone = request.Phone;
        people.Document = request.Document;
        people.PixKey = request.PixKey;
        people.Address = request.Address;
        people.City = request.City;
        people.State = request.State;
        people.ZipCode = request.ZipCode;
        people.BirthDate = request.BirthDate;
        people.ProfilePicture = request.ProfilePicture;
        people.Role = request.Role;
        people.Status = Enum.Parse<PersonStatus>(request.Status, true);
        people.EventId = request.EventId;

        _context.People.Update(people);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(people.Id);
    }
}
