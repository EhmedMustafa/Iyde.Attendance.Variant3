using Iyde.Attendance.Variant3.DTOs;
using Iyde.Attendance.Variant3.Models;
using Iyde.Attendance.Variant3.Repositories.Interfaces;

namespace Iyde.Attendance.Variant3.Services.Implementations;

public class AttendanceService : Interfaces.IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    public AttendanceService(IAttendanceRepository attendanceRepository) => _attendanceRepository = attendanceRepository;

    public async Task<ResultDto> CheckInAsync(int employeeId, int storeId)
    {
        var open = await _attendanceRepository.GetOpenForTodayAsync(employeeId);
        if (open != null)
            return ResultDto.Fail("Bu gün üçün aktiv giriş artıq mövcuddur.");

        var att = new Attendances
        {
            EmployeeId = employeeId,
            StoreId = storeId,
            CheckIn = DateTime.Now
        };
        await _attendanceRepository.AddAsync(att);
        await _attendanceRepository.SaveAsync();
        return ResultDto.Ok("Giriş qeydə alındı.");
    }

    public async Task<ResultDto> CheckOutAsync(int employeeId)
    {
        var open = await _attendanceRepository.GetOpenForTodayAsync(employeeId);
        if (open is null)
            return ResultDto.Fail("Bu gün üçün açıq giriş tapılmadı.");

        open.CheckOut = DateTime.Now;
        await _attendanceRepository.SaveAsync();
        return ResultDto.Ok("Çıxış qeydə alındı.");
    }
}