using AlunosApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlunosApi.Context
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Aluno> Alunos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Aluno>().HasData(
                new Aluno {
                    Id = 1,
                    Nome = "Marinha do Carmo",
                    Email = "mariacarmo@gmail.com",
                    Idade = 23
                },
                new Aluno {
                    Id = 2,
                    Nome = "Manuel Bueno",
                    Email = "manuelzinhoobb@yahoo.com",
                    Idade = 19
                }

                );
        }
    }
}
