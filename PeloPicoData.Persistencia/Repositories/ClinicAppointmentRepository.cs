using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistencia.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public class ClinicAppointmentRepository : IClinicAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public ClinicAppointmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClinicAppointment>> GetAppointmentsByUserIdAsync(Guid userId)
        {
            return await _context.ClinicAppointments
                .Include(a => a.Pet)
                .Include(c => c.Veterinarian)
                .Where(a => a.Pet.UserId == userId)
                .OrderBy(a => a.DateTime)
                .ToListAsync();
        }
        public async Task<IEnumerable<ClinicAppointment>> GetByVeterinarianIdAsync(Guid vetId)
        {
            return await _context.ClinicAppointments
                .Include(c => c.Pet)
                .Where(c => c.VeterinarianId == vetId)
                .ToListAsync();
        }
        public async Task<IEnumerable<ClinicAppointment>> GetPendingAsync()
        {
            return await _context.ClinicAppointments
                .Include(c => c.Pet)
                .Where(c => c.Status == "Pendiente" && c.VeterinarianId == null)
                .ToListAsync();
        }
        public async Task<ClinicAppointment?> GetByIdAsync(Guid id)
        {
            return await _context.ClinicAppointments
                .Include(c => c.Pet)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task UpdateAsync(ClinicAppointment appointment)
        {
            _context.ClinicAppointments.Update(appointment);
            await _context.SaveChangesAsync();
        }
        public async Task<ClinicAppointment> AddAsync(ClinicAppointment appointment)
        {
            await _context.ClinicAppointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }
        public async Task DeleteAsync(ClinicAppointment appointment)
        {
            _context.ClinicAppointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }
    }
}