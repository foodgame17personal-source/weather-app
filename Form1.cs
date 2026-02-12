using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace Wheater_Report
{
    public partial class Form1 : Form
    {
        private readonly string dbPath = "weather.db";
        private bool sessionAuthenticated = false;

        private const string DefaultUser = "admin";
        private const string DefaultHash =
            "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9"; // admin123

        public Form1()
        {
            InitializeComponent();
            InitDatabase();

            cboTemp.ContextMenuStrip = new ContextMenuStrip();
            cboWind.ContextMenuStrip = new ContextMenuStrip();
        }

        // ================= DATABASE =================
        private void InitDatabase()
        {
            using var con = new SqliteConnection($"Data Source={dbPath}");
            con.Open();

            string sql = @"
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT UNIQUE,
                password_hash TEXT
            );

            CREATE TABLE IF NOT EXISTS weather_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                date TEXT,
                time TEXT,
                temperature TEXT,
                temp_unit TEXT,
                wind_speed TEXT,
                wind_unit TEXT,
                condition TEXT,
                cloud_coverage INTEGER,
                humidity TEXT,
                aqi INTEGER,
                uvi INTEGER,
                reported_by TEXT
            );";

            new SqliteCommand(sql, con).ExecuteNonQuery();
        }

        // ================= MAIN =================
        private void timer1_Tick(object sender, EventArgs e)
        {
            txtDate.Text = DateTime.Now.ToShortDateString();
            txtWaktu.Text = DateTime.Now.ToLongTimeString();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReportedBy.Text))
            {
                MessageBox.Show("Reported By is required.");
                return;
            }

            using var con = new SqliteConnection($"Data Source={dbPath}");
            con.Open();

            var cmd = new SqliteCommand(@"
            INSERT INTO weather_log
            (date,time,temperature,temp_unit,wind_speed,wind_unit,
             condition,cloud_coverage,humidity,aqi,uvi,reported_by)
            VALUES
            (@d,@t,@temp,@tu,@ws,@wu,@c,@cc,@h,@aqi,@uvi,@rb)", con);

            cmd.Parameters.AddWithValue("@d", txtDate.Text);
            cmd.Parameters.AddWithValue("@t", txtWaktu.Text);
            cmd.Parameters.AddWithValue("@temp", txtTemperature.Text);
            cmd.Parameters.AddWithValue("@tu", cboTemp.Text);
            cmd.Parameters.AddWithValue("@ws", txtWindSpeed.Text);
            cmd.Parameters.AddWithValue("@wu", cboWind.Text);
            cmd.Parameters.AddWithValue("@c", comboBoxCondition.Text);
            cmd.Parameters.AddWithValue("@cc", txtCoverage.Value);
            cmd.Parameters.AddWithValue("@h", txtHumidity.Text);
            cmd.Parameters.AddWithValue("@aqi", txtAQI.Value);
            cmd.Parameters.AddWithValue("@uvi", txtUltra.Value);
            cmd.Parameters.AddWithValue("@rb", ReportedBy.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Weather report saved.");
        }

        // ================= LOG VIEWER =================
        private void log_Click(object sender, EventArgs e)
        {
            if (!EnsureAuthenticated()) return;

            Form f = new Form
            {
                Text = "Weather Log Viewer",
                Size = new Size(1200, 600),
                StartPosition = FormStartPosition.CenterParent
            };

            TextBox search = new TextBox
            {
                Dock = DockStyle.Top,
                PlaceholderText = "Search logs..."
            };

            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10)
            };

            Button btnEdit = MakeButton("Edit Log");
            Button btnCancelEdit = MakeButton("Cancel Edit");
            Button btnDeleteRow = MakeButton("Delete Row", 130);
            Button btnDeleteAll = MakeButton("Delete All Logs", 150);

            btnCancelEdit.Enabled = false;

            panel.Controls.AddRange(new Control[]
            {
                btnDeleteAll, btnDeleteRow, btnCancelEdit, btnEdit
            });

            DataTable table = LoadLogs();
            DataTable backup = null;
            bool editing = false;

            dgv.DataSource = table;
            LockColumns(dgv);

            search.TextChanged += (_, __) =>
            {
                string t = search.Text.Replace("'", "''");
                table.DefaultView.RowFilter = string.Join(" OR ",
                    table.Columns.Cast<DataColumn>()
                    .Select(c => $"[{c.ColumnName}] LIKE '%{t}%'"));
            };

            btnEdit.Click += (_, __) =>
            {
                if (!editing)
                {
                    backup = table.Copy();
                    dgv.ReadOnly = false;
                    LockColumns(dgv);

                    btnEdit.Text = "Save Changes";
                    btnCancelEdit.Enabled = true;
                    btnDeleteAll.Enabled = false;
                    btnDeleteRow.Enabled = false;

                    editing = true;
                }
                else
                {
                    SaveLogs(table);

                    dgv.ReadOnly = true;
                    btnEdit.Text = "Edit Log";
                    btnCancelEdit.Enabled = false;
                    btnDeleteAll.Enabled = true;
                    btnDeleteRow.Enabled = true;

                    editing = false;
                }
            };

            btnCancelEdit.Click += (_, __) =>
            {
                dgv.DataSource = backup;
                table = backup;
                dgv.ReadOnly = true;
                LockColumns(dgv);

                btnEdit.Text = "Edit Log";
                btnCancelEdit.Enabled = false;
                btnDeleteAll.Enabled = true;
                btnDeleteRow.Enabled = true;

                editing = false;
            };

            btnDeleteRow.Click += (_, __) =>
            {
                foreach (DataGridViewRow r in dgv.SelectedRows)
                    dgv.Rows.Remove(r);
            };

            btnDeleteAll.Click += (_, __) =>
            {
                if (MessageBox.Show("Delete all logs?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    using var con = new SqliteConnection($"Data Source={dbPath}");
                    con.Open();
                    new SqliteCommand("DELETE FROM weather_log", con).ExecuteNonQuery();
                    dgv.DataSource = LoadLogs();
                }
            };

            f.Controls.Add(dgv);
            f.Controls.Add(search);
            f.Controls.Add(panel);
            f.ShowDialog();
        }

        // ================= LOG HELPERS =================
        private DataTable LoadLogs()
        {
            DataTable dt = new DataTable();

            using var con = new SqliteConnection($"Data Source={dbPath}");
            con.Open();

            using var cmd = new SqliteCommand(
                "SELECT * FROM weather_log ORDER BY id DESC", con);

            using var r = cmd.ExecuteReader();
            dt.Load(r);

            return dt;
        }

        private void SaveLogs(DataTable dt)
        {
            using var con = new SqliteConnection($"Data Source={dbPath}");
            con.Open();
            using var tr = con.BeginTransaction();

            new SqliteCommand("DELETE FROM weather_log", con, tr).ExecuteNonQuery();

            foreach (DataRow r in dt.Rows)
            {
                var cmd = new SqliteCommand(@"
                INSERT INTO weather_log
                (date,time,temperature,temp_unit,wind_speed,wind_unit,
                 condition,cloud_coverage,humidity,aqi,uvi,reported_by)
                VALUES
                (@d,@t,@temp,@tu,@ws,@wu,@c,@cc,@h,@aqi,@uvi,@rb)", con, tr);

                cmd.Parameters.AddWithValue("@d", r["date"]);
                cmd.Parameters.AddWithValue("@t", r["time"]);
                cmd.Parameters.AddWithValue("@temp", r["temperature"]);
                cmd.Parameters.AddWithValue("@tu", r["temp_unit"]);
                cmd.Parameters.AddWithValue("@ws", r["wind_speed"]);
                cmd.Parameters.AddWithValue("@wu", r["wind_unit"]);
                cmd.Parameters.AddWithValue("@c", r["condition"]);
                cmd.Parameters.AddWithValue("@cc", r["cloud_coverage"]);
                cmd.Parameters.AddWithValue("@h", r["humidity"]);
                cmd.Parameters.AddWithValue("@aqi", r["aqi"]);
                cmd.Parameters.AddWithValue("@uvi", r["uvi"]);
                cmd.Parameters.AddWithValue("@rb", r["reported_by"]);

                cmd.ExecuteNonQuery();
            }

            tr.Commit();
        }

        private void LockColumns(DataGridView g)
        {
            string[] locked =
            {
                "id","date","time","temp_unit","wind_unit","reported_by"
            };

            foreach (string c in locked)
            {
                if (g.Columns.Contains(c))
                {
                    g.Columns[c].ReadOnly = true;
                    g.Columns[c].DefaultCellStyle.BackColor = Color.LightGray;
                }
            }
        }

        // ================= LOGIN =================
        private bool EnsureAuthenticated()
        {
            if (sessionAuthenticated) return true;
            sessionAuthenticated = ShowLoginDialog();
            return sessionAuthenticated;
        }

        private bool ShowLoginDialog()
        {
            Form f = new Form
            {
                Text = "Login",
                Size = new Size(380, 280),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false
            };

            Label title = new Label
            {
                Text = "Weather Report Login",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Top = 20,
                Left = 80
            };

            TextBox u = new TextBox { PlaceholderText = "Username", Left = 40, Top = 70, Width = 300 };
            TextBox p = new TextBox { PlaceholderText = "Password", Left = 40, Top = 110, Width = 300, UseSystemPasswordChar = true };

            Button ok = new Button
            {
                Text = "Login",
                Width = 300,
                Height = 40,
                Left = 40,
                Top = 170
            };

            ok.Click += (_, __) =>
            {
                if (string.IsNullOrWhiteSpace(u.Text) ||
                    string.IsNullOrWhiteSpace(p.Text))
                {
                    MessageBox.Show("Username and password required.");
                    return;
                }

                if (!Authenticate(u.Text.Trim(), p.Text))
                {
                    MessageBox.Show("Invalid credentials.");
                    return;
                }

                f.DialogResult = DialogResult.OK;
                f.Close();
            };

            f.Controls.AddRange(new Control[] { title, u, p, ok });
            return f.ShowDialog() == DialogResult.OK;
        }

        private bool Authenticate(string user, string pass)
        {
            string hash = Hash(pass);

            if (user == DefaultUser && hash == DefaultHash)
                return true;

            using var con = new SqliteConnection($"Data Source={dbPath}");
            con.Open();

            var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM users WHERE username=@u AND password_hash=@p",
                con);

            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", hash);

            return (long)cmd.ExecuteScalar() > 0;
        }

        private string Hash(string s)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(
                sha.ComputeHash(Encoding.UTF8.GetBytes(s)))
                .Replace("-", "").ToLower();
        }

        // ================= UI HELPERS =================
        private Button MakeButton(string text, int width = 120) =>
            new Button { Text = text, Width = width, Height = 40, AutoSize = false };
    }
}
