namespace Domain.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; }=null!;
    public string phone { get; set; }=null!;
    public string Special { get; set; }=null!;
}
