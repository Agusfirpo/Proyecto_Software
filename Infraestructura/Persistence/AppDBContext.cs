using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;

namespace Infraestructura.Persistence
{
    public class AppDBContext : DbContext
    {
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Direccion_estudiante> DireccionesEstudiantes { get; set; }

        public DbSet<Curso> Cursos { get; set; }

        public DbSet<Estudiante_Curso> EstudiantesCursos { get; set; }

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.Entity<Estudiante>( entity => 
           {
               entity.ToTable("Estudiantes");
               entity.HasKey(e => e.id_estudiante);
               entity.Property(e => e.id_estudiante).ValueGeneratedOnAdd();
               entity.HasOne<Direccion_estudiante>(s => s.direccion)
               .WithOne(d => d.estudiante)
               .HasForeignKey<Direccion_estudiante>(d => d.direccion_estudianteId);
           });

            modelBuilder.Entity<Curso>( entity => 
            {
                entity.ToTable("Cursos");
                entity.HasKey(e => e.id_curso);
                entity.Property(e => e.id_curso).ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<Direccion_estudiante>(entity => 
            {
                entity.ToTable("DireccionesEstudiantes");
                entity.HasKey(e => e.id_direccion);
                entity.Property(e => e.id_direccion).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<Estudiante_Curso>(entity => 
            {
                entity.ToTable("EstudiantesCursos");

                entity.HasKey(e => new { e.id_Estudiante, e.id_Curso });

               
                entity.HasOne<Estudiante>(e => e.estudiante)
                .WithMany(s => s.cursos)
                .HasForeignKey(sc => sc.id_Estudiante);

                entity.HasOne<Curso>(e => e.curso)
                .WithMany(s => s.estudiante_cursos)
                .HasForeignKey(sc => sc.id_Curso);
            });
        }
    }
}
