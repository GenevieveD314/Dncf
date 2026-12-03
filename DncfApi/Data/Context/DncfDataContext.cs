using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DncfApi.Models;

namespace DncfApi.Data.Context
{
    public class DncfDataContext: DbContext
    {
        public DncfDataContext(DbContextOptions<DncfDataContext> options): base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            /*
            modelBuilder.Entity<Personnels>()
                        .HasOne(ba => ba.Direction)
                        .WithMany(b => b.ListePersonnel)
                        .HasForeignKey(fk => fk.DirectionId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Personnels>()
                        .HasOne(ba => ba.Filiere)
                        .WithMany(b => b.ListePersonnel)
                        .HasForeignKey(fk => fk.FiliereId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Utilisateurs>()
                        .HasOne(ba => ba.Personnel)
                        .WithOne(b => b.Utilisateur)
                        .HasForeignKey<Personnels>(fk => fk.UtilisateurId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Courriers>()
                        .HasOne(ba => ba.Direction)
                        .WithMany(b => b.ListeCourrier)
                        .HasForeignKey(fk => fk.DirectionId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Manipuler>()
                        .HasOne(ba => ba.Courrier)
                        .WithMany(b => b.ListeManipuler)
                        .HasForeignKey(fk => fk.CourrierId)
                        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Manipuler>()
                       .HasOne(ba => ba.Personnel)
                       .WithMany(b => b.ListeManipuler)
                       .HasForeignKey(fk => fk.PersonnelId)
                       .OnDelete(DeleteBehavior.NoAction);
            */
        }

        public DbSet<Courriers> Courriers { get; set; }
        public DbSet<Directions> Directions { get; set; }
        public DbSet<Filieres> Filieres { get; set; }
        public DbSet<Manipuler> Manipuler { get; set; }
        public DbSet<Personnels> Personnels { get; set; }
        public DbSet<Utilisateurs> Utilisateurs { get; set; }



    }
}
