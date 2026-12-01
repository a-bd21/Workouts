using Microsoft.EntityFrameworkCore;
using Workouts.Models;

namespace Workouts.Data;

public class WorkoutsContext : DbContext
{
    public WorkoutsContext(DbContextOptions<WorkoutsContext> options)
        : base(options) { }

    public DbSet<Workout> Workouts => Set<Workout>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Workout>().Property(x => x.DistanceKm).HasConversion<double>();
    }
}