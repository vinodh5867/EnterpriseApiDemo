using Asp.Versioning;
using EnterpriseApiDemo.Models;
using EnterpriseApiDemo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseApiDemo.Controllers
{
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class PatientsController(IPatientService patientService) : ControllerBase
    {
        [HttpGet("{id:int}")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<PatientResponse>> GetPatientV1(int id)
        {
            var patient = await patientService.GetByIdAsync(id);
            return patient is null ? NotFound(new { Message = $"Patient {id} not found." }) : Ok(patient);
        }

        [HttpGet("{id:int}")]
        [MapToApiVersion("2.0")]
        public async Task<IActionResult> GetPatientV2(int id)
        {
            var patient = await patientService.GetByIdAsync(id);
            return patient is null ? NotFound() : Ok(new { Data = patient, ApiVersion = "2.0", Timestamp = DateTime.UtcNow });
        }

        [HttpPost]
        [Authorize(Roles = "Clinician")]
        public async Task<ActionResult<PatientResponse>> CreatePatient([FromBody] CreatePatientRequest request)
        {
            var created = await patientService.CreateAsync(request);
            return CreatedAtAction(nameof(GetPatientV1), new { version = "1.0", id = created.Id }, created);
        }
    }
}
