using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PeopleRepository : IPeopleRepository
    {
        private readonly AppDbContext _context;
        public PeopleRepository(AppDbContext context) => _context = context;

        public async Task<PeopleEntity?> GetPeopleByUserIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.People)
                .FirstOrDefaultAsync(u => u.Id == userId);
            return user?.People;
        }

        public async Task<PeopleEntity> CreatePeopleAsync(PeopleEntity people)
        {
            _context.People.Add(people);
            await _context.SaveChangesAsync();
            return people;
        }

        public async Task DeletePeopleAsync(PeopleEntity people)
        {
            _context.People.Remove(people);
            await _context.SaveChangesAsync();
        }
    }
}