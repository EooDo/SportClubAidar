using System;
using System.Windows.Forms;
using SportClub.Database;

namespace SportClub
{
    public partial class ChildActivityForm : Form
    {
        private DatabaseContext db;

        public ChildActivityForm()
        {
            InitializeComponent();
            db = new DatabaseContext();
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpEndDate.Value = DateTime.Now;
        }

        private void LoadActivity()
        {
            try
            {
                var data = db.GetChildActivity(
                    dtpStartDate.Value.Date,
                    dtpEndDate.Value.Date,
                    txtNameFilter.Text);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = data;

                // Настройка отображения столбцов
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["FullName"].HeaderText = "ФИО ребенка";
                    dataGridView1.Columns["Age"].HeaderText = "Возраст";
                    dataGridView1.Columns["TotalTrainings"].HeaderText = "Всего тренировок";
                    dataGridView1.Columns["TotalMisses"].HeaderText = "Пропусков";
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
                MessageBox.Show($"Ошибка при загрузке активности: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            LoadActivity();
        }

        private void txtNameFilter_TextChanged(object sender, EventArgs e)
        {
            // Динамическое обновление при вводе текста
            LoadActivity();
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