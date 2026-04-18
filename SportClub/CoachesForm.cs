using System;
using System.Windows.Forms;
using SportClub.Database;
using SportClub.Models;

namespace SportClub
{
    public partial class CoachesForm : Form
    {
        private DatabaseContext db;

        public CoachesForm()
        {
            InitializeComponent();
            db = new DatabaseContext();
            LoadCoaches();
        }

        private void LoadCoaches()
        {
            dataGridView1.DataSource = null;
            var coaches = db.GetAllCoaches();
            dataGridView1.DataSource = coaches;

            // Настройка отображения столбцов
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["FullName"].HeaderText = "ФИО тренера";
                dataGridView1.Columns["SportType"].HeaderText = "Вид спорта";

                // Автоматическая ширина столбцов
                dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО тренера!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSportType.SelectedItem == null)
            {
                MessageBox.Show("Выберите вид спорта!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var coach = new Coach
                {
                    FullName = txtFullName.Text,
                    SportType = cmbSportType.SelectedItem.ToString()
                };

                db.AddCoach(coach);
                LoadCoaches();

                txtFullName.Clear();
                cmbSportType.SelectedIndex = -1;

                MessageBox.Show("Тренер успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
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