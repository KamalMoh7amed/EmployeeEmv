namespace MVC_Day2.Models;

public class Employee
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
    public DateTime? UpdateOn { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeleteOn { get; set; }
    public Department department { get; set; }

}
