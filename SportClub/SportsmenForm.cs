using System;
using System.Windows.Forms;
using SportClub.Database;
using SportClub.Models;

namespace SportClub
{
    public partial class SportsmenForm : Form
    {
        private DatabaseContext db;

        public SportsmenForm()
        {
            InitializeComponent();
            db = new DatabaseContext();
            LoadSportsmen();
        }

        private void LoadSportsmen()
        {
            dataGridView1.DataSource = null;
            var sportsmen = db.GetAllSportsmen();
            dataGridView1.DataSource = sportsmen;

            // Настройка отображения столбцов
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["FullName"].HeaderText = "ФИО спортсмена";
                dataGridView1.Columns["Birthday"].HeaderText = "Дата рождения";
                dataGridView1.Columns["ParentPhone"].HeaderText = "Телефон родителя";

                // Форматирование даты
                dataGridView1.Columns["Birthday"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Простая валидация телефона
            if (!txtPhone.Text.Contains("+7") && !txtPhone.Text.Contains("8"))
            {
                MessageBox.Show("Введите телефон в формате: +7 (XXX) XXX-XX-XX",
                    "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sportsman = new Sportsman
                {
                    FullName = txtFullName.Text,
                    Birthday = dateTimePicker1.Value.Date,
                    ParentPhone = txtPhone.Text
                };

                db.AddSportsman(sportsman);
                LoadSportsmen();
                ClearFields();

                MessageBox.Show("Спортсмен успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            dateTimePicker1.Value = DateTime.Now;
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