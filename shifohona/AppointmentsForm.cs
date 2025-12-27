using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace shifohona
{
    public class AppointmentForm : Form
    {
        private DataGridView dgvAppointments;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;

        private Panel panelForm;
        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;

        private int? editingAppointmentId = null;

        public AppointmentForm()
        {
            this.Text = "📅 Uchrashuvlar";
            this.Size = new Size(950, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            InitDataGridView();
            InitButtons();
            InitFormPanel();

            LoadAppointments();
        }

        private void InitDataGridView()
        {
            dgvAppointments = new DataGridView()
            {
                Location = new Point(10, 10),
                Size = new Size(550, 520),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowTemplate = { Height = 35 },
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(44, 62, 80),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.LightGray
            };

            dgvAppointments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAppointments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dgvAppointments.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAppointments.EnableHeadersVisualStyles = false;

            this.Controls.Add(dgvAppointments);
        }

        private void InitButtons()
        {
            btnAdd = new Button() { Text = "➕ Qo'shish", Location = new Point(10, 540), Size = new Size(130, 40), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White };
            btnEdit = new Button() { Text = "✏️ Tahrirlash", Location = new Point(150, 540), Size = new Size(130, 40), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White };
            btnDelete = new Button() { Text = "🗑️ O'chirish", Location = new Point(290, 540), Size = new Size(130, 40), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            this.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
        }

        private void InitFormPanel()
        {
            panelForm = new Panel()
            {
                Location = new Point(580, 10),
                Size = new Size(350, 570),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            this.Controls.Add(panelForm);

            Label formTitle = new Label()
            {
                Text = "📅 Uchrashuv formasi",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelForm.Controls.Add(formTitle);

            int labelX = 10, inputX = 140, currentY = 60, spacingY = 60;

            Label lblPatient = new Label() { Text = "🧑‍🤝‍🧑 Bemor:", Location = new Point(labelX, currentY), AutoSize = true, Font = new Font("Segoe UI", 11F) };
            cmbPatient = new ComboBox() { Location = new Point(inputX, currentY - 5), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11F) };
            currentY += spacingY;

            Label lblDoctor = new Label() { Text = "👨‍⚕️ Shifokor:", Location = new Point(labelX, currentY), AutoSize = true, Font = new Font("Segoe UI", 11F) };
            cmbDoctor = new ComboBox() { Location = new Point(inputX, currentY - 5), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11F) };
            currentY += spacingY;

            Label lblDate = new Label() { Text = "📅 Sana:", Location = new Point(labelX, currentY), AutoSize = true, Font = new Font("Segoe UI", 11F) };
            dtpDate = new DateTimePicker() { Location = new Point(inputX, currentY - 5), Size = new Size(180, 30), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 11F) };
            currentY += spacingY;

            Label lblTime = new Label() { Text = "⏰ Vaqt:", Location = new Point(labelX, currentY), AutoSize = true, Font = new Font("Segoe UI", 11F) };
            dtpTime = new DateTimePicker() { Location = new Point(inputX, currentY - 5), Size = new Size(180, 30), Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = new Font("Segoe UI", 11F) };
            currentY += spacingY;

            Label lblStatus = new Label() { Text = "📌 Holat:", Location = new Point(labelX, currentY), AutoSize = true, Font = new Font("Segoe UI", 11F) };
            cmbStatus = new ComboBox() { Location = new Point(inputX, currentY - 5), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11F) };
            cmbStatus.Items.AddRange(new string[] { "Rejalashtirilgan", "Tasdiqlangan", "Yakunlangan", "Bekor qilingan" });
            currentY += spacingY;

            btnSave = new Button() { Text = "💾 Saqlash", Location = new Point(40, currentY), Size = new Size(120, 40), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, Font = new Font("Segoe UI", 11F) };
            btnCancel = new Button() { Text = "❌ Bekor qilish", Location = new Point(180, currentY), Size = new Size(120, 40), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, Font = new Font("Segoe UI", 11F) };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;

            panelForm.Controls.AddRange(new Control[] { lblPatient, cmbPatient, lblDoctor, cmbDoctor, lblDate, dtpDate, lblTime, dtpTime, lblStatus, cmbStatus, btnSave, btnCancel });

            LoadComboBoxData();
        }

        private void LoadComboBoxData()
        {
            try
            {
                DataTable patients = DatabaseHelper.ExecuteQuery("SELECT id, fullname FROM Patients");
                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "fullname";
                cmbPatient.ValueMember = "id";

                DataTable doctors = DatabaseHelper.ExecuteQuery("SELECT id, fullname FROM Doctors");
                cmbDoctor.DataSource = doctors;
                cmbDoctor.DisplayMember = "fullname";
                cmbDoctor.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ma’lumotlarni yuklashda xatolik: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAppointments()
        {
            try
            {
                string query = @"
                SELECT a.id, p.fullname AS Bemor, d.fullname AS Shifokor, a.date AS Sana, a.time AS Vaqt, a.status AS Holat
                FROM Appointments a
                JOIN Patients p ON a.patient_id = p.id
                JOIN Doctors d ON a.doctor_id = d.id";
                dgvAppointments.DataSource = DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Uchrashuvlarni yuklashda xatolik: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e) => ClearForm();
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Tahrirlash uchun uchrashuvni tanlang!", "Diqqat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            editingAppointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["id"].Value);
            LoadAppointmentToForm(editingAppointmentId.Value);
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("O'chirish uchun uchrashuvni tanlang!", "Diqqat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["id"].Value);
            if (MessageBox.Show("Uchrashuvni o'chirmoqchimisiz?", "Tasdiqlash", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Appointments WHERE id=@id", new SQLiteParameter[] { new SQLiteParameter("@id", id) });
                LoadAppointments();
                ClearForm();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPatient.SelectedValue == null || cmbDoctor.SelectedValue == null)
                {
                    MessageBox.Show("Bemor va shifokorni tanlang!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int patientId = Convert.ToInt32(cmbPatient.SelectedValue);
                int doctorId = Convert.ToInt32(cmbDoctor.SelectedValue);
                string date = dtpDate.Value.ToString("yyyy-MM-dd");
                string time = dtpTime.Value.ToString("HH:mm");
                string status = cmbStatus.SelectedItem?.ToString() ?? "Rejalashtirilgan";

                string query;
                SQLiteParameter[] parameters;

                if (editingAppointmentId == null)
                {
                    query = @"INSERT INTO Appointments (patient_id, doctor_id, date, time, status) 
                              VALUES (@p, @d, @date, @time, @status)";
                    parameters = new SQLiteParameter[]
                    {
                        new SQLiteParameter("@p", patientId),
                        new SQLiteParameter("@d", doctorId),
                        new SQLiteParameter("@date", date),
                        new SQLiteParameter("@time", time),
                        new SQLiteParameter("@status", status)
                    };
                }
                else
                {
                    query = @"UPDATE Appointments 
                              SET patient_id=@p, doctor_id=@d, date=@date, time=@time, status=@status 
                              WHERE id=@id";
                    parameters = new SQLiteParameter[]
                    {
                        new SQLiteParameter("@p", patientId),
                        new SQLiteParameter("@d", doctorId),
                        new SQLiteParameter("@date", date),
                        new SQLiteParameter("@time", time),
                        new SQLiteParameter("@status", status),
                        new SQLiteParameter("@id", editingAppointmentId.Value)
                    };
                }

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("✅ Uchrashuv muvaffaqiyatli saqlandi!", "Ma’lumot", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointments();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Saqlashda xatolik: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e) => ClearForm();

        private void ClearForm()
        {
            editingAppointmentId = null;
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            dtpDate.Value = DateTime.Now;
            dtpTime.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
        }

        private void LoadAppointmentToForm(int id)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Appointments WHERE id=@id", new SQLiteParameter[] { new SQLiteParameter("@id", id) });
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    cmbPatient.SelectedValue = row["patient_id"];
                    cmbDoctor.SelectedValue = row["doctor_id"];
                    dtpDate.Value = DateTime.Parse(row["date"].ToString());
                    dtpTime.Value = DateTime.Parse(row["time"].ToString());
                    cmbStatus.SelectedItem = row["status"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Uchrashuvni yuklashda xatolik: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
