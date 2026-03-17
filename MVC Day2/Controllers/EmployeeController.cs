using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Day2.Database;
using MVC_Day2.Models;
using MVC_Day2.ModelVm.EmployeeVm;
using System.Diagnostics.Contracts;
using static System.Net.Mime.MediaTypeNames;

namespace MVC_Day2.Controllers;


public class EmployeeController : Controller
{

    private readonly ApplicationDBcontext _DBcontext;
    public EmployeeController()
    {
        _DBcontext = new ApplicationDBcontext();
    }
    [Route("")]
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult AllEmployee()
    {
        var Employee = _DBcontext.Employees;
        var Department = _DBcontext.Departments;
        var AllDetils = Employee.LeftJoin(
            Department,
            Emp => Emp.DepartmentId,
            Dep => Dep.Id,
            (Emp, Dep) => new
            {
                Id=Emp.id,
                FristName=Emp.FirstName,
                LastName=Emp.LastName,
                Department_Name=Dep.Department_Name,
                Title=Emp.Title,
                Address =Emp.Address,
                City=Emp.City,
            }).ToList();

        var AllEmployeeVm =new List<AllEmployeeVm>();
        foreach (var item in AllDetils)
        {
            AllEmployeeVm.Add(
                new AllEmployeeVm
                {
                    id = item.Id,
                    FirstName = item.FristName,
                    LastName = item.LastName,
                    DepartmentName = item.Department_Name,
                    Title = item.Title,
                    Address = item.Address,
                    City = item.City
                });
        }
        return View("AllEmployee", AllEmployeeVm);
    }

    public IActionResult GetEmployee(int id)
    {
        var found = _DBcontext.Employees.Where(c => c.id == id).FirstOrDefault();
        var Employee = new GetEmployeeVm
        {
            id = found.id,
            FirstName=found.FirstName,
            LastName=found.LastName,
            Title=found.Title,
            Address=found.Address,
            City=found.City
        };
        return View(Employee);
    }

    public IActionResult AddEmployee()
    {
        return View("AddEmployee");
    }
    public IActionResult Save(AddEmployeeVm employee)
    {
        var New_employee = new Employee()
        {
            id = employee.id,
            DepartmentId=employee.DepartmentId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Title = employee.Title,
            Address = employee.Address,
            City = employee.City,
            salary = employee.salary,
            CreateOn = employee.CreateOn
        };
      var Result=_DBcontext.Employees.Add(New_employee);
        _DBcontext.SaveChanges();
        return RedirectToAction("AllEmployee");
    }

    public IActionResult EditEmployee(int id)
    {
        var found = _DBcontext.Employees.Where(c => c.id == id).FirstOrDefault();
        var EditEmployeeVm = new EditEmployeeVm()
        {
            id=found.id,
            FirstName = found.FirstName,
            LastName = found.LastName,
            DepartmentId=found.DepartmentId,
            Title = found.Title,
            Address = found.Address,
            City = found.City,
            salary = found.salary,
        };
        return View("EditEmployee", EditEmployeeVm);
    }
    public IActionResult SaveEdit(EditEmployeeVm EditEmployeeVm)
    {
       
        var Emp = _DBcontext.Employees.Where(c => c.id == EditEmployeeVm.id).FirstOrDefault();
        Emp.FirstName = EditEmployeeVm. FirstName;
        Emp.LastName = EditEmployeeVm.LastName;
        Emp.DepartmentId = EditEmployeeVm.DepartmentId;
        Emp.Title = EditEmployeeVm.Title; 
        Emp.Address = EditEmployeeVm.Address;
        Emp.City = EditEmployeeVm.City;
        Emp.salary = EditEmployeeVm.salary;
        Emp.UpdateOn = EditEmployeeVm.EditOn;
        _DBcontext.SaveChanges();
        return RedirectToAction("AllEmployee");
    }
    public IActionResult DeleteEmployee(int id)
    {
        var found = _DBcontext.Employees.Where(c => c.id == id).FirstOrDefault();
        return View("DeleteEmployee", found);
    }
    public IActionResult SaveDelete(int id)
    {
        var Emp = _DBcontext.Employees.Where(c => c.id == id).FirstOrDefault();
        Emp.IsDeleted = true ;
        Emp.DeleteOn = DateTime.UtcNow;
        _DBcontext.SaveChanges();
        return RedirectToAction("AllEmployee");
    }
}