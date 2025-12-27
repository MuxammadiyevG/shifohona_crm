using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace shifohona
{
    public partial class DoctorsForm : Form
    {
        private DataGridView doctorsGrid;
        private TextBox searchBox;
        private Button addButton, editButton, deleteButton;
        private Panel formPanel;
        private bool isEditMode = false;
        private int editingId = 0;

        public DoctorsForm()
        {
            InitializeComponent_();
            SetupUI();
            LoadDoctors();
        }

        private void InitializeComponent_()
        {
            this.Text = "Shifokorlarni boshqarish";
            this.Size = new Size(1100, 750);
            this.BackColor = Color.White;
        }

        private void SetupUI()
        {
            // Header
            Label headerLabel = new Label()
            {
                Text = "👨‍⚕️ Shifokorlarni boshqarish",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Qidiruv
            Label searchLabel = new Label()
            {
                Text = "Qidiruv:",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(20, 80),
                AutoSize = true
            };

            searchBox = new TextBox()
            {
                Size = new Size(300, 30),
                Location = new Point(90, 77),
                Font = new Font("Segoe UI", 11F)
            };
            searchBox.TextChanged += SearchBox_TextChanged;

            // Tugmalar
            addButton = CreateButton("➕ Shifokor qo‘shish", new Point(420, 75), Color.FromArgb(46, 204, 113));
            editButton = CreateButton("✏️ Tahrirlash", new Point(600, 75), Color.FromArgb(52, 152, 219));
            deleteButton = CreateButton("🗑️ O‘chirish", new Point(750, 75), Color.FromArgb(231, 76, 60));

            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;

            // Jadval
            doctorsGrid = new DataGridView()
            {
                Location = new Point(20, 130),
                Size = new Size(620, 480),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                Font = new Font("Segoe UI", 10F),
                RowTemplate = { Height = 35 }
            };

            doctorsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            doctorsGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            doctorsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            doctorsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            doctorsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            doctorsGrid.ColumnHeadersHeight = 40;
            doctorsGrid.EnableHeadersVisualStyles = false;

            doctorsGrid.RowPostPaint += DoctorsGrid_RowPostPaint;

            // Form paneli
            CreateFormPanel();

            this.Controls.AddRange(new Control[]
            {
                headerLabel, searchLabel, searchBox, addButton, editButton, deleteButton, doctorsGrid, formPanel
            });
        }

        private Button CreateButton(string text, Point location, Color color)
        {
            Button btn = new Button()
            {
                Text = text,
                Size = new Size(160, 40),
                Location = location,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void CreateFormPanel()
        {
            formPanel = new Panel()
            {
                Location = new Point(660, 130),
                Size = new Size(400, 480),
                BackColor = Color.FromArgb(249, 249, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            Label formTitle = new Label()
            {
                Name = "formTitle",
                Text = "Yangi shifokor qo‘shish",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(10, 15),
                AutoSize = true,
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // Maydonlar
            CreateFormField(formPanel, "Ism va Familiya:", "txtFullName", 70);
            CreateFormField(formPanel, "Mutaxassisligi:", "txtSpecialization", 120);
            CreateFormField(formPanel, "Telefon:", "txtPhone", 170);
            CreateFormField(formPanel, "Ish jadvali:", "txtSchedule", 220);

            Button saveButton = CreateButton("💾 Saqlash", new Point(50, 400), Color.FromArgb(46, 204, 113));
            Button cancelButton = CreateButton("❌ Bekor qilish", new Point(220, 400), Color.FromArgb(149, 165, 166));

            saveButton.Click += SaveButton_Click;
            cancelButton.Click += CancelButton_Click;

            formPanel.Controls.AddRange(new Control[]
            {
                formTitle, saveButton, cancelButton
            });
        }

        private void CreateFormField(Panel parent, string labelText, string controlName, int y)
        {
            Label label = new Label()
            {
                Text = labelText,
                Location = new Point(10, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F)
            };

            TextBox textBox = new TextBox()
            {
                Name = controlName,
                Location = new Point(150, y - 3),
                Size = new Size(220, 28),
                Font = new Font("Segoe UI", 11F)
            };

            parent.Controls.AddRange(new Control[] { label, textBox });
        }

        private void LoadDoctors(string searchTerm = "")
        {
            string query = "SELECT id, fullname AS 'Ism Familiya', specialization AS 'Mutaxassisligi', phone AS 'Telefon', schedule AS 'Jadval' FROM Doctors";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " WHERE fullname LIKE @search OR specialization LIKE @search OR phone LIKE @search";
            }

            SQLiteParameter[] parameters = null;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                parameters = new SQLiteParameter[] { new SQLiteParameter("@search", $"%{searchTerm}%") };
            }

            DataTable data = DatabaseHelper.ExecuteQuery(query, parameters);
            doctorsGrid.DataSource = data;

            if (doctorsGrid.Columns["id"] != null)
                doctorsGrid.Columns["id"].Visible = false;
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadDoctors(searchBox.Text);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            ShowForm("Yangi shifokor qo‘shish", false);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (doctorsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Tahrirlash uchun shifokor tanlang!", "Xabar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = doctorsGrid.SelectedRows[0];
            editingId = Convert.ToInt32(row.Cells["id"].Value);

            string query = "SELECT * FROM Doctors WHERE id = @id";
            SQLiteParameter[] parameters = { new SQLiteParameter("@id", editingId) };
            DataTable data = DatabaseHelper.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow doctorData = data.Rows[0];
                formPanel.Controls["txtFullName"].Text = doctorData["fullname"].ToString();
                formPanel.Controls["txtSpecialization"].Text = doctorData["specialization"].ToString();
                formPanel.Controls["txtPhone"].Text = doctorData["phone"].ToString();
                formPanel.Controls["txtSchedule"].Text = doctorData["schedule"].ToString();
            }

            ShowForm("Shifokorni tahrirlash", true);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (doctorsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("O‘chirish uchun shifokor tanlang!", "Xabar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Ushbu shifokorni o‘chirishni xohlaysizmi?", "Tasdiqlash",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int doctorId = Convert.ToInt32(doctorsGrid.SelectedRows[0].Cells["id"].Value);
                string query = "DELETE FROM Doctors WHERE id = @id";
                SQLiteParameter[] parameters = { new SQLiteParameter("@id", doctorId) };

                if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Shifokor muvaffaqiyatli o‘chirildi!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDoctors();
                }
            }
        }

        private void ShowForm(string title, bool editMode)
        {
            isEditMode = editMode;
            formPanel.Controls["formTitle"].Text = title;

            if (!editMode)
            {
                ClearForm();
            }

            formPanel.Visible = true;
        }

        private void ClearForm()
        {
            formPanel.Controls["txtFullName"].Text = "";
            formPanel.Controls["txtSpecialization"].Text = "";
            formPanel.Controls["txtPhone"].Text = "";
            formPanel.Controls["txtSchedule"].Text = "";
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(formPanel.Controls["txtFullName"].Text))
            {
                MessageBox.Show("Ism va Familiya majburiy maydon!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            SQLiteParameter[] parameters;

            if (isEditMode)
            {
                query = @"UPDATE Doctors SET fullname=@fullname, specialization=@specialization, phone=@phone, schedule=@schedule WHERE id=@id";
                parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@fullname", formPanel.Controls["txtFullName"].Text),
                    new SQLiteParameter("@specialization", formPanel.Controls["txtSpecialization"].Text),
                    new SQLiteParameter("@phone", formPanel.Controls["txtPhone"].Text),
                    new SQLiteParameter("@schedule", formPanel.Controls["txtSchedule"].Text),
                    new SQLiteParameter("@id", editingId)
                };
            }
            else
            {
                query = @"INSERT INTO Doctors (fullname, specialization, phone, schedule) VALUES (@fullname, @specialization, @phone, @schedule)";
                parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@fullname", formPanel.Controls["txtFullName"].Text),
                    new SQLiteParameter("@specialization", formPanel.Controls["txtSpecialization"].Text),
                    new SQLiteParameter("@phone", formPanel.Controls["txtPhone"].Text),
                    new SQLiteParameter("@schedule", formPanel.Controls["txtSchedule"].Text)
                };
            }

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show($"Shifokor {(isEditMode ? "tahrirlandi" : "qo‘shildi")}!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                formPanel.Visible = false;
                LoadDoctors();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            formPanel.Visible = false;
        }

        // Jadvalga tartib raqami qo‘shish
        private void DoctorsGrid_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(doctorsGrid.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(
                    (e.RowIndex + 1).ToString(),
                    e.InheritedRowStyle.Font,
                    b,
                    e.RowBounds.Location.X + 10,
                    e.RowBounds.Location.Y + 5
                );
            }
        }
    }
}
