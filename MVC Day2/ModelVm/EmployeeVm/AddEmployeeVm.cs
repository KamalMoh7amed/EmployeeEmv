namespace MVC_Day2.ModelVm.EmployeeVm;

public class AddEmployeeVm
{
    public int id { get; set; }
    public int DepartmentId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Title { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public double salary { get; set; }
    public DateTime CreateOn { get; set; } = DateTime.Now;
}
