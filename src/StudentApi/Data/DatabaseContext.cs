using Microsoft.EntityFrameworkCore;
using StudentApi.Models;
using System;
using System.IO;

namespace StudentApi.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Environment.GetEnvironmentVariable("DATABASE_PATH") ?? "./data/students.db";
            var directory = Path.GetDirectoryName(dbPath);
            
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed inicial de dados
            modelBuilder.Entity<Student>().HasData(
                new Student 
                { 
                    Id = 1, 
                    Name = "João Silva", 
                    Email = "joao@example.com", 
                    Course = "Engenharia de Software", 
                    Age = 22,
                    CreatedAt = DateTime.UtcNow
                },
                new Student 
                { 
                    Id = 2, 
                    Name = "Maria Santos", 
                    Email = "maria@example.com", 
                    Course = "Ciência da Computação", 
                    Age = 21,
                    CreatedAt = DateTime.UtcNow
                },
                new Student 
                { 
                    Id = 3, 
                    Name = "Pedro Costa", 
                    Email = "pedro@example.com", 
                    Course = "Sistemas de Informação", 
                    Age = 23,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}