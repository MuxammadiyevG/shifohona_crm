using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace shifohona
{
    public partial class BillingForm : Form
    {
        private DataGridView billingGrid;
        private TextBox searchBox;
        private Button addButton, editButton, deleteButton, markPaidButton;
        private Panel formPanel;
        private ComboBox cmbAppointment, cmbPaymentMethod;
        private TextBox txtAmount;
        private CheckBox chkPaid;
        private bool isEditMode = false;
        private int editingId = 0;

        public BillingForm()
        {
            InitializeComponent_();
            SetupUI();
            LoadBilling();
        }

        private void InitializeComponent_()
        {
            this.Text = "To‘lovlarni boshqarish";
            this.Size = new Size(1100, 750);
            this.BackColor = Color.White;
        }

        private void SetupUI()
        {
            Label headerLabel = new Label()
            {
                Text = "💰 To‘lovlarni boshqarish",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Label searchLabel = new Label()
            {
                Text = "Qidiruv:",
                Font = new Font("Segoe UI", 12F),
                Location = new Point(20, 80),
                AutoSize = true
            };

            searchBox = new TextBox()
            {
                Size = new Size(300, 30),
                Location = new Point(100, 77),
                Font = new Font("Segoe UI", 11F)
            };
            searchBox.TextChanged += SearchBox_TextChanged;

            addButton = CreateButton("➕ Qo‘shish", new Point(420, 75), Color.FromArgb(46, 204, 113));
            editButton = CreateButton("✏️ Tahrirlash", new Point(560, 75), Color.FromArgb(52, 152, 219));
            markPaidButton = CreateButton("✅ To‘langan", new Point(700, 75), Color.FromArgb(39, 174, 96));
            deleteButton = CreateButton("🗑️ O‘chirish", new Point(840, 75), Color.FromArgb(231, 76, 60));

            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            markPaidButton.Click += MarkPaidButton_Click;
            deleteButton.Click += DeleteButton_Click;

            billingGrid = new DataGridView()
            {
                Location = new Point(20, 120),
                Size = new Size(740, 550),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                Font = new Font("Segoe UI", 11F),
                RowTemplate = { Height = 39 }
            };

            // DataGridView dizayni
            billingGrid.EnableHeadersVisualStyles = false;
            billingGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            billingGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            billingGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            billingGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            billingGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            billingGrid.RowHeadersVisible = false;

            CreateFormPanel();

            this.Controls.AddRange(new Control[]
            {
                headerLabel, searchLabel, searchBox,
                addButton, editButton, markPaidButton, deleteButton,
                billingGrid, formPanel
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
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void CreateFormPanel()
        {
            formPanel = new Panel()
            {
                Location = new Point(780, 120),
                Size = new Size(300, 550),
                BackColor = Color.FromArgb(249, 249, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            Label formTitle = new Label()
            {
                Name = "formTitle",
                Text = "Yangi to‘lov qo‘shish",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            int lblX = 10, inputX = 10, currentY = 60, spacing = 60;

            // Uchrashuv
            Label lblAppointment = new Label() { Text = "Uchrashuv:", Location = new Point(lblX, currentY), AutoSize = true, Font = new Font("Segoe UI", 12F) };
            currentY += 25;
            cmbAppointment = new ComboBox() { Location = new Point(inputX, currentY), Size = new Size(280, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11F) };
            currentY += spacing;

            // Miqdor
            Label lblAmount = new Label() { Text = "Miqdor:", Location = new Point(lblX, currentY), AutoSize = true, Font = new Font("Segoe UI", 12F) };
            txtAmount = new TextBox() { Location = new Point(inputX, currentY + 25), Size = new Size(280, 30), Font = new Font("Segoe UI", 11F) };
            Label lblCurrency = new Label() { Text = "so'm", Location = new Point(inputX + 290, currentY + 28), AutoSize = true, Font = new Font("Segoe UI", 11F) };
            currentY += spacing;

            // To‘lov turi
            Label lblMethod = new Label() { Text = "To‘lov turi:", Location = new Point(lblX, currentY), AutoSize = true, Font = new Font("Segoe UI", 12F) };
            currentY += 25;
            cmbPaymentMethod = new ComboBox() { Location = new Point(inputX, currentY), Size = new Size(280, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11F) };
            cmbPaymentMethod.Items.AddRange(new string[] { "Naqd", "Karta", "Cheque", "Sug‘urta", "Bank o‘tkazmasi" });
            currentY += spacing;

            // To‘langan
            chkPaid = new CheckBox() { Text = "To‘langan", Location = new Point(lblX, currentY), AutoSize = true, Font = new Font("Segoe UI", 12F) };
            currentY += spacing;

            // Tugmalar
            Button saveButton = CreateButton("💾 Saqlash", new Point(30, currentY), Color.FromArgb(46, 204, 113));
            Button cancelButton = CreateButton("❌ Bekor qilish", new Point(160, currentY), Color.FromArgb(149, 165, 166));

            // Click eventlarini biriktiramiz
            saveButton.Click += SaveButton_Click;
            cancelButton.Click += CancelButton_Click;

            formPanel.Controls.AddRange(new Control[]
            {
                formTitle, lblAppointment, cmbAppointment,
                lblAmount, txtAmount, lblCurrency,
                lblMethod, cmbPaymentMethod,
                chkPaid, saveButton, cancelButton
            });

            LoadAppointmentData();
        }

        private void LoadAppointmentData()
        {
            string query = @"SELECT a.id, (p.fullname || ' - ' || d.fullname || ' (' || a.date || ')') AS appointment_info
                            FROM Appointments a
                            LEFT JOIN Patients p ON a.patient_id = p.id
                            LEFT JOIN Doctors d ON a.doctor_id = d.id
                            WHERE a.status = 'Yakunlangan'
                            ORDER BY a.date DESC";

            DataTable appointments = DatabaseHelper.ExecuteQuery(query);
            cmbAppointment.DisplayMember = "appointment_info";
            cmbAppointment.ValueMember = "id";
            cmbAppointment.DataSource = appointments;
        }

        private void LoadBilling(string searchTerm = "")
        {
            string query = @"SELECT b.id, 
                                  p.fullname AS 'Bemor', 
                                  d.fullname AS 'Shifokor', 
                                  a.date AS 'Sana',
                                  b.amount AS 'Miqdor ($)', 
                                  CASE WHEN b.paid = 1 THEN 'To‘langan' ELSE 'To‘lanmagan' END AS 'Holat',
                                  b.method AS 'To‘lov turi'
                            FROM Billing b
                            LEFT JOIN Appointments a ON b.appointment_id = a.id
                            LEFT JOIN Patients p ON a.patient_id = p.id
                            LEFT JOIN Doctors d ON a.doctor_id = d.id";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " WHERE p.fullname LIKE @search OR d.fullname LIKE @search OR b.method LIKE @search";
            }

            query += " ORDER BY b.id DESC";

            SQLiteParameter[] parameters = null;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                parameters = new SQLiteParameter[] { new SQLiteParameter("@search", $"%{searchTerm}%") };
            }

            DataTable data = DatabaseHelper.ExecuteQuery(query, parameters);
            billingGrid.DataSource = data;

            if (billingGrid.Columns["id"] != null)
                billingGrid.Columns["id"].Visible = false;

            foreach (DataGridViewRow row in billingGrid.Rows)
            {
                if (row.Cells["Holat"].Value?.ToString() == "To‘lanmagan")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 245);
                else if (row.Cells["Holat"].Value?.ToString() == "To‘langan")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(245, 255, 245);
            }
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadBilling(searchBox.Text);
        }

        private void AddButton_Click(object sender, EventArgs e) => ShowForm("Yangi to‘lov qo‘shish", false);

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (billingGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Tahrirlash uchun to‘lovni tanlang.", "Xabar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = billingGrid.SelectedRows[0];
            editingId = Convert.ToInt32(row.Cells["id"].Value);

            string query = "SELECT * FROM Billing WHERE id = @id";
            SQLiteParameter[] parameters = { new SQLiteParameter("@id", editingId) };
            DataTable data = DatabaseHelper.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow billingData = data.Rows[0];
                cmbAppointment.SelectedValue = billingData["appointment_id"];
                txtAmount.Text = billingData["amount"].ToString();
                cmbPaymentMethod.Text = billingData["method"].ToString();
                chkPaid.Checked = Convert.ToBoolean(billingData["paid"]);
            }

            ShowForm("To‘lovni tahrirlash", true);
        }

        private void MarkPaidButton_Click(object sender, EventArgs e)
        {
            if (billingGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("To‘langan deb belgilash uchun to‘lovni tanlang.", "Xabar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int billId = Convert.ToInt32(billingGrid.SelectedRows[0].Cells["id"].Value);
            string query = "UPDATE Billing SET paid = 1 WHERE id = @id";
            SQLiteParameter[] parameters = { new SQLiteParameter("@id", billId) };

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("To‘lov muvaffaqiyatli to‘langan deb belgilandi!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBilling();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (billingGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("O‘chirish uchun to‘lovni tanlang.", "Xabar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Ushbu to‘lovni o‘chirishni istaysizmi?", "Tasdiqlash",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int billId = Convert.ToInt32(billingGrid.SelectedRows[0].Cells["id"].Value);
                string query = "DELETE FROM Billing WHERE id = @id";
                SQLiteParameter[] parameters = { new SQLiteParameter("@id", billId) };

                if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("To‘lov muvaffaqiyatli o‘chirildi!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBilling();
                }
            }
        }

        private void ShowForm(string title, bool editMode)
        {
            isEditMode = editMode;
            formPanel.Controls["formTitle"].Text = title;

            if (!editMode) ClearForm();

            formPanel.Visible = true;
        }

        private void ClearForm()
        {
            if (cmbAppointment.Items.Count > 0) cmbAppointment.SelectedIndex = 0;
            txtAmount.Text = "";
            if (cmbPaymentMethod.Items.Count > 0) cmbPaymentMethod.SelectedIndex = 0;
            chkPaid.Checked = false;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (cmbAppointment.SelectedValue == null)
            {
                MessageBox.Show("Iltimos, uchrashuvni tanlang.", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Iltimos, to‘g‘ri summani kiriting.", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            SQLiteParameter[] parameters;

            if (isEditMode)
            {
                query = @"UPDATE Billing SET appointment_id=@appointment_id, amount=@amount, paid=@paid, method=@method WHERE id=@id";
                parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@appointment_id", cmbAppointment.SelectedValue),
                    new SQLiteParameter("@amount", amount),
                    new SQLiteParameter("@paid", chkPaid.Checked ? 1 : 0),
                    new SQLiteParameter("@method", cmbPaymentMethod.Text),
                    new SQLiteParameter("@id", editingId)
                };
            }
            else
            {
                query = @"INSERT INTO Billing (appointment_id, amount, paid, method) VALUES (@appointment_id, @amount, @paid, @method)";
                parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@appointment_id", cmbAppointment.SelectedValue),
                    new SQLiteParameter("@amount", amount),
                    new SQLiteParameter("@paid", chkPaid.Checked ? 1 : 0),
                    new SQLiteParameter("@method", cmbPaymentMethod.Text)
                };
            }

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show($"To‘lov {(isEditMode ? "tahrirlandi" : "qo‘shildi")}!", "Muvaffaqiyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                formPanel.Visible = false;
                LoadBilling();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            formPanel.Visible = false;
        }
    }
}
