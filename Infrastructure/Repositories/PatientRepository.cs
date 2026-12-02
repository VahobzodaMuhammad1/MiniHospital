using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Repositories;

public class PatientRepository : IPatient
{
    public async Task AddPatient(Patients patient)
    {
      var connection = Database.connection();
        connection.Open();
        var query = "INSERT INTO patients (name, phone, diagnos) VALUES (@name, @phone, @diagnos)";
       await connection.ExecuteAsync(query, new { name = patient.Name, phone = patient.phone, diagnos = patient.Diagnos });
    }

    public async Task DeletePatient(int id)
    {
       var connection = Database.connection();
        connection.Open();
        var query = "DELETE FROM patients WHERE id = @id";
        await connection.ExecuteAsync(query, new { id });
    }

    public async Task<List<Patients>> GetAllPatients()
    {
        var connection = Database.connection();
        connection.Open();
        var query = "SELECT * FROM patients";
        var patients = await connection.QueryAsync<Patients>(query);
        return patients.ToList();
    }

    public async Task<Patients> GetPatientById(int id)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "SELECT * FROM patients WHERE id = @id";
        var patient = await connection.QueryFirstOrDefaultAsync<Patients>(query, new { id });
        return patient;
    }
    

    public async Task UpdatePatient(Patients patient)
    {
        var connection = Database.connection();
        connection.Open();
        var query = "UPDATE patients SET name = @name, phone = @phone, diagnos = @diagnos WHERE id = @id";
        await connection.ExecuteAsync(query, new { name = patient.Name, phone = patient.phone, diagnos = patient.Diagnos, id = patient.Id });
    }

}
