using Application.DTOs.WorkOrder;
using FluentValidation;

namespace Application.Validators.WorkOrder;

public class WorkOrderCreateDtoValidator : AbstractValidator<WorkOrderCreateDto>
{
    public WorkOrderCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AssetId).NotNull().When(x => x.CatalogId == null)
            .WithMessage("دارایی یا کاتالوگ الزامی است");
        RuleFor(x => x.ScheduledEnd).GreaterThanOrEqualTo(x => x.ScheduledStart)
            .When(x => x.ScheduledStart.HasValue && x.ScheduledEnd.HasValue)
            .WithMessage("پایان برنامه‌ریزی نمی‌تواند قبل از شروع باشد");
    }
}
