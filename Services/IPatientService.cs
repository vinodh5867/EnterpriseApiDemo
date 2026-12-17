using EnterpriseApiDemo.Models;

namespace EnterpriseApiDemo.Services
{
    public interface IPatientService
    {
        Task<PatientResponse?> GetByIdAsync(int id);
        Task<PatientResponse> CreateAsync(CreatePatientRequest request);
    }

    public class PatientService : IPatientService
    {
        private static readonly List<PatientEntity> _db =
        [
            new PatientEntity { Id = 1, FullName = "Arun Kumar", DiagnosisCode = "J06.9", InternalSystemNotes = "VIP Flag" }
        ];

        public async Task<PatientResponse?> GetByIdAsync(int id)
        {
            await Task.Delay(50);
            var entity = _db.FirstOrDefault(p => p.Id == id);
            return entity is null ? null : new PatientResponse(entity.Id, entity.FullName, entity.DiagnosisCode);
        }

        public async Task<PatientResponse> CreateAsync(CreatePatientRequest request)
        {
            await Task.Delay(50);
            var newEntity = new PatientEntity
            {
                Id = _db.Count + 1,
                FullName = request.FullName,
                DiagnosisCode = request.DiagnosisCode,
                InternalSystemNotes = "Created via API"
            };
            _db.Add(newEntity);
            return new PatientResponse(newEntity.Id, newEntity.FullName, newEntity.DiagnosisCode);
        }
    }
}
