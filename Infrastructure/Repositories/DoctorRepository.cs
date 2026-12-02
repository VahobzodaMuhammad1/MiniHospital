using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Repositories;

public class DoctorRepository : IDoctor
{
    public async Task AddDoctor(Doctor doctor)
    {
       var connection = Database.connection();
        connection.Open();
        var query ="INSERT INTO doctors (name, phone, special) VALUES (@name, @phone, @special)";
        await connection.ExecuteAsync(query, new { name = doctor.Name, phone = doctor.phone, special = doctor.Special });
    }

    public async Task DeleteDoctor(int id)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "DELETE FROM doctors WHERE id = @id";
        await connection.ExecuteAsync(query, new { id });
    }

    public async Task<List<Doctor>> GetAllDoctors()
    {
        var connection = Database.connection();
        connection.Open();
        var query = "SELECT * FROM doctors";
        var doctors = await connection.QueryAsync<Doctor>(query);
        return doctors.ToList();
    }

    public async Task<Doctor> GetDoctorById(int id)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "SELECT * FROM doctors WHERE id = @id";
        var doctor = await connection.QueryFirstOrDefaultAsync<Doctor>(query, new { id });
        return doctor;
    }

    public async Task UpdateDoctor(Doctor doctor)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "UPDATE doctors SET name = @name, phone = @phone, special = @special WHERE id = @id";
        await connection.ExecuteAsync(query, new { name = doctor.Name, phone = doctor.phone, special = doctor.Special, id = doctor.Id });
    }

}
    