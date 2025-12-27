using System;
using System.Drawing;
using System.Windows.Forms;

namespace shifohona
{
    public partial class MainForm : Form
    {
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel topPanel;
        private Button currentActiveButton;
        private Form currentChildForm;

        public MainForm()
        {
            InitializeComponent_();
            SetupMainLayout();
            ShowDashboard();
        }

        private void InitializeComponent_()
        {
            this.Text = "Stomatologiya CRM";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9F);
        }

        private void SetupMainLayout()
        {
            topPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(41, 128, 185)
            };

            Label titleLabel = new Label()
            {
                Text = "🦷 Stomatologiya CRM",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 8),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label timeLabel = new Label()
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm"),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(25, 40), // aniq pastroqqa tushirilgan
                TextAlign = ContentAlignment.MiddleLeft
            };

            topPanel.Controls.AddRange(new Control[] { titleLabel, timeLabel });
            // Yon panel
            sidebarPanel = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(52, 73, 94)
            };

            // Asosiy panel
            mainPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(236, 240, 241)
            };

            // Tugmalar
            CreateSidebarButtons();

            this.Controls.AddRange(new Control[] { mainPanel, sidebarPanel, topPanel });
        }

        private void CreateSidebarButtons()
        {
            string[] buttonTexts =
            {
                "📊 Asosiy oyna",
                "👥 Bemorlar",
                "👨‍⚕️ Shifokorlar",
                "📅 Uchrashuvlar",
                "💰 To‘lovlar",
                "📈 Hisobotlar",
                "🚪 Chiqish"
            };

            int yPosition = 20;
            foreach (string text in buttonTexts)
            {
                Button btn = CreateSidebarButton(text, yPosition);
                sidebarPanel.Controls.Add(btn);
                yPosition += 60;
            }
        }

        private Button CreateSidebarButton(string text, int yPosition)
        {
            Button btn = new Button()
            {
                Text = text,
                Size = new Size(220, 50),
                Location = new Point(15, yPosition),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);

            btn.Click += (sender, e) => HandleSidebarClick(text, btn);

            return btn;
        }

        private void HandleSidebarClick(string buttonText, Button clickedButton)
        {
            if (buttonText.Contains("Chiqish"))
            {
                Application.Exit();
                return;
            }

            if (currentActiveButton != null)
                currentActiveButton.BackColor = Color.FromArgb(52, 73, 94);

            clickedButton.BackColor = Color.FromArgb(41, 128, 185);
            currentActiveButton = clickedButton;

            if (buttonText.Contains("Asosiy oyna")) ShowDashboard();
            else if (buttonText.Contains("Bemorlar")) ShowChildForm(new PatientsForm());
            else if (buttonText.Contains("Shifokorlar")) ShowChildForm(new DoctorsForm());
            else if (buttonText.Contains("Uchrashuvlar")) ShowChildForm(new AppointmentForm());
            else if (buttonText.Contains("To‘lovlar")) ShowChildForm(new BillingForm());
            else if (buttonText.Contains("Hisobotlar")) ShowChildForm(new ReportsForm());
        }

        private void ShowDashboard()
        {
            mainPanel.Controls.Clear();

            Panel dashboardPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(236, 240, 241),
                Padding = new Padding(20)
            };

            Label welcomeLabel = new Label()
            {
                Text = "Stomatologiya CRM tizimiga xush kelibsiz",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(30, 35)
            };

            Panel statsPanel = new Panel()
            {
                Location = new Point(30, 100),
                Size = new Size(1000, 120),
                BackColor = Color.Transparent
            };

            CreateStatsCard(statsPanel, "Bemorlar soni", GetRecordCount("Patients"), Color.FromArgb(46, 204, 113), 0);
            CreateStatsCard(statsPanel, "Shifokorlar soni", GetRecordCount("Doctors"), Color.FromArgb(52, 152, 219), 250);
            CreateStatsCard(statsPanel, "Bugungi uchrashuvlar", GetTodayAppointments(), Color.FromArgb(155, 89, 182), 500);
            CreateStatsCard(statsPanel, "To‘lanmagan hisoblar", GetPendingBills(), Color.FromArgb(231, 76, 60), 750);

            dashboardPanel.Controls.AddRange(new Control[] { welcomeLabel, statsPanel });
            mainPanel.Controls.Add(dashboardPanel);
        }

        private void CreateStatsCard(Panel parent, string title, string value, Color color, int x)
        {
            Panel card = new Panel()
            {
                Size = new Size(200, 100),
                Location = new Point(x, 0),
                BackColor = color
            };

            Label titleLabel = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(180, 30),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label valueLabel = new Label()
            {
                Text = value,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(180, 50),
                Location = new Point(10, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.AddRange(new Control[] { titleLabel, valueLabel });
            parent.Controls.Add(card);
        }

        private string GetRecordCount(string tableName)
        {
            try
            {
                var result = DatabaseHelper.ExecuteQuery($"SELECT COUNT(*) FROM {tableName}");
                return result.Rows.Count > 0 ? result.Rows[0][0].ToString() : "0";
            }
            catch { return "0"; }
        }

        private string GetTodayAppointments()
        {
            try
            {
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                var result = DatabaseHelper.ExecuteQuery($"SELECT COUNT(*) FROM Appointments WHERE date = '{today}'");
                return result.Rows.Count > 0 ? result.Rows[0][0].ToString() : "0";
            }
            catch { return "0"; }
        }

        private string GetPendingBills()
        {
            try
            {
                var result = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) FROM Billing WHERE paid = 0");
                return result.Rows.Count > 0 ? result.Rows[0][0].ToString() : "0";
            }
            catch { return "0"; }
        }

        private void ShowChildForm(Form childForm)
        {
            if (currentChildForm != null)
                currentChildForm.Dispose();

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
