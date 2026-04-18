namespace SportClub
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnSportsmen;
        private System.Windows.Forms.Button btnCoaches;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnTruantsReport;
        private System.Windows.Forms.Button btnCoachStatistics;
        private System.Windows.Forms.Button btnChildActivity;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnSportsmen = new System.Windows.Forms.Button();
            this.btnCoaches = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.btnTruantsReport = new System.Windows.Forms.Button();
            this.btnCoachStatistics = new System.Windows.Forms.Button();
            this.btnChildActivity = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(120, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Спортивный клуб «Старт»";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnSportsmen
            this.btnSportsmen.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnSportsmen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSportsmen.Location = new System.Drawing.Point(50, 100);
            this.btnSportsmen.Name = "btnSportsmen";
            this.btnSportsmen.Size = new System.Drawing.Size(200, 60);
            this.btnSportsmen.TabIndex = 1;
            this.btnSportsmen.Text = "🏃 Спортсмены";
            this.btnSportsmen.UseVisualStyleBackColor = false;
            this.btnSportsmen.Click += new System.EventHandler(this.btnSportsmen_Click);

            // btnCoaches
            this.btnCoaches.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnCoaches.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCoaches.Location = new System.Drawing.Point(300, 100);
            this.btnCoaches.Name = "btnCoaches";
            this.btnCoaches.Size = new System.Drawing.Size(200, 60);
            this.btnCoaches.TabIndex = 2;
            this.btnCoaches.Text = "👨‍🏫 Тренеры";
            this.btnCoaches.UseVisualStyleBackColor = false;
            this.btnCoaches.Click += new System.EventHandler(this.btnCoaches_Click);

            // btnAttendance
            this.btnAttendance.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAttendance.Location = new System.Drawing.Point(550, 100);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(200, 60);
            this.btnAttendance.TabIndex = 3;
            this.btnAttendance.Text = "📝 Посещаемость";
            this.btnAttendance.UseVisualStyleBackColor = false;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);

            // btnTruantsReport
            this.btnTruantsReport.BackColor = System.Drawing.Color.LightCoral;
            this.btnTruantsReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTruantsReport.Location = new System.Drawing.Point(50, 200);
            this.btnTruantsReport.Name = "btnTruantsReport";
            this.btnTruantsReport.Size = new System.Drawing.Size(200, 60);
            this.btnTruantsReport.TabIndex = 4;
            this.btnTruantsReport.Text = "📊 Отчёт «Прогульщики»";
            this.btnTruantsReport.UseVisualStyleBackColor = false;
            this.btnTruantsReport.Click += new System.EventHandler(this.btnTruantsReport_Click);

            // btnCoachStatistics
            this.btnCoachStatistics.BackColor = System.Drawing.Color.LightGreen;
            this.btnCoachStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCoachStatistics.Location = new System.Drawing.Point(300, 200);
            this.btnCoachStatistics.Name = "btnCoachStatistics";
            this.btnCoachStatistics.Size = new System.Drawing.Size(200, 60);
            this.btnCoachStatistics.TabIndex = 5;
            this.btnCoachStatistics.Text = "📈 Статистика тренеров";
            this.btnCoachStatistics.UseVisualStyleBackColor = false;
            this.btnCoachStatistics.Click += new System.EventHandler(this.btnCoachStatistics_Click);

            // btnChildActivity
            this.btnChildActivity.BackColor = System.Drawing.Color.Khaki;
            this.btnChildActivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnChildActivity.Location = new System.Drawing.Point(550, 200);
            this.btnChildActivity.Name = "btnChildActivity";
            this.btnChildActivity.Size = new System.Drawing.Size(200, 60);
            this.btnChildActivity.TabIndex = 6;
            this.btnChildActivity.Text = "👶 Активность ребёнка";
            this.btnChildActivity.UseVisualStyleBackColor = false;
            this.btnChildActivity.Click += new System.EventHandler(this.btnChildActivity_Click);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 300);
            this.Controls.Add(this.btnChildActivity);
            this.Controls.Add(this.btnCoachStatistics);
            this.Controls.Add(this.btnTruantsReport);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.btnCoaches);
            this.Controls.Add(this.btnSportsmen);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спортивный клуб «Старт»";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}