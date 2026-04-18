using System;
using System.Windows.Forms;

namespace SportClub
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSportsmen_Click(object sender, EventArgs e)
        {
            using (var form = new SportsmenForm())
            {
                form.ShowDialog();
            }
        }

        private void btnCoaches_Click(object sender, EventArgs e)
        {
            using (var form = new CoachesForm())
            {
                form.ShowDialog();
            }
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            using (var form = new AttendanceForm())
            {
                form.ShowDialog();
            }
        }

        private void btnTruantsReport_Click(object sender, EventArgs e)
        {
            using (var form = new TruantsReportForm())
            {
                form.ShowDialog();
            }
        }

        private void btnCoachStatistics_Click(object sender, EventArgs e)
        {
            using (var form = new CoachStatisticsForm())
            {
                form.ShowDialog();
            }
        }

        private void btnChildActivity_Click(object sender, EventArgs e)
        {
            using (var form = new ChildActivityForm())
            {
                form.ShowDialog();
            }
        }
    }
}