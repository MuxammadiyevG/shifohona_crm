using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace shifohona
{
    public partial class PatientsForm : Form
    {
        private DataGridView patientsGrid;
        private TextBox searchBox;
        private Button addButton, editButton, deleteButton, exportButton;
        private Panel formPanel;
        private bool isEditMode = false;
        private int editingId = 0;

        public PatientsForm()
        {
            InitializeComponent_();
            SetupUI();
            LoadPatients();
        }

        private void InitializeComponent_()
        {
            this.Text = "Bemorlarni boshqarish";
            this.Size = new Size(1200, 750);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupUI()
        {
            // Header
            Label headerLabel = new Label()
            {
                Text = "👥 Bemorlarni boshqarish",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Search
            Label searchLabel = new Label()
            {
                Text = "🔎 Qidirish:",
                Font = new Font("Segoe UI", 12F),
                Location = new Point(20, 80),
                AutoSize = true
            };

            searchBox = new TextBox()
            {
                Size = new Size(300, 35),
                Location = new Point(120, 75),
                Font = new Font("Segoe UI", 12F)
            };
            searchBox.TextChanged += SearchBox_TextChanged;

            // Buttons
            addButton = CreateButton("➕ Qo‘shish", new Point(450, 75), Color.FromArgb(46, 204, 113));
            editButton = CreateButton("✏️ Tahrirlash", new Point(600, 75), Color.FromArgb(52, 152, 219));
            deleteButton = CreateButton("🗑️ O‘chirish", new Point(750, 75), Color.FromArgb(231, 76, 60));
            exportButton = CreateButton("📄 CSV eksport", new Point(900, 75), Color.FromArgb(155, 89, 182));

            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;
            exportButton.Click += ExportButton_Click;

            // DataGridView
            patientsGrid = new DataGridView()
            {
                Location = new Point(20, 130),
                Size = new Size(700, 500),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                Font = new Font("Segoe UI", 11F),
                RowTemplate = { Height = 35 }
            };

            patientsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            patientsGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            patientsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            patientsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            patientsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            patientsGrid.EnableHeadersVisualStyles = false;
            patientsGrid.RowPostPaint += PatientsGrid_RowPostPaint;

            // Form Panel
            CreateFormPanel();

            this.Controls.AddRange(new Control[]
            {
                headerLabel, searchLabel, searchBox, addButton, editButton, deleteButton, exportButton, patientsGrid, formPanel
            });
        }

        private Button CreateButton(string text, Point location, Color color)
        {
            Button btn = new Button()
            {
                Text = text,
                Size = new Size(130, 40),
                Location = location,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color);
            return btn;
        }

        private void CreateFormPanel()
        {
            formPanel = new Panel()
            {
                Location = new Point(750, 130),
                Size = new Size(400, 500),
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            Label formTitle = new Label()
            {
                Name = "formTitle",
                Text = "Yangi bemor qo‘shish",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            CreateFormField(formPanel, "Ism Familiya:", "txtFullName", 60);
            CreateFormField(formPanel, "Tug‘ilgan sana:", "txtDob", 110);
            CreateFormField(formPanel, "Telefon:", "txtPhone", 160);
            CreateFormField(formPanel, "Manzil:", "txtAddress", 210);

            Label notesLabel = new Label()
            {
                Text = "Izoh:",
                Location = new Point(10, 260),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F)
            };

            TextBox notesBox = new TextBox()
            {
                Name = "txtNotes",
                Location = new Point(10, 285),
                Size = new Size(370, 100),
                Multiline = true,
                Font = new Font("Segoe UI", 11F)
            };

            Button saveButton = CreateButton("💾 Saqlash", new Point(50, 410), Color.FromArgb(46, 204, 113));
            Button cancelButton = CreateButton("❌ Bekor qilish", new Point(220, 410), Color.FromArgb(149, 165, 166));

            saveButton.Click += SaveButton_Click;
            cancelButton.Click += CancelButton_Click;

            formPanel.Controls.AddRange(new Control[]
            {
                formTitle, notesLabel, notesBox, saveButton, cancelButton
            });
        }

        private void CreateFormField(Panel parent, string labelText, string controlName, int y)
        {
            Label label = new Label()
            {
                Text = labelText,
                Location = new Point(10, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F)
            };

            TextBox textBox = new TextBox()
            {
                Name = controlName,
                Location = new Point(150, y - 5),
                Size = new Size(230, 30),
                Font = new Font("Segoe UI", 11F)
            };

            parent.Controls.AddRange(new Control[] { label, textBox });
        }

        private void LoadPatients(string searchTerm = "")
        {
            string query = "SELECT id, fullname AS 'Ism Familiya', dob AS 'Tug‘ilgan sana', phone AS 'Telefon', address AS 'Manzil' FROM Patients";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " WHERE fullname LIKE @search OR phone LIKE @search OR address LIKE @search";
            }

            SQLiteParameter[] parameters = null;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                parameters = new SQLiteParameter[] { new SQLiteParameter("@search", $"%{searchTerm}%") };
            }

            DataTable data = DatabaseHelper.ExecuteQuery(query, parameters);
            patientsGrid.DataSource = data;

            if (patientsGrid.Columns["id"] != null)
                patientsGrid.Columns["id"].Visible = false;
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadPatients(searchBox.Text);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            ShowForm("Yangi bemor qo‘shish", false);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (patientsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Tahrirlash uchun bemorni tanlang.", "Tanlanmagan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = patientsGrid.SelectedRows[0];
            editingId = Convert.ToInt32(row.Cells["id"].Value);

            string query = "SELECT * FROM Patients WHERE id = @id";
            SQLiteParameter[] parameters = { new SQLiteParameter("@id", editingId) };
            DataTable data = DatabaseHelper.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow patientData = data.Rows[0];
                formPanel.Controls["txtFullName"].Text = patientData["fullname"].ToString();
                formPanel.Controls["txtDob"].Text = patientData["dob"].ToString();
                formPanel.Controls["txtPhone"].Text = patientData["phone"].ToString();
                formPanel.Controls["txtAddress"].Text = patientData["address"].ToString();
                formPanel.Controls["txtNotes"].Text = patientData["notes"].ToString();
            }

            ShowForm("Bemorni tahrirlash", true);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (patientsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("O‘chirish uchun bemorni tanlang.", "Tanlanmagan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Haqiqatan ham ushbu bemorni o‘chirmoqchimisiz?", "O‘chirishni tasdiqlash",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int patientId = Convert.ToInt32(patientsGrid.SelectedRows[0].Cells["id"].Value);
                string query = "DELETE FROM Patients WHERE id = @id";
                SQLiteParameter[] parameters = { new SQLiteParameter("@id", patientId) };

                if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Bemor muvaffaqiyatli o‘chirildi!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatients();
                }
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "CSV fayllar (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = $"Bemorlar_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportToCsv(sfd.FileName);
            }
        }

        private void ExportToCsv(string fileName)
        {
            try
            {
                DataTable data = DatabaseHelper.ExecuteQuery("SELECT fullname, dob, phone, address, notes FROM Patients");
                StringBuilder csv = new StringBuilder();

                csv.AppendLine("Ism Familiya,Tug‘ilgan sana,Telefon,Manzil,Izoh");

                foreach (DataRow row in data.Rows)
                {
                    csv.AppendLine($"\"{row[0]}\",\"{row[1]}\",\"{row[2]}\",\"{row[3]}\",\"{row[4]}\"");
                }

                File.WriteAllText(fileName, csv.ToString());
                MessageBox.Show("Ma‘lumot muvaffaqiyatli eksport qilindi!", "Eksport tugadi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eksport amalga oshmadi: {ex.Message}", "Xato", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            formPanel.Controls["txtDob"].Text = "";
            formPanel.Controls["txtPhone"].Text = "";
            formPanel.Controls["txtAddress"].Text = "";
            formPanel.Controls["txtNotes"].Text = "";
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(formPanel.Controls["txtFullName"].Text))
            {
                MessageBox.Show("Ism familiya kiritilishi shart.", "Tekshirish xatosi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            SQLiteParameter[] parameters;

            if (isEditMode)
            {
                query = @"UPDATE Patients SET fullname=@fullname, dob=@dob, phone=@phone, address=@address, notes=@notes WHERE id=@id";
                parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@fullname", formPanel.Controls["txtFullName"].Text),
                    new SQLiteParameter("@dob", formPanel.Controls["txtDob"].Text),
                    new SQLiteParameter("@phone", formPanel.Controls["txtPhone"].Text),
                    new SQLiteParameter("@address", formPanel.Controls["txtAddress"].Text),
                    new SQLiteParameter("@notes", formPanel.Controls["txtNotes"].Text),
                    new SQLiteParameter("@id", editingId)
                };
            }
            else
            {
                query = @"INSERT INTO Patients (fullname, dob, phone, address, notes) VALUES (@fullname, @dob, @phone, @address, @notes)";
                parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@fullname", formPanel.Controls["txtFullName"].Text),
                    new SQLiteParameter("@dob", formPanel.Controls["txtDob"].Text),
                    new SQLiteParameter("@phone", formPanel.Controls["txtPhone"].Text),
                    new SQLiteParameter("@address", formPanel.Controls["txtAddress"].Text),
                    new SQLiteParameter("@notes", formPanel.Controls["txtNotes"].Text)
                };
            }

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show($"Bemor {(isEditMode ? "yangilandi" : "qo‘shildi")}!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                formPanel.Visible = false;
                LoadPatients();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            formPanel.Visible = false;
        }

        // Tartib raqami qo‘shish
        private void PatientsGrid_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(patientsGrid.RowHeadersDefaultCellStyle.ForeColor))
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
