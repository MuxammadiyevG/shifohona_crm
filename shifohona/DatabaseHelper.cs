using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace shifohona
{
    public static class DatabaseHelper
    {
        // Biz baza faylini aniq joyda saqlaymiz: ilova katalogi
        private static readonly string dbFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "clinic.db");
        private static readonly string connectionString = $"Data Source={dbFilePath};Version=3;";

        /// <summary>
        /// Baza va kerakli jadvallarni yaratadi (agar yo'q bo'lsa).
        /// Ushbu metodni dastur ishga tushganda bir marta chaqirish kifoya.
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                // Agar fayl bo'lmasa — yaratiladi (SQLiteConnection.CreateFile ham ishlaydi, lekin CreateFile faqat fayl yaratadi)
                if (!File.Exists(dbFilePath))
                {
                    SQLiteConnection.CreateFile(dbFilePath);
                }

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    // Jadvallarni yaratamiz (IF NOT EXISTS bilan)
                    string[] createTableSql = new string[]
                    {
                        @"CREATE TABLE IF NOT EXISTS Patients (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            fullname TEXT NOT NULL,
                            dob TEXT,
                            phone TEXT,
                            address TEXT,
                            notes TEXT
                        );",
                        @"CREATE TABLE IF NOT EXISTS Doctors (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            fullname TEXT NOT NULL,
                            specialization TEXT,
                            phone TEXT,
                            schedule TEXT
                        );",
                        @"CREATE TABLE IF NOT EXISTS Appointments (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            patient_id INTEGER,
                            doctor_id INTEGER,
                            date TEXT,
                            time TEXT,
                            status TEXT,
                            FOREIGN KEY(patient_id) REFERENCES Patients(id),
                            FOREIGN KEY(doctor_id) REFERENCES Doctors(id)
                        );",
                        @"CREATE TABLE IF NOT EXISTS Billing (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            appointment_id INTEGER,
                            amount REAL,
                            paid INTEGER DEFAULT 0,
                            method TEXT,
                            FOREIGN KEY(appointment_id) REFERENCES Appointments(id)
                        );"
                    };

                    foreach (var sql in createTableSql)
                    {
                        using (var cmd = new SQLiteCommand(sql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // (Ixtiyoriy) agar Patients bo'sh bo'lsa namunaviy ma'lumot qo'shish
                    using (var check = new SQLiteCommand("SELECT COUNT(*) FROM Patients", conn))
                    {
                        var cnt = Convert.ToInt32(check.ExecuteScalar());
                        if (cnt == 0)
                        {
                            string insertPatients = @"INSERT INTO Patients (fullname, dob, phone, address, notes) VALUES
                                ('John Smith', '1985-05-15', '555-0101', '123 Main St', 'Oddiy bemor'),
                                ('Sarah Johnson', '1990-08-22', '555-0102', '456 Oak Ave', 'Dorilarga sezgir'),
                                ('Michael Brown', '1978-12-03', '555-0103', '789 Pine St', 'Qo‘rqinchli kartof')"; // misol
                            using (var ins = new SQLiteCommand(insertPatients, conn))
                            {
                                ins.ExecuteNonQuery();
                            }
                        }
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ma’lumotlar bazasini yaratishda xato: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// SELECT so'rovlari uchun (parametrlarni qo'llab-quvvatlaydi).
        /// </summary>
        public static DataTable ExecuteQuery(string query, SQLiteParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        using (var adapter = new SQLiteDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"So‘rov bajarishda xatolik: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        /// <summary>
        /// INSERT/UPDATE/DELETE so'rovlari uchun (parametrlar bilan ishlaydi).
        /// </summary>
        public static int ExecuteNonQuery(string query, SQLiteParameter[] parameters = null)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ma’lumotlar bazasida amaliyot bajarishda xatolik: {ex.Message}", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        /// <summary>
        /// Diagnostika uchun: mavjud jadvallar ro'yxatini qaytaradi.
        /// (Ishlash paytida qaysi fayl ishlatilayotganini tekshirish uchun foydali)
        /// </summary>
        public static DataTable GetTables()
        {
            string q = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;";
            return ExecuteQuery(q);
        }

        /// <summary>
        /// Baza fayli qayerda ekanini olish (diagnostika uchun).
        /// </summary>
        public static string GetDatabaseFilePath() => dbFilePath;
    }
}
