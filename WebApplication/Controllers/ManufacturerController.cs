using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;

namespace WebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManufacturerController : ControllerBase
    {
        private readonly InterviewTestDbContext _context;

        public ManufacturerController(InterviewTestDbContext context)
        {
            _context = context;
        }
        
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetManufacturer()
        {
            var result = await _context.Manufacturers
                .Select(m => new
                {
                    m.Id,
                    m.ManufacturerName,
                    m.VehicleModels,
                    ModelCount = m.VehicleModels.Count()
                })
                .ToListAsync();

            return Ok(result); 
        }
        [HttpGet("GetByModelId/{modelId}")]
        public IActionResult GetManufacturerByModel(string modelId)
        {
            var result = _context.VehicleModels
                .Where(m => m.Id == modelId)
                .Select(m => new
                {
                    ManufacturerId = m.Manufacturer.Id,
                    ManufacturerName = m.Manufacturer.ManufacturerName
                })
                .FirstOrDefault();

            if (result == null) return NotFound();
            return Ok(result);
        }
        //todo: Create a method to get manufacturer name by model
        //todo: create a method to return all manufacturers and number of models for these manufacturers
    }
}