using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceChecklistDto : BaseDto
    {
        public string Text { get; set; } = string.Empty;
        public int InputTypeId { get; set; }
        public string? InputTypeName { get; set; }

        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public bool IsRequired { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class MaintenanceChecklistCreateDto
    {
        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        public int InputTypeId { get; set; }
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public bool IsRequired { get; set; } = true;
        public int SortOrder { get; set; }
    }

    public class MaintenanceChecklistResultDto : BaseDto
    {
        public int MaintenanceChecklistId { get; set; }
        public string? ChecklistText { get; set; }

        public bool? BooleanValue { get; set; }
        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }
        public string? Note { get; set; }
    }

    public class MaintenanceChecklistResultCreateDto
    {
        public int MaintenanceChecklistId { get; set; }
        public bool? BooleanValue { get; set; }
        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }
        public string? Note { get; set; }
    }
}
