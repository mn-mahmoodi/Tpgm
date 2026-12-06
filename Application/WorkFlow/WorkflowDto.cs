using Application.DTOs;
using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.WorkFlow
{
    namespace Application.DTOs.Workflow
    {
        public class WorkflowDefinitionDto : BaseDto
        {
            public string Name { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public string? Description { get; set; }

            public DocumentType DocumentType { get; set; }
            public string? DocumentTypeName { get; set; }

            public bool IsActive { get; set; }
            public int? DefaultPriority { get; set; }

            public List<WorkflowStepDto> Steps { get; set; } = new();
        }

        public class WorkflowDefinitionListDto : BaseDto
        {
            public string Name { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public DocumentType DocumentType { get; set; }
            public string? DocumentTypeName { get; set; }
            public bool IsActive { get; set; }
        }

        public class WorkflowDefinitionCreateDto
        {
            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            public string Title { get; set; } = string.Empty;

            public string? Description { get; set; }
            public DocumentType DocumentType { get; set; }
            public int? DefaultPriority { get; set; }
        }

        public class WorkflowStepDto : BaseDto
        {
            public int WorkflowDefinitionId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public int StepOrder { get; set; }
            public int? ParentStepId { get; set; }
            public string? EntryCondition { get; set; }
            public bool IsParallel { get; set; }
            public int? TimeoutHours { get; set; }
        }

        public class WorkflowInstanceDto : BaseDto
        {
            public int WorkflowDefinitionId { get; set; }
            public string? WorkflowDefinitionTitle { get; set; }

            public int DocumentId { get; set; }
            public int DocumentTypeId { get; set; }
            public string? DocumentTypeName { get; set; }

            public WorkflowInstanceStatus Status { get; set; }
            public string? StatusName { get; set; }

            public DateTime? StartedDate { get; set; }
            public DateTime? CompletedDate { get; set; }

            public List<WorkflowTaskDto> Tasks { get; set; } = new();
        }

        public class WorkflowTaskDto : BaseDto
        {
            public int WorkflowInstanceId { get; set; }
            public int WorkflowStepId { get; set; }
            public string? StepName { get; set; }

            public WorkflowTaskStatus Status { get; set; }
            public string? StatusName { get; set; }

            public int? AssignedToId { get; set; }
            public string? AssignedToName { get; set; }

            public DateTime? StartedDate { get; set; }
            public DateTime? CompletedDate { get; set; }

            public WorkflowActionType? ActionType { get; set; }
            public string? ActionTypeName { get; set; }
            public string? ActionComment { get; set; }
        }
    }
}
