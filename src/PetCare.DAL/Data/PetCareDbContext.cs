using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetCare.DAL.Entities;

namespace PetCare.DAL.Data
{
    public class PetCareDbContext : IdentityDbContext<ApplicationUser>
    {
        public PetCareDbContext(DbContextOptions<PetCareDbContext> options)
            : base(options)
        {
        }
        public DbSet<Klijent> Klijenti { get; set; }
        public DbSet<Ljubimac> Ljubimci { get; set; }
        public DbSet<Zaposleni> Zaposleni { get; set; }
        public DbSet<Usluga> Usluge { get; set; }
        public DbSet<Termin> Termini { get; set; }
        public DbSet<Tretman> Tretmani { get; set; }
        public DbSet<Placanje> Placanja { get; set; }
    }
}