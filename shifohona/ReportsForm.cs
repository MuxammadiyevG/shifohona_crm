using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace shifohona
{
    public partial class ReportsForm : Form
    {
        private Panel statsPanel;
        private Label totalPatientsLabel, totalRevenueLabel, avgRevenueLabel, mostVisitedDoctorLabel;

        public ReportsForm()
        {
            InitializeComponent();
            SetupUI();
            LoadReports();
        }

        private void SetupUI()
        {
            this.Text = "📊 Klinik Hisobotlar";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            statsPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.White
            };

            this.Controls.Add(statsPanel);

            // Statistik kartochkalar
            CreateStatsCard("👥 Umumiy Bemorlar", "totalPatients", Color.FromArgb(52, 152, 219), 20, 20);
            CreateStatsCard("💰 Umumiy Daromad", "totalRevenue", Color.FromArgb(46, 204, 113), 260, 20);
            CreateStatsCard("📊 O‘rtacha Daromad", "avgRevenue", Color.FromArgb(241, 196, 15), 500, 20);
            CreateStatsCard("🩺 Eng Ko‘p Tashrif Buyurilgan Shifokor", "topDoctor", Color.FromArgb(231, 76, 60), 20, 160);
        }

        private void CreateStatsCard(string title, string labelName, Color color, int x, int y)
        {
            Panel card = new Panel()
            {
                Size = new Size(220, 120),
                Location = new Point(x, y),
                BackColor = color,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label titleLabel = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(200, 30),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label valueLabel = new Label()
            {
                Name = labelName,
                Text = "Yuklanmoqda...",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(200, 70),
                Location = new Point(10, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // labelName ga qarab field’ga saqlaymiz
            switch (labelName)
            {
                case "totalPatients": totalPatientsLabel = valueLabel; break;
                case "totalRevenue": totalRevenueLabel = valueLabel; break;
                case "avgRevenue": avgRevenueLabel = valueLabel; break;
                case "topDoctor": mostVisitedDoctorLabel = valueLabel; break;
            }

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            statsPanel.Controls.Add(card);
        }

        private void LoadReports()
        {
            try
            {
                // Umumiy bemorlar
                DataTable patientsData = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) AS count FROM Patients");
                if (patientsData.Rows.Count > 0)
                {
                    totalPatientsLabel.Text = patientsData.Rows[0]["count"].ToString();
                }

                // Umumiy daromad
                DataTable revenueData = DatabaseHelper.ExecuteQuery("SELECT COALESCE(SUM(amount), 0) AS total FROM Billing WHERE paid = 1");
                if (revenueData.Rows.Count > 0)
                {
                    decimal totalRevenue = Convert.ToDecimal(revenueData.Rows[0]["total"]);
                    totalRevenueLabel.Text = $"{totalRevenue:N0} so'm";
                }

                // O‘rtacha daromad
                DataTable avgRevenueData = DatabaseHelper.ExecuteQuery("SELECT COALESCE(AVG(amount), 0) AS avg FROM Billing WHERE paid = 1");
                if (avgRevenueData.Rows.Count > 0)
                {
                    decimal avgRevenue = Convert.ToDecimal(avgRevenueData.Rows[0]["avg"]);
                    avgRevenueLabel.Text = $"{avgRevenue:N0} so'm";
                }

                // Eng ko‘p tashrif buyurilgan shifokor
                DataTable topDoctorData = DatabaseHelper.ExecuteQuery(@"
            SELECT d.fullname, COUNT(a.id) as appointment_count
            FROM Doctors d
            LEFT JOIN Appointments a ON d.id = a.doctor_id
            GROUP BY d.id, d.fullname
            ORDER BY appointment_count DESC
            LIMIT 1");

                if (topDoctorData.Rows.Count > 0)
                {
                    string doctorName = topDoctorData.Rows[0]["fullname"].ToString();
                    string appointmentCount = topDoctorData.Rows[0]["appointment_count"].ToString();
                    mostVisitedDoctorLabel.Text = $"{doctorName}\n({appointmentCount} ta tashrif)";
                }
                else
                {
                    mostVisitedDoctorLabel.Text = "Ma’lumot topilmadi";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hisobotlarni yuklashda xato: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
