using Iyde.Attendance.Variant3.Data;
using Iyde.Attendance.Variant3.Models;
using Iyde.Attendance.Variant3.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Iyde.Attendance.Variant3.Repositories.Implementations;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly ApplicationDbContext _context;
    public AttendanceRepository(ApplicationDbContext context) => _context = context;

    public Task<Attendances?> GetOpenForTodayAsync(int employeeId)
    {
        var today = DateTime.Today;
        return _context.Attendances
            .Where(a => a.EmployeeId == employeeId && a.CheckIn.Date == today && a.CheckOut == null)
            .OrderByDescending(a => a.CheckIn)
            .FirstOrDefaultAsync();
    }

    public Task<Attendances?> GetByEmployeeAndDateAsync(int employeeId, DateOnly date)
    {
        var d = date.ToDateTime(TimeOnly.MinValue);
        return _context.Attendances
            .Where(a => a.EmployeeId == employeeId && a.CheckIn.Date == d.Date)
            .OrderByDescending(a => a.CheckIn)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(Attendances attendance)
        => await _context.Attendances.AddAsync(attendance);

    public Task SaveAsync() => _context.SaveChangesAsync();
}