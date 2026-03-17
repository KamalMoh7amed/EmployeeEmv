using MVC_Day2.Migrations;

namespace MVC_Day2.Models;

public class Department
{
    public int Id { get; set; }
    public string Department_Name { get; set; }
    public DateTime CreateOn { get; set; } = DateTime.Now;
    public DateTime? UpdateOn { get; set; }
    public DateTime? DeleteOn { get; set; }
    public bool IsDelete { get; set; } = false;
    public List<Employee>?employees { get; set; }


}
