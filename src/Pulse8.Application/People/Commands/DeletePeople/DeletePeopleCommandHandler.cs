using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;

namespace Pulse8.Application.People.Commands.DeletePeople;

public class DeletePeopleCommandHandler : IRequestHandler<DeletePeopleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeletePeopleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(DeletePeopleCommand request, CancellationToken cancellationToken)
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

        _context.People.Remove(people);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(people.Id);
    }
}
