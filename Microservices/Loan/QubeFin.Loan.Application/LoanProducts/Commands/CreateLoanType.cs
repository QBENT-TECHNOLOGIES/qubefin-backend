using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Loan;
using System;
using System.Collections.Generic;
using System.Text;

namespace QubeFin.Loan.Application.LoanProducts.Commands;

#region -- COMMAND --
public record CreateLoanTypeCommand(string name, string alias, bool isActive, Guid CreatedBy) : IRequest<Result<string>>;
#endregion
#region -- VALIDATION --
internal sealed class CreateLoanTypeCommandValidator : AbstractValidator<CreateLoanTypeCommand>
{
    public CreateLoanTypeCommandValidator()
    {
        RuleFor(v => v.name).NotEmpty().WithMessage("Loan type name is required").MaximumLength(100).WithMessage("Loan type name cannot exceed 100 characters.");
        RuleFor(v => v.alias).NotEmpty().WithMessage("Alias is required").MaximumLength(20).WithMessage("Alias cannot exceed 20 characters.");
    }
}
#endregion

#region -- HANDLER --
internal sealed class CreateLoanTypeCommandHandler(ILoanProductRepository loanProductRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateLoanTypeCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateLoanTypeCommand request, CancellationToken cancellationToken)
    {
      if (await loanProductRepository.ExistsAnyLoanTypeAsync(request.name, request.alias))
        {
            return new ValidationError("A Loan Type With the Same Name Or Alias Already Exists.");
        }

        var loanType = LoanType.Create(
            id: Guid.NewGuid(),
            name: request.name,
            alias: request.alias,
            isActive: request.isActive,
            createdBy: request.CreatedBy);
        await loanProductRepository.AddLoanTypeAsync(loanType);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok($"Loan Type '{request.name}' created successfully.");
    }
   
}
#endregion