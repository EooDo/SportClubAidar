using System;
using System.Windows.Forms;
using SportClub.Database;

namespace SportClub
{
    public partial class CoachStatisticsForm : Form
    {
        private DatabaseContext db;

        public CoachStatisticsForm()
        {
            InitializeComponent();
            db = new DatabaseContext();
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpEndDate.Value = DateTime.Now;
        }

        private void LoadStatistics()
        {
            try
            {
                var data = db.GetCoachStatistics(
                    dtpStartDate.Value.Date,
                    dtpEndDate.Value.Date,
                    txtNameFilter.Text);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = data;

                // Настройка отображения столбцов
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["CoachName"].HeaderText = "ФИО тренера";
                    dataGridView1.Columns["SportType"].HeaderText = "Вид спорта";
                    dataGridView1.Columns["TotalTrainings"].HeaderText = "Всего тренировок";
                    dataGridView1.Columns["TotalAttendances"].HeaderText = "Всего посещений";
                    dataGridView1.Columns["AttendancePercentage"].HeaderText = "% посещаемости";

                    // Форматирование процентов
                    dataGridView1.Columns["AttendancePercentage"].DefaultCellStyle.Format = "F2";
                    dataGridView1.Columns["AttendancePercentage"].DefaultCellStyle.Format += " %";

                    // Автоматическая ширина столбцов
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке статистики: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void txtNameFilter_TextChanged(object sender, EventArgs e)
        {
            // Динамическое обновление при вводе текста
            LoadStatistics();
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