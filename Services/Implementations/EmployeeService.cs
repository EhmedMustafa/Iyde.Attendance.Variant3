using Iyde.Attendance.Variant3.DTOs;
using Iyde.Attendance.Variant3.Models;
using Iyde.Attendance.Variant3.Repositories.Interfaces;
using Iyde.Attendance.Variant3.Services.Interfaces;

namespace Iyde.Attendance.Variant3.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    public EmployeeService(IEmployeeRepository employeeRepository) => _employeeRepository = employeeRepository;

    public async Task<ResultDto> CreateAsync(string fullName)
    {
        var emp = new Employee
        {
            FullName = fullName,
            PersonalQr = Guid.NewGuid().ToString()
        };
        await _employeeRepository.AddAsync(emp);
        await _employeeRepository.SaveAsync();
        return ResultDto.Ok("Employee created");
    }
}