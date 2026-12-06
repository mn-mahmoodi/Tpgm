using Core.Entities.WorkOrder;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.WorkOrder
{
    public class TicketDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public TicketCategory Category { get; set; }
        public string? CategoryName { get; set; }

        public TicketPriority Priority { get; set; }
        public string? PriorityName { get; set; }

        public TicketStatus Status { get; set; }
        public string? StatusName { get; set; }

        public DateTime? DueDate { get; set; }

        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }

        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }

        public int? CatalogId { get; set; }
        public string? CatalogTitle { get; set; }

        public string? Location { get; set; }

        public int? WorkOrderId { get; set; }
        public string? WorkOrderNumber { get; set; }

        public string? Resolution { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public DateTime? ClosedDate { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public string? OwnerOrgUnitName { get; set; }
    }

    public class TicketListDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public TicketCategory Category { get; set; }
        public string? CategoryName { get; set; }
        public TicketPriority Priority { get; set; }
        public string? PriorityName { get; set; }
        public TicketStatus Status { get; set; }
        public string? StatusName { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssignedToName { get; set; }
        public DateTime? DueDate { get; set; }
        public string? OwnerOrgUnitName { get; set; }
    }

    public class TicketCreateDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TicketCategory Category { get; set; } = TicketCategory.General;
        public TicketPriority Priority { get; set; } = TicketPriority.Low;

        public DateTime? DueDate { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public string? Location { get; set; }
        public int OwnerOrgUnitId { get; set; }
    }

    public class TicketUpdateDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TicketCategory Category { get; set; }
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; }

        public DateTime? DueDate { get; set; }
        public int? AssignedToId { get; set; }
        public int? AssetId { get; set; }
        public string? Location { get; set; }
        public string? Resolution { get; set; }
    }
}
