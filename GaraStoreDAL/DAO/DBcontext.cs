using GaraStoreDAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaraStoreDAL.DAO
{
    public class GarageDbContext : DbContext
    {
        public GarageDbContext(DbContextOptions<GarageDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
        public DbSet<RepairOrderDetail> RepairOrderDetails => Set<RepairOrderDetail>();
        public DbSet<Part> Parts => Set<Part>();
        public DbSet<Staff> Staffs => Set<Staff>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<ImportBill> ImportBills => Set<ImportBill>();
        public DbSet<ImportBillDetail> ImportBillDetails => Set<ImportBillDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // Customer 1–N Car
            modelBuilder.Entity<Car>()
                .HasOne(c => c.Customer)
                .WithMany(cu => cu.Cars)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Car 1–N RepairOrder
            modelBuilder.Entity<RepairOrder>()
                .HasOne(r => r.Car)
                .WithMany(c => c.RepairOrders)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // RepairOrder 1–N RepairOrderDetail
            modelBuilder.Entity<RepairOrderDetail>()
                .HasOne(d => d.RepairOrder)
                .WithMany(r => r.RepairOrderDetails)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Part 1–N RepairOrderDetail
            modelBuilder.Entity<RepairOrderDetail>()
                .HasOne(d => d.Part)
                .WithMany(p => p.RepairOrderDetails)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.Restrict);

            // Staff 1–N ImportBill
            modelBuilder.Entity<ImportBill>()
                .HasOne(b => b.Staff)
                .WithMany(s => s.ImportBills)
                .HasForeignKey(b => b.StaffId)
                .OnDelete(DeleteBehavior.Restrict);

            // ImportBill 1–N ImportBillDetail
            modelBuilder.Entity<ImportBillDetail>()
                .HasOne(d => d.ImportBill)
                .WithMany(b => b.ImportBillDetails)
                .HasForeignKey(d => d.ImBillId)
                .OnDelete(DeleteBehavior.Cascade);

            // Part 1–N ImportBillDetail
            modelBuilder.Entity<ImportBillDetail>()
                .HasOne(d => d.Part)
                .WithMany(p => p.ImportBillDetails)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.Restrict);

            // Staff 1–1 Account
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Staff)
                .WithOne(s => s.Account)
                .HasForeignKey<Account>(a => a.StaffId)
                .OnDelete(DeleteBehavior.Cascade);

            // =========================
            // COMPOSITE KEYS
            // =========================
            modelBuilder.Entity<RepairOrderDetail>()
                .HasKey(x => new { x.RepairOrderId, x.PartId });

            modelBuilder.Entity<ImportBillDetail>()
                .HasKey(x => new { x.ImBillId, x.PartId });

            // =========================
            // COLUMN TYPES / PRECISION
            // =========================
            modelBuilder.Entity<RepairOrder>()
                .Property(x => x.LaborCost)
                .HasPrecision(14, 2);

            modelBuilder.Entity<Part>()
                .Property(x => x.UnitPrice)
                .HasPrecision(12, 2);

            modelBuilder.Entity<RepairOrderDetail>()
                .Property(x => x.Price)
                .HasPrecision(12, 2);

            modelBuilder.Entity<ImportBill>()
                .Property(x => x.TotalMoney)
                .HasPrecision(14, 2);

            modelBuilder.Entity<ImportBillDetail>()
                .Property(x => x.UnitPrice)
                .HasPrecision(12, 2);

            // =========================
            // INDEX / CONSTRAINT
            // =========================
            modelBuilder.Entity<Account>()
                .HasIndex(x => x.AName)
                .IsUnique();

            modelBuilder.Entity<Car>()
                .HasIndex(x => x.LicensePlate)
                .IsUnique();


            modelBuilder.Entity<Staff>().HasData(
                new Staff
                {
                    StaffId = 1,
                    FullName = "Admin Garage",
                    Phone = "0123456789",
                    Email = "admin@garage.com",
                    Position = "Admin"
                }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    AName = "admin",
                    Password = "123456",
                    Role = "Admin",
                    StaffId = 1
                }
            );
        }
    }
}
