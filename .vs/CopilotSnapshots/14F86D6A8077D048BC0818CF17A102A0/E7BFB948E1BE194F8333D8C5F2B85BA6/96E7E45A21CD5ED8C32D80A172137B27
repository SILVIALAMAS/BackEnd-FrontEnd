using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces.Repositories;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        //constructor obligatorio para inyectar la configuracion de la base de datos
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        //Todas las tablas de la base de datos
        public DbSet<Event> Events { get; set; }
        public DbSet<Sector> Sectors { get; set; }
        public DbSet<Seat> Seats { get; set; }

        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        // Configuracion de las entidades de relaciones y reglas de negocio
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {//evitar asientos repetidos en el mismo sector
            modelBuilder.Entity<Seat>()
               .HasIndex(s => new { s.SectorId, s.RowIdentifier, s.SeatNumber })
               .IsUnique();

            //Relacion de 1 a 1 entre asiento y reserva
            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Reservation)
                .WithOne(r => r.Seat)
                .HasForeignKey<Reservation>(r => r.SeatId);

            //User
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "alice", Email = "alice@example.com" },
                new User { Id = 2, Name = "bob", Email = "bob@example.com" }
            );

            // Eventos
            modelBuilder.Entity<Event>().HasData(
                new Event { Id = 20, Name = "Concierto A", EventDate = DateTime.Parse("2026-09-01T20:00:00Z") },
                new Event { Id = 21, Name = "Teatro B", EventDate = DateTime.Parse("2026-10-05T19:00:00Z") }
            );

            // Sectores (3 por evento)

            modelBuilder.Entity<Sector>().HasData(
                //Evento 20
                new Sector { Id = 34, Name = "Sector A1", EventId = 20 },
                new Sector { Id = 35, Name = "Sector A2", EventId = 20 },
                new Sector { Id = 36, Name = "Sector A3", EventId = 20 },
                //Evento 21
                new Sector { Id = 37, Name = "Sector B1", EventId = 21 },
                new Sector { Id = 38, Name = "Sector B2", EventId = 21 },
                new Sector { Id = 39, Name = "Sector B3", EventId = 21 }

                );
            //asientos 50 x cada sector
            var seats = new List<Seat>();
            var sectors = new List<int> { 34, 35, 36, 37, 38, 39 };
            int seatId = 1000; // ID inicial fijo para asientos
            byte[] staticVersion = BitConverter.GetBytes(1L); // Version estática

            foreach (var sectorId in sectors)
            {
                for (int row = 1; row <= 5; row++)
                {
                    for (int seatNumber = 1; seatNumber <= 10; seatNumber++)
                    {
                        seats.Add(new Seat
                        {
                            Id = Guid.Parse($"00000000-0000-0000-0000-{seatId:000000000000}"), // GUID determinista
                            SectorId = sectorId,
                            RowIdentifier = $"Row {row}",
                            SeatNumber = seatNumber,
                            Status = SeatStatus.Available,
                            Version = staticVersion
                        });
                        seatId++;
                    }
                }
            }
            // Llamar HasData sólo una vez con todos los asientos
            modelBuilder.Entity<Seat>().HasData(seats.ToArray());
        }



        }
    }