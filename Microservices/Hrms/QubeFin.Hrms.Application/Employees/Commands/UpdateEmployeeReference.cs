using QubeFin.Core.Extensions;
﻿using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Hrms.Application.Employees.Models;
using QubeFin.Hrms.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Hrms.Application.Employees.Commands
{

    #region --- COMMAND ---
    public record UpdateEmployeeReferenceCommand(Guid Id, IReadOnlyList<ReferenceDetailRequest> ReferenceDetail, Guid LastModifiedBy) : IRequest<Result<string>>;
    #endregion

    #region --- VALIDATION ---
    public class UpdateEmployeeReferenceCommandValidator : AbstractValidator<UpdateEmployeeReferenceCommand>
    {
        public UpdateEmployeeReferenceCommandValidator()
        {
            RuleForEach(x => x.ReferenceDetail).ChildRules(reference =>
            {
                reference.RuleFor(x => x.EmployeeId).NotEmpty().WithMessage("Employee id is required.");
                reference.RuleFor(x => x.PersonName).NotEmpty().WithMessage("Person name is required.").MaximumLength(100).WithMessage("Person name must not exceed 100 characters.");
                reference.RuleFor(r => r.Mobile).NotEmpty().WithMessage("Mobile number is required.").Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid 10-digit mobile number.");

                reference.RuleFor(r => r.Email).Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").When(r => !string.IsNullOrWhiteSpace(r.Email)).WithMessage("Enter a valid email address.");
            });
        }
    }
    #endregion

    #region --- HANDLER ---
    internal sealed class UpdateEmployeeReferenceCommandHandler(IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork, QubeFinDataContext context)
        : IRequestHandler<UpdateEmployeeReferenceCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(UpdateEmployeeReferenceCommand request, CancellationToken cancellationToken)
        {
            var existingEmployee = await employeeRepository.GetByIdAsync(request.Id);
            if (existingEmployee == null)
            {
                return new ValidationError("Employee not exist given id.");
            }
            // 2. Project incoming requests directly into domain entity shapes
            var referenceEntityList = new List<TblEmployeeReference>();

            for (int i = 0; i < request.ReferenceDetail.Count; i++)
            {
                var req = request.ReferenceDetail[i];
                //int sequenceValue = i + 1;

                var referenceEntity = new TblEmployeeReference()
                {
                    Id = Guid.NewGuid(),
                    EmployeeId = request.Id,
                    PersonName = req.PersonName,
                    Mobile = req.Mobile,
                    Email = req.Email.NullIfBlank(),
                    Address = req.Address.NullIfBlank(),
                    Occupation = req.Occupation.NullIfBlank(),
                    HowDoYouKnow = req.HowDoYouKnow.NullIfBlank(),
                };


                referenceEntityList.Add(referenceEntity);
            }

            var referers = await context.TblEmployeeReferences.Where(m => m.EmployeeId == request.Id).ToListAsync(cancellationToken: cancellationToken);
            if (referers != null && referers.Count() > 0)
            {
                context.TblEmployeeReferences.RemoveRange(referers);
            }
            context.TblEmployeeReferences.AddRange(referenceEntityList);
            existingEmployee.SetModified(request.LastModifiedBy);
            await employeeRepository.UpdateAsync(existingEmployee);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok($"Employee reference information updated successfully for Name : {existingEmployee.PersonalInfo.FirstName} {existingEmployee.PersonalInfo.LastName}");
        }
    }
    #endregion
}
