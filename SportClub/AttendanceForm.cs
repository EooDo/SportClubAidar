using System;
using System.Windows.Forms;
using SportClub.Database;
using SportClub.Models;

namespace SportClub
{
    public partial class AttendanceForm : Form
    {
        private DatabaseContext db;

        public AttendanceForm()
        {
            InitializeComponent();
            db = new DatabaseContext();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загрузка спортсменов
                var sportsmen = db.GetAllSportsmen();
                cmbSportsman.DataSource = sportsmen;
                cmbSportsman.DisplayMember = "FullName";
                cmbSportsman.ValueMember = "Id";
                cmbSportsman.SelectedIndex = -1;

                // Загрузка тренеров
                var coaches = db.GetAllCoaches();
                cmbCoach.DataSource = coaches;
                cmbCoach.DisplayMember = "FullName";
                cmbCoach.ValueMember = "Id";
                cmbCoach.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbSportsman.SelectedItem == null)
            {
                MessageBox.Show("Выберите спортсмена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCoach.SelectedItem == null)
            {
                MessageBox.Show("Выберите тренера!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var attendance = new Attendance
                {
                    SportsmanId = (int)cmbSportsman.SelectedValue,
                    CoachId = (int)cmbCoach.SelectedValue,
                    TrainingDate = dtpTrainingDate.Value.Date,
                    Attended = chkAttended.Checked
                };

                db.AddAttendance(attendance);

                MessageBox.Show("Посещаемость успешно отмечена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Сброс полей
                cmbSportsman.SelectedIndex = -1;
                cmbCoach.SelectedIndex = -1;
                chkAttended.Checked = true;
                dtpTrainingDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки закрытия формы
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}