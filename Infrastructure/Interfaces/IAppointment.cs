namespace Infrastructure.Interfaces;
using Domain.Models;
public interface IAppointment
{
    public Task<List<Appointment>> GetAllAppointments();
    public Task<Appointment> GetAppointmentById(int id);
    public Task DeleteAppointment(int id);
    public Task UpdateAppointment(Appointment appointment);
    public Task AddAppointment(Appointment appointment);
    
}
