using Medicine_API.Entities;
using Medicine_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Medicine_API.DTOs;
namespace Medicine_API.Services
{
    public class MedicineService : IMedicineService
    {

        private readonly ApplicationDbContext _context;

        public MedicineService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Medicine>> GetAllMedicinesAsync()
        {
            return await _context.Medicines.AsNoTracking().ToListAsync();
        }

        public async Task<Medicine> GetMedicineByIdAsync(int id)
        {
            return await _context.Medicines.FindAsync(id);
        }

        public async Task<Medicine> CreateMedicineAsync(MedicineDTO medicine)
        {
            var medicineEntity=new Medicine
            {
                Name = medicine.Name,
                Description = medicine.Description,
                CategoryId = medicine.CategoryId
            };
            _context.Medicines.Add(medicineEntity);
            await _context.SaveChangesAsync();
            return medicineEntity;
        }

        public async Task<Medicine> UpdateMedicineAsync(int id, Medicine medicine)
        {
            var existingMedicine = await _context.Medicines.FindAsync(id);
            if (existingMedicine == null)
            {
                return null;
            }
            existingMedicine.Name = medicine.Name;
            existingMedicine.Description = medicine.Description;

            existingMedicine.CategoryId = medicine.CategoryId;
            await _context.SaveChangesAsync();
            return existingMedicine;
        }

    

    public async Task<bool> DeleteMedicineAsync(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return false;
            }
            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
