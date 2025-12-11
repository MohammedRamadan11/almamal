using lab1.Api.Data;
using lab1.Api.Models;
using lab1.Api.Repository;
using lab1.Api.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace lab1.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EmployeeController(IEmployeeRepository employeeRepository) : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository = employeeRepository;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeRepository.GetAll();
        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var employee = await _employeeRepository.GetOne(expression: e => e.Id == id);

        if (employee is null)
           return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Employee employee)
    {
        await _employeeRepository.Add(employee);
        await _employeeRepository.Commit();
        return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Employee updatedEmployee)
    {
        var employee = await _employeeRepository.GetOne(expression: e => e.Id == id);
        if (employee is null)
            return NotFound();

         employee.FirstName = updatedEmployee.FirstName;
         employee.LastName = updatedEmployee.LastName;
         employee.Gender = updatedEmployee.Gender;
         employee.Salary = updatedEmployee.Salary;
        await _employeeRepository.Commit();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _employeeRepository.GetOne(expression: e => e.Id == id);
        if (employee is null)
            return NotFound();
        _employeeRepository.Delete(employee);
        await _employeeRepository.Commit();
        return NoContent();
    }
}
