using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class WorkflowDefinitionConfiguration : IEntityTypeConfiguration<WorkflowDefinitionEntity>
    {
        public void Configure(EntityTypeBuilder<WorkflowDefinitionEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(1000);

            builder.HasIndex(e => e.DocumentTypeId);
            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(e => e.Name);

            builder.HasOne(e => e.DocumentType)
                .WithMany()
                .HasForeignKey(e => e.DocumentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Steps)
                .WithOne(s => s.Definition)
                .HasForeignKey(s => s.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Instances)
                .WithOne(i => i.Definition)
                .HasForeignKey(i => i.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStepEntity>
    {
        public void Configure(EntityTypeBuilder<WorkflowStepEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.EntryCondition).HasMaxLength(500);

            builder.HasIndex(e => e.WorkflowDefinitionId);
            builder.HasIndex(e => e.ParentStepId);
            builder.HasIndex(e => e.RequiredRoleId);
            builder.HasIndex(e => e.RequiredClaimId);
            builder.HasIndex(e => e.StepOrder);

            builder.HasOne(e => e.Definition)
                .WithMany(d => d.Steps)
                .HasForeignKey(e => e.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ParentStep)
                .WithMany(s => s.ChildSteps)
                .HasForeignKey(e => e.ParentStepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.RequiredRole)
                .WithMany()
                .HasForeignKey(e => e.RequiredRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.RequiredClaim)
                .WithMany()
                .HasForeignKey(e => e.RequiredClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Transitions)
                .WithOne(t => t.FromStep)
                .HasForeignKey(t => t.FromStepId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkflowTransitionConfiguration : IEntityTypeConfiguration<WorkflowTransitionEntity>
    {
        public void Configure(EntityTypeBuilder<WorkflowTransitionEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ConditionExpression).HasMaxLength(500);
            builder.Property(e => e.Label).HasMaxLength(100);

            builder.HasIndex(e => e.FromStepId);
            builder.HasIndex(e => e.ToStepId);
            builder.HasIndex(e => e.Priority);

            builder.HasOne(e => e.FromStep)
                .WithMany(s => s.Transitions)
                .HasForeignKey(e => e.FromStepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ToStep)
                .WithMany()
                .HasForeignKey(e => e.ToStepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkflowInstanceConfiguration : IEntityTypeConfiguration<WorkflowInstanceEntity>
    {
        public void Configure(EntityTypeBuilder<WorkflowInstanceEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.WorkflowDefinitionId);
            builder.HasIndex(e => e.DocumentId);
            builder.HasIndex(e => e.DocumentTypeId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.ParentWorkflowInstanceId);

            builder.HasOne(e => e.Definition)
                .WithMany(d => d.Instances)
                .HasForeignKey(e => e.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ParentInstance)
                .WithMany(i => i.ChildInstances)
                .HasForeignKey(e => e.ParentWorkflowInstanceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Tasks)
                .WithOne(t => t.Instance)
                .HasForeignKey(t => t.WorkflowInstanceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkflowTaskConfiguration : IEntityTypeConfiguration<WorkflowTaskEntity>
    {
        public void Configure(EntityTypeBuilder<WorkflowTaskEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ActionComment).HasMaxLength(1000);

            builder.HasIndex(e => e.WorkflowInstanceId);
            builder.HasIndex(e => e.WorkflowStepId);
            builder.HasIndex(e => e.StatusId);
            builder.HasIndex(e => e.AssignedToId);
            builder.HasIndex(e => e.RequiredRoleId);
            builder.HasIndex(e => e.ParentTaskId);
            builder.HasIndex(e => e.ActionById);

            builder.HasOne(e => e.Instance)
                .WithMany(i => i.Tasks)
                .HasForeignKey(e => e.WorkflowInstanceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Step)
                .WithMany(s => s.Tasks)
                .HasForeignKey(e => e.WorkflowStepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Status)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AssignedTo)
                .WithMany()
                .HasForeignKey(e => e.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.RequiredRole)
                .WithMany()
                .HasForeignKey(e => e.RequiredRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ParentTask)
                .WithMany(t => t.ChildTasks)
                .HasForeignKey(e => e.ParentTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ActionBy)
                .WithMany()
                .HasForeignKey(e => e.ActionById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ActionType)
                .WithMany()
                .HasForeignKey(e => e.ActionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Actions)
                .WithOne(a => a.Task)
                .HasForeignKey(a => a.WorkflowTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }

    public class WorkflowActionConfiguration : IEntityTypeConfiguration<WorkflowActionEntity>
    {
        public void Configure(EntityTypeBuilder<WorkflowActionEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Comment).HasMaxLength(2000);
            builder.Property(e => e.Metadata).HasMaxLength(2000);

            builder.HasIndex(e => e.WorkflowTaskId);
            builder.HasIndex(e => e.ActionTypeId);
            builder.HasIndex(e => e.ActionById);

            builder.HasOne(e => e.Task)
                .WithMany(t => t.Actions)
                .HasForeignKey(e => e.WorkflowTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ActionType)
                .WithMany()
                .HasForeignKey(e => e.ActionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ActionBy)
                .WithMany()
                .HasForeignKey(e => e.ActionById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}