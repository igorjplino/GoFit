using GoFit.Application.EntitiesActions.Exercises.Queries;
using GoFit.Application.Interfaces;
using GoFit.Application.Models;
using GoFit.Domain.Entities;
using GoFit.Infrastructure.Contexts;
using GoFit.Infrastructure.Contexts.GoFitDb;
using Microsoft.EntityFrameworkCore;

namespace GoFit.Infrastructure.Repositories;
public class ExerciseRepository : BaseRepository<Exercise>, IExerciseRepository
{
    public ExerciseRepository(GoFitDbContext context)
        : base(context)
    { }

    public async Task<Exercise?> GetByNameAsync(string name)
    {
        return await Context.Set<Exercise>().FirstOrDefaultAsync(x => x.Name == name);
    }

    public async Task<bool> IsUsedInWorkoutsAsync(Guid exerciseId)
    {
        return await Context.WorkoutsExercises.AnyAsync(x => x.ExerciseId == exerciseId);
    }

    public async Task<(IEnumerable<Exercise> Exercises, int Total)> ListExercisesAsync(GetAllExercisesQuery filters)
    {
        IQueryable<Exercise> query = Context.Set<Exercise>();

        if (!string.IsNullOrWhiteSpace(filters.Name))
        {
            query = query.Where(x => x.Name!.Contains(filters.Name));
        }

        int total = await query.CountAsync();

        List<Exercise> exercises = await query
            .OrderBy(x => x.Name)
            .Skip(filters.Skip)
            .Take(filters.PageSize)
            .ToListAsync();

        return (exercises, total);
    }
}
