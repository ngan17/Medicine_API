using Medicine_API.Entities;
using Medicine_API.DTOs;
namespace Medicine_API.Services.Interfaces
{
    public interface IMedicineService
    {
        Task<List<Medicine>> GetAllMedicinesAsync();
        Task<Medicine> GetMedicineByIdAsync(int id);
        Task<Medicine> CreateMedicineAsync(MedicineDTO medicine);
        Task<Medicine> UpdateMedicineAsync(int id, Medicine medicine);
        Task<bool> DeleteMedicineAsync(int id);
    }
}
