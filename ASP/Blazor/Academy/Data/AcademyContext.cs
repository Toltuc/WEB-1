using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Academy.Models;

namespace Academy.Data
{
    public class AcademyContext : DbContext
    {
        public AcademyContext (DbContextOptions<AcademyContext> options)
            : base(options)
        {
        }

        public DbSet<Academy.Models.Direction> Directions { get; set; } = default!;
        public DbSet<Academy.Models.Group> Groups { get; set; } = default!;
        public DbSet<Academy.Models.Student> Students { get; set; } = default!;
        public DbSet<Academy.Models.Teacher> Teachers { get; set; } = default!;
        public DbSet<Academy.Models.Discipline> Disciplines { get; set; } = default!;
        public DbSet<Academy.Models.TeachersDisciplinesRelation> TeachersDisciplinesRelation { get; set; } = default!;
        public DbSet<Academy.Models.DependentDisciplines> DependentDisciplines { get; set; } = default!;
        public DbSet<Academy.Models.DisciplinesDirectionsRelation> DisciplinesDirectionsRelation { get; set; } = default!;
        public DbSet<Academy.Models.Lesson> Schedule { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Таблица 'DependentDisciplines' связывает таблицу 'Disciplines' саму с собой:
            //  discipline           - требуемая дисциплина;
            //  dependent_discipline - дисциплина, которая от неё зависит.
            modelBuilder.Entity<Discipline>()
                .HasMany(d => d.DependentDisciplines)
                .WithOne(dd => dd.Discipline)
                .HasForeignKey(dd => dd.discipline)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Discipline>()
                .HasMany(d => d.RequiredDisciplines)
                .WithOne(dd => dd.DependentDiscipline)
                .HasForeignKey(dd => dd.dependent_discipline)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
