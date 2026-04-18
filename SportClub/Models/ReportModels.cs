using System;

namespace SportClub.Models
{
    /// <summary>
    /// Модель отчета о прогульщиках
    /// </summary>
    public class TruantReport
    {
        public string FullName { get; set; }
        public DateTime Birthday { get; set; }
        public string ParentPhone { get; set; }
        public DateTime MissedDate { get; set; }
        public string CoachName { get; set; }
    }

    /// <summary>
    /// Модель статистики тренера
    /// </summary>
    public class CoachStatistics
    {
        public string CoachName { get; set; }
        public string SportType { get; set; }
        public int TotalTrainings { get; set; }
        public int TotalAttendances { get; set; }
        public double AttendancePercentage { get; set; }
    }

    /// <summary>
    /// Модель активности ребенка
    /// </summary>
    public class ChildActivityReport
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public int TotalTrainings { get; set; }
        public int TotalMisses { get; set; }
        public double AttendancePercentage { get; set; }
    }
}