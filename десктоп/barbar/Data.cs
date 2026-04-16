using Microsoft.EntityFrameworkCore;
using barbar.Models;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace barbar.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Service> Services { get; set; }
        public DbSet<Promocode> Promocodes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MasterService> MasterService { get; set; }
        public DbSet<MasterProfile> MasterProfiles { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=localhost;Database=barbershop;User=root;";

            // Для Pomelo 3.2.7 используйте простую строку подключения без указания версии
            
            optionsBuilder.UseMySql(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // НАСТРОЙКА SERVICE (ДОБАВЬТЕ ЭТОТ БЛОК)
            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Services");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id"); // Указываем, что Id в коде соответствует Id в БД
                entity.Property(e => e.Category).HasColumnName("Category");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.Price).HasColumnName("Price");
                entity.Property(e => e.Duration).HasColumnName("Duration");
            });

            // Настройка Appointment
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");

                // Маппинг свойств на колонки в БД
                entity.Property(e => e.User_Id).HasColumnName("User_Id");
                entity.Property(e => e.Master_Id).HasColumnName("Master_Id");
                entity.Property(e => e.Service_Id).HasColumnName("Service_Id");
                entity.Property(e => e.Promocode_Id).HasColumnName("Promocode_Id");
                entity.Property(e => e.Appointment_Date).HasColumnName("Appointment_Date");
                entity.Property(e => e.Appointment_Time).HasColumnName("Appointment_Time");
                entity.Property(e => e.ForPayment).HasColumnName("For_Payment");
                entity.Property(e => e.Discount_Applied).HasColumnName("Discount_Applied");

                // ИСПРАВЛЕННАЯ КОНВЕРТАЦИЯ enum в строку
                // Теперь "Не_оплачено" из enum будет конвертироваться в "Не оплачено" для БД
                entity.Property(e => e.Status)
                    .HasConversion(
                        v => v == AppointmentStatus.Оплачено ? "Оплачено" : "Не оплачено",  // enum -> БД
                        v => v == "Оплачено" ? AppointmentStatus.Оплачено : AppointmentStatus.Не_оплачено)  // БД -> enum
                    .HasColumnName("Status");

                // Внешние ключи
                entity.HasOne(r => r.Client)
                    .WithMany()
                    .HasForeignKey(r => r.User_Id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Master)
                    .WithMany()
                    .HasForeignKey(r => r.Master_Id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Service)
                    .WithMany()
                    .HasForeignKey(r => r.Service_Id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Promocode)
                    .WithMany()
                    .HasForeignKey(r => r.Promocode_Id)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Настройка Promocode
            modelBuilder.Entity<Promocode>(entity =>
            {
                entity.ToTable("Promocodes");

                entity.HasOne(p => p.Service)
                    .WithMany()
                    .HasForeignKey(p => p.ServiceId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<User>().ToTable("Users");

            // Настройка MasterService
            modelBuilder.Entity<MasterService>(entity =>
            {
                entity.ToTable("master_service");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Master_Id).HasColumnName("master_id");
                entity.Property(e => e.Service_Id).HasColumnName("service_id");

                entity.HasOne(ms => ms.Master)
                    .WithMany()
                    .HasForeignKey(ms => ms.Master_Id)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ms => ms.Service)
                    .WithMany()
                    .HasForeignKey(ms => ms.Service_Id)
                    .OnDelete(DeleteBehavior.Cascade);

            });
            // НАСТРОЙКА MASTERPROFILE (ДОБАВЛЕННЫЙ БЛОК)
            modelBuilder.Entity<MasterProfile>(entity =>
            {
                entity.ToTable("master_profiles");

                entity.HasKey(e => e.User_Id);

                entity.Property(e => e.User_Id)
                    .HasColumnName("user_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.Type)
                    .HasColumnName("type")
                    .HasMaxLength(255);

                entity.Property(e => e.Rating)
                    .HasColumnName("rating");

                entity.HasOne(mp => mp.User)
                    .WithOne()
                    .HasForeignKey<MasterProfile>(mp => mp.User_Id)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}