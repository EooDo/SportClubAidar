using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using SportClub.Models;

namespace SportClub.Database
{
    /// <summary>
    /// Класс для работы с базой данных
    /// </summary>
    public class DatabaseContext
    {
        private readonly string connectionString;

        public DatabaseContext()
        {
            // Получаем путь к папке с исполняемым файлом (bin\Debug\)
            string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // Поднимаемся на 2 уровня вверх: из bin\Debug\ в корень проекта
            string projectDirectory = Directory.GetParent(exeDirectory).Parent.Parent.FullName;

            // Формируем путь к папке Data в корне проекта
            string dataDirectory = Path.Combine(projectDirectory, "Data");

            // Создаем папку Data если её нет
            if (!Directory.Exists(dataDirectory))
            {
                Directory.CreateDirectory(dataDirectory);
            }

            // Полный путь к файлу базы данных
            string dbPath = Path.Combine(dataDirectory, "SportClub.db");

            // Строка подключения
            connectionString = $"Data Source={dbPath};Version=3;";

            // Создаем таблицы если БД существует или создаем новую
            CreateTables();
        }

        private void CreateTables()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createSportsmen = @"CREATE TABLE IF NOT EXISTS Sportsmen (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName NVARCHAR(100) NOT NULL,
                    Birthday DATETIME NOT NULL,
                    ParentPhone NVARCHAR(20) NOT NULL)";

                string createCoaches = @"CREATE TABLE IF NOT EXISTS Coaches (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName NVARCHAR(100) NOT NULL,
                    SportType NVARCHAR(50) NOT NULL)";

                string createAttendances = @"CREATE TABLE IF NOT EXISTS Attendances (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SportsmanId INTEGER NOT NULL,
                    CoachId INTEGER NOT NULL,
                    TrainingDate DATE NOT NULL,
                    Attended BIT NOT NULL,
                    FOREIGN KEY (SportsmanId) REFERENCES Sportsmen(Id),
                    FOREIGN KEY (CoachId) REFERENCES Coaches(Id))";

                using (var command = new SQLiteCommand(createSportsmen, connection))
                    command.ExecuteNonQuery();

                using (var command = new SQLiteCommand(createCoaches, connection))
                    command.ExecuteNonQuery();

                using (var command = new SQLiteCommand(createAttendances, connection))
                    command.ExecuteNonQuery();
            }
        }

        // CRUD операции для спортсменов
        public void AddSportsman(Sportsman sportsman)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Sportsmen (FullName, Birthday, ParentPhone) 
                               VALUES (@FullName, @Birthday, @ParentPhone)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FullName", sportsman.FullName);
                    command.Parameters.AddWithValue("@Birthday", sportsman.Birthday.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@ParentPhone", sportsman.ParentPhone);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Sportsman> GetAllSportsmen()
        {
            var sportsmen = new List<Sportsman>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Sportsmen ORDER BY FullName";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sportsmen.Add(new Sportsman
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            Birthday = Convert.ToDateTime(reader["Birthday"]),
                            ParentPhone = reader["ParentPhone"].ToString()
                        });
                    }
                }
            }

            return sportsmen;
        }

        // CRUD операции для тренеров
        public void AddCoach(Coach coach)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Coaches (FullName, SportType) 
                               VALUES (@FullName, @SportType)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FullName", coach.FullName);
                    command.Parameters.AddWithValue("@SportType", coach.SportType);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Coach> GetAllCoaches()
        {
            var coaches = new List<Coach>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Coaches ORDER BY FullName";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        coaches.Add(new Coach
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            SportType = reader["SportType"].ToString()
                        });
                    }
                }
            }

            return coaches;
        }

        // Операции с посещаемостью
        public void AddAttendance(Attendance attendance)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Attendances (SportsmanId, CoachId, TrainingDate, Attended) 
                               VALUES (@SportsmanId, @CoachId, @TrainingDate, @Attended)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SportsmanId", attendance.SportsmanId);
                    command.Parameters.AddWithValue("@CoachId", attendance.CoachId);
                    command.Parameters.AddWithValue("@TrainingDate", attendance.TrainingDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@Attended", attendance.Attended ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Отчеты
        public List<TruantReport> GetTruantsReport(DateTime startDate, DateTime endDate, string nameFilter = "")
        {
            var report = new List<TruantReport>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT s.FullName, s.Birthday, s.ParentPhone, a.TrainingDate, c.FullName as CoachName
                    FROM Attendances a
                    JOIN Sportsmen s ON a.SportsmanId = s.Id
                    JOIN Coaches c ON a.CoachId = c.Id
                    WHERE a.Attended = 0 
                      AND a.TrainingDate BETWEEN @StartDate AND @EndDate";

                if (!string.IsNullOrWhiteSpace(nameFilter))
                {
                    query += " AND s.FullName LIKE @NameFilter";
                }

                query += " ORDER BY a.TrainingDate DESC";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));

                    if (!string.IsNullOrWhiteSpace(nameFilter))
                    {
                        command.Parameters.AddWithValue("@NameFilter", $"%{nameFilter}%");
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            report.Add(new TruantReport
                            {
                                FullName = reader["FullName"].ToString(),
                                Birthday = Convert.ToDateTime(reader["Birthday"]),
                                ParentPhone = reader["ParentPhone"].ToString(),
                                MissedDate = Convert.ToDateTime(reader["TrainingDate"]),
                                CoachName = reader["CoachName"].ToString()
                            });
                        }
                    }
                }
            }

            return report;
        }

        public List<CoachStatistics> GetCoachStatistics(DateTime startDate, DateTime endDate, string nameFilter = "")
        {
            var statistics = new List<CoachStatistics>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT 
                        c.FullName as CoachName,
                        c.SportType,
                        COUNT(DISTINCT a.TrainingDate) as TotalTrainings,
                        COUNT(a.Id) as TotalAttendanceRecords,
                        SUM(CASE WHEN a.Attended = 1 THEN 1 ELSE 0 END) as TotalAttendances
                    FROM Coaches c
                    LEFT JOIN Attendances a ON c.Id = a.CoachId 
                        AND a.TrainingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY c.Id, c.FullName, c.SportType";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var stat = new CoachStatistics
                            {
                                CoachName = reader["CoachName"].ToString(),
                                SportType = reader["SportType"].ToString(),
                                TotalTrainings = Convert.ToInt32(reader["TotalTrainings"]),
                                TotalAttendances = Convert.ToInt32(reader["TotalAttendances"])
                            };

                            // Рассчитываем процент
                            if (stat.TotalTrainings > 0)
                            {
                                int childrenCount = GetChildrenCountForCoach(stat.CoachName, startDate, endDate);
                                if (childrenCount > 0)
                                {
                                    int totalPossible = stat.TotalTrainings * childrenCount;
                                    stat.AttendancePercentage = (double)stat.TotalAttendances / totalPossible * 100;
                                }
                            }

                            if (string.IsNullOrWhiteSpace(nameFilter) ||
                                stat.CoachName.ToLower().Contains(nameFilter.ToLower()))
                            {
                                statistics.Add(stat);
                            }
                        }
                    }
                }
            }

            return statistics;
        }

        public List<ChildActivityReport> GetChildActivity(DateTime startDate, DateTime endDate, string nameFilter = "")
        {
            var report = new List<ChildActivityReport>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT 
                        s.Id,
                        s.FullName,
                        s.Birthday,
                        COUNT(a.Id) as TotalTrainings,
                        SUM(CASE WHEN a.Attended = 0 THEN 1 ELSE 0 END) as TotalMisses
                    FROM Sportsmen s
                    LEFT JOIN Attendances a ON s.Id = a.SportsmanId 
                        AND a.TrainingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY s.Id, s.FullName, s.Birthday";

                if (!string.IsNullOrWhiteSpace(nameFilter))
                {
                    query = @"SELECT 
                        s.Id, s.FullName, s.Birthday,
                        COUNT(a.Id) as TotalTrainings,
                        SUM(CASE WHEN a.Attended = 0 THEN 1 ELSE 0 END) as TotalMisses
                    FROM Sportsmen s
                    LEFT JOIN Attendances a ON s.Id = a.SportsmanId 
                        AND a.TrainingDate BETWEEN @StartDate AND @EndDate
                    WHERE s.FullName LIKE @NameFilter
                    GROUP BY s.Id, s.FullName, s.Birthday";
                }

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));

                    if (!string.IsNullOrWhiteSpace(nameFilter))
                    {
                        command.Parameters.AddWithValue("@NameFilter", $"%{nameFilter}%");
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var sportsman = new Sportsman
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"].ToString(),
                                Birthday = Convert.ToDateTime(reader["Birthday"])
                            };

                            var activity = new ChildActivityReport
                            {
                                FullName = sportsman.FullName,
                                Age = sportsman.GetAge(),
                                TotalTrainings = Convert.ToInt32(reader["TotalTrainings"]),
                                TotalMisses = Convert.ToInt32(reader["TotalMisses"])
                            };

                            if (activity.TotalTrainings > 0)
                            {
                                activity.AttendancePercentage = (double)(activity.TotalTrainings - activity.TotalMisses) /
                                    activity.TotalTrainings * 100;
                            }

                            report.Add(activity);
                        }
                    }
                }
            }

            return report;
        }

        private int GetChildrenCountForCoach(string coachName, DateTime startDate, DateTime endDate)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT COUNT(DISTINCT a.SportsmanId)
                    FROM Attendances a
                    JOIN Coaches c ON a.CoachId = c.Id
                    WHERE c.FullName = @CoachName 
                      AND a.TrainingDate BETWEEN @StartDate AND @EndDate";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CoachName", coachName);
                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}