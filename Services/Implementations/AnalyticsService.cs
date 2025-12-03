using Iyde.Attendance.Variant3.DTOs;
using Iyde.Attendance.Variant3.Repositories.Interfaces;

namespace Iyde.Attendance.Variant3.Services.Implementations;

public class AnalyticsService : Interfaces.IAnalyticsService
{
    private readonly IWorkDayRepository _workDayRepository;
    private readonly IAttendanceRepository _attendanceRepository;

    public AnalyticsService(IWorkDayRepository workDayRepository, IAttendanceRepository attendanceRepository)
    {
        _workDayRepository = workDayRepository;
        _attendanceRepository = attendanceRepository;
    }

    public async Task<DailyReportDto> GetDailyReportAsync(DateOnly date)
    {
        var workDays = await _workDayRepository.GetByDateAsync(date);
        var report = new DailyReportDto { Date = date };

        foreach (var wd in workDays)
        {
            var att = await _attendanceRepository.GetByEmployeeAndDateAsync(wd.EmployeeId, date);

            var item = new EmployeeDayStatusDto
            {
                EmployeeId = wd.EmployeeId,
                EmployeeName = wd.EmployeeId.ToString(),
                StoreName = wd.StoreId.ToString(),
                Date = date
            };

            if (wd.IsDayOff)
            {
                item.Status = "DayOff";
            }
            else if (att is null)
            {
                item.Status = "Absent";
            }
            else
            {
                var plannedStart = date.ToDateTime(wd.PlannedStart);
                var plannedEnd = date.ToDateTime(wd.PlannedEnd);
                var end = att.CheckOut ?? att.CheckIn;
                item.WorkedMinutes = (int)(end - att.CheckIn).TotalMinutes;

                if (att.CheckIn > plannedStart)
                    item.MinutesLate = (int)(att.CheckIn - plannedStart).TotalMinutes;
                if (att.CheckOut.HasValue && att.CheckOut.Value < plannedEnd)
                    item.MinutesEarlyLeave = (int)(plannedEnd - att.CheckOut.Value).TotalMinutes;

                if (item.MinutesLate > 0 && item.MinutesEarlyLeave > 0)
                    item.Status = "Late+EarlyLeave";
                else if (item.MinutesLate > 0)
                    item.Status = "Late";
                else if (item.MinutesEarlyLeave > 0)
                    item.Status = "EarlyLeave";
                else
                    item.Status = "OnTime";
            }

            report.Items.Add(item);
        }

        return report;
    }
}