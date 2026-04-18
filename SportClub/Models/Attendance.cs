using System;

namespace SportClub.Models
{
    /// <summary>
    /// Модель посещаемости
    /// </summary>
    public class Attendance
    {
        public int Id { get; set; }
        public int SportsmanId { get; set; }
        public int CoachId { get; set; }
        public DateTime TrainingDate { get; set; }
        public bool Attended { get; set; }
    }
}