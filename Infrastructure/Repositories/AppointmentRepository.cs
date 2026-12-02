using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Repositories;

public class AppointmentRepository : IAppointment
{
    public async Task AddAppointment(Appointment appointment)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "INSERT INTO appointments (doctor_id, patient_id, appointment_date) VALUES (@doctor_id, @patient_id, @appointment_date)";
        await connection.ExecuteAsync(query, new { doctor_id = appointment.DoctorId, patient_id = appointment.PatientId, appointment_date = appointment.AppointmentTime });
    }

    public async Task DeleteAppointment(int id)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "DELETE FROM appointments WHERE id = @id";
        await connection.ExecuteAsync(query, new { id });
    }

    public async Task<List<Appointment>> GetAllAppointments()
    {
        var connection = Database.connection();
        connection.Open();
        var query = "SELECT * FROM appointments";
        var appointments = await connection.QueryAsync<Appointment>(query);
        return appointments.ToList();
    }

    public async Task<Appointment> GetAppointmentById(int id)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "SELECT * FROM appointments WHERE id = @id";
        var appointment = await connection.QueryFirstOrDefaultAsync<Appointment>(query, new { id });
        return appointment;
    }

    public async Task UpdateAppointment(Appointment appointment)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "UPDATE appointments SET doctor_id = @doctor_id, patient_id = @patient_id, appointment_date = @appointment_date WHERE id = @id";
        await connection.ExecuteAsync(query, new { doctor_id = appointment.DoctorId, patient_id = appointment.PatientId, appointment_date = appointment.AppointmentTime, id = appointment.Id });
    }
}
