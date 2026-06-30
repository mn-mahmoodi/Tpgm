using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace Infrastructure.Repositories
{
    public class AttachmentRepository : BaseRepository<AttachmentEntity, int>, IAttachmentRepository
    {
        public AttachmentRepository(AppDbContext context)
            : base(context) { }

        public async Task<IEnumerable<AttachmentEntity>> GetByReferenceIdAsync(ReferenceType referenceType, int referenceId)
        {
            return await _dbSet
                .Where(a => a.ReferenceTypeId == (int)referenceType && a.ReferenceId == referenceId && !a.IsDeleted)
                .ToListAsync();
        }

    }
}