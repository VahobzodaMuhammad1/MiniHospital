namespace Infrastructure.Interfaces;
using Domain.Models;
public interface IPatient
{
    public Task<List<Patients>> GetAllPatients();
    public Task<Patients> GetPatientById(int id);
    public Task DeletePatient(int id);
    public Task UpdatePatient(Patients patient);
    public Task AddPatient(Patients patient);
}
