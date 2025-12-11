using lab1.Api.Data;
using lab1.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lab1.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EmployeeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ===========================
    //         GET ALL
    // ===========================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _context.Employees.ToListAsync();
        return Ok(employees);
    }

    // ===========================
    //         GET BY ID
    // ===========================
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee is null)
            return NotFound();

        return Ok(employee);
    }

    // ===========================
    //         CREATE
    // ===========================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Employee employee)
    {
        if (employee is null)
            return BadRequest("Employee data is required");

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
    }

    // ===========================
    //         UPDATE
    // ===========================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
    {
        if (id != employee.Id)
            return BadRequest("Employee ID mismatch");

        var existingEmployee = await _context.Employees.FindAsync(id);

        if (existingEmployee is null)
            return NotFound();

        // Update fields
        existingEmployee.FirstName = employee.FirstName;
        existingEmployee.LastName = employee.LastName;
        existingEmployee.Gender = employee.Gender;
        existingEmployee.Salary = employee.Salary;

        await _context.SaveChangesAsync();

        return Ok(existingEmployee);
    }

    // ===========================
    //         DELETE
    // ===========================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee is null)
            return NotFound();

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return Ok($"Employee with ID {id} deleted successfully");
    }
}
