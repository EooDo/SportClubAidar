using System;

namespace SportClub.Models
{
    /// <summary>
    /// Модель спортсмена
    /// </summary>
    public class Sportsman
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime Birthday { get; set; }
        public string ParentPhone { get; set; }

        /// <summary>
        /// Вычисление возраста на текущую дату
        /// </summary>
        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - Birthday.Year;
            if (Birthday.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}