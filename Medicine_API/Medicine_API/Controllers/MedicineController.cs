using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Medicine_API.Services.Interfaces;
using Medicine_API.DTOs;
namespace Medicine_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicineController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMedicines()
        {
            var medicines = await _medicineService.GetAllMedicinesAsync();
            return Ok(medicines);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMedicineAsync(MedicineDTO medicine)
        {
            var resutl = await _medicineService.CreateMedicineAsync(medicine);
            if (resutl == null)
            {
                return BadRequest("Failed to create medicine.");
            };
            return Ok(resutl);

        }
    }
}
