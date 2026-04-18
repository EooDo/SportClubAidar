using System;
using System.Windows.Forms;
using SportClub.Database;

namespace SportClub
{
    public partial class TruantsReportForm : Form
    {
        private DatabaseContext db;

        public TruantsReportForm()
        {
            InitializeComponent();
            db = new DatabaseContext();
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpEndDate.Value = DateTime.Now;
        }

        private void LoadReport()
        {
            try
            {
                var data = db.GetTruantsReport(
                    dtpStartDate.Value.Date,
                    dtpEndDate.Value.Date,
                    txtNameFilter.Text);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = data;

                // Настройка отображения столбцов
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["FullName"].HeaderText = "ФИО ребенка";
                    dataGridView1.Columns["Birthday"].HeaderText = "Дата рождения";
                    dataGridView1.Columns["ParentPhone"].HeaderText = "Телефон родителя";
                    dataGridView1.Columns["MissedDate"].HeaderText = "Дата пропуска";
                    dataGridView1.Columns["CoachName"].HeaderText = "Тренер";

                    // Форматирование дат
                    dataGridView1.Columns["Birthday"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    dataGridView1.Columns["MissedDate"].DefaultCellStyle.Format = "dd.MM.yyyy";

                    // Автоматическая ширина столбцов
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }

                if (data.Count == 0 && !string.IsNullOrWhiteSpace(txtNameFilter.Text))
                {
                    // Не показываем сообщение при фильтрации, просто пустая таблица
                }
                else if (data.Count == 0)
                {
                    MessageBox.Show("За выбранный период пропусков не найдено!",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void txtNameFilter_TextChanged(object sender, EventArgs e)
        {
            // Динамическое обновление при вводе текста
            LoadReport();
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