using MediatR;
using Microsoft.EntityFrameworkCore;
using Pulse8.Application.Common.Interfaces;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Suppliers.Queries.GetSuppliers;

namespace Pulse8.Application.Suppliers.Queries.GetSupplierById;

public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, Result<SupplierDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetSupplierByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<SupplierDto>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.OrganizationId == null)
        {
            return Result<SupplierDto>.Failure("User not authenticated or organization not found.");
        }

        var supplier = await _context.Suppliers
            .Include(s => s.Organization)
            .Where(s => s.Id == request.Id && 
                       s.OrganizationId == _currentUserService.OrganizationId.Value)
            .Select(s => new SupplierDto
            {
                Id = s.Id,
                Name = s.Name,
                Document = s.Document,
                Email = s.Email,
                Phone = s.Phone,
                Address = s.Address,
                City = s.City,
                State = s.State,
                ZipCode = s.ZipCode,
                PixKey = s.PixKey,
                BankAccount = s.BankAccount,
                Notes = s.Notes,
                Status = s.Status,
                OrganizationId = s.OrganizationId,
                OrganizationName = s.Organization.Name,
                ExpenseCount = 0,
                TotalExpenseAmount = 0
            })
            .FirstOrDefaultAsync(cancellationToken);

        return Result<SupplierDto>.Success(supplier);
    }
}
