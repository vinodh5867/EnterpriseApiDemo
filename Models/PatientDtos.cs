using System.ComponentModel.DataAnnotations;

namespace EnterpriseApiDemo.Models
{
    public class PatientEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string DiagnosisCode { get; set; } = string.Empty;
        public string InternalSystemNotes { get; set; } = string.Empty;
    }

    public class CreatePatientRequest
    {
        [Required(ErrorMessage = "Patient name is required.")]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string DiagnosisCode { get; set; } = string.Empty;
    }

    public record PatientResponse(int Id, string FullName, string DiagnosisCode);
}
