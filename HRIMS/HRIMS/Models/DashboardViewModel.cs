using BusinessObject.Entities;

namespace HRIMS.Models
{
    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public int PendingLeaveRequests { get; set; }
        public int ProcessedPayrolls { get; set; }
        public List<Attendance> RecentAttendances { get; set; }
    }

}
