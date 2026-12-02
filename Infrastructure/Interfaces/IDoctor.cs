namespace Infrastructure.Interfaces;
using Domain.Models;
public interface IDoctor
{
    public Task<List<Doctor>> GetAllDoctors();
    public Task<Doctor> GetDoctorById(int id);
    public Task DeleteDoctor(int id);
    public Task UpdateDoctor(Doctor doctor);
    public Task AddDoctor(Doctor doctor);
}
