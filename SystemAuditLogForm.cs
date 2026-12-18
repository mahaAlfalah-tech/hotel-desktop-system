using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class SystemAuditLogForm : Form
    {
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CBr = UITheme.CardBorder;
        private static readonly Color CTextDark = UITheme.TextDark;

        public SystemAuditLogForm()
        {
            InitializeComponent();
            BuildRuntimeUI();
            UITheme.ApplyFont(this);
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(dgvLogs);

            // Wire up event handlers defined in logical code
            cmbEmployee.SelectedIndexChanged += FilterControlChanged;
            cmbAction.SelectedIndexChanged += FilterControlChanged;
            cmbTable.SelectedIndexChanged += FilterControlChanged;
            dtpLogDate.ValueChanged += FilterControlChanged;
            btnClearFilters.Click += btnClearFilters_Click;
            dgvLogs.SelectionChanged += dgvLogs_SelectionChanged;

            this.Load += async (s, e) => await LoadInitialDataAsync();
        }

        private void BuildRuntimeUI()
        {
            pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.PrimaryDark))
                    e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };
            pnlSidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(CBr))
                    e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
            };
            pnlFilter.Paint += (s, e) =>
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, pnlFilter.Width, pnlFilter.Height), Color.White, 12);
            };

            Action<string, ComboBox, Label> createComboFilter = (text, cmb, lbl) =>
            {
                lbl.Text = text;
                lbl.Font = GetAppFont(9.5f, FontStyle.Bold);
                lbl.ForeColor = CTeal;
                lbl.Size = new Size(140, 20);
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                lbl.RightToLeft = RightToLeft.Yes;
                pnlFilter.Controls.Add(lbl);

                cmb.Font = GetAppFont(9f);
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                cmb.BackColor = Color.White;
                pnlFilter.Controls.Add(cmb);
            };

            lblFilterEmployee = new Label();
            cmbEmployee = new ComboBox();
            createComboFilter("الموظف", cmbEmployee, lblFilterEmployee);

            lblFilterAction = new Label();
            cmbAction = new ComboBox();
            createComboFilter("نوع الإجراء", cmbAction, lblFilterAction);

            lblFilterTable = new Label();
            cmbTable = new ComboBox();
            createComboFilter("الجدول المتأثر", cmbTable, lblFilterTable);

            lblFilterDate = new Label
            {
                Text = "تاريخ الإجراء",
                Font = GetAppFont(9.5f, FontStyle.Bold),
                ForeColor = CTeal,
                Size = new Size(140, 20),
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlFilter.Controls.Add(lblFilterDate);

            dtpLogDate = new DateTimePicker
            {
                Font = GetAppFont(9f),
                Format = DateTimePickerFormat.Short,
                Checked = false,
                ShowCheckBox = true
            };
            pnlFilter.Controls.Add(dtpLogDate);

            btnClearFilters = new Button
            {
                Text = "تصفية الفلاتر  ❌",
                Font = GetAppFont(9f, FontStyle.Bold),
                BackColor = UITheme.Danger,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClearFilters.FlatAppearance.BorderSize = 0;
            pnlFilter.Controls.Add(btnClearFilters);

            pnlFilter.Resize += (s, e) =>
            {
                int w = pnlFilter.Width;
                int gap = 15;
                int ctrlWidth = 140;

                int x = w - 10 - ctrlWidth;
                cmbEmployee.Size = new Size(ctrlWidth, 25);
                cmbEmployee.Location = new Point(x, 38);
                lblFilterEmployee.Size = new Size(ctrlWidth, 20);
                lblFilterEmployee.Location = new Point(x, 15);

                x -= (ctrlWidth + gap);
                cmbAction.Size = new Size(ctrlWidth, 25);
                cmbAction.Location = new Point(x, 38);
                lblFilterAction.Size = new Size(ctrlWidth, 20);
                lblFilterAction.Location = new Point(x, 15);

                x -= (ctrlWidth + gap);
                cmbTable.Size = new Size(ctrlWidth, 25);
                cmbTable.Location = new Point(x, 38);
                lblFilterTable.Size = new Size(ctrlWidth, 20);
                lblFilterTable.Location = new Point(x, 15);

                x -= (ctrlWidth + gap);
                dtpLogDate.Size = new Size(ctrlWidth, 25);
                dtpLogDate.Location = new Point(x, 38);
                lblFilterDate.Size = new Size(ctrlWidth, 20);
                lblFilterDate.Location = new Point(x, 15);

                x -= (ctrlWidth + gap);
                btnClearFilters.Size = new Size(ctrlWidth, 32);
                btnClearFilters.Location = new Point(x, 34);
            };

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 12 };
            pnlMainContent.Controls.Add(pnlSpacer);
            pnlFilter.SendToBack();
            pnlSpacer.BringToFront();
            dgvLogs.BringToFront();

            UITheme.StyleDataGridView(dgvLogs, UITheme.TableHeaderBlue);

            int y = 15;
            int ctrWidth = 260;
            int ctrX = 10;

            lblSidebarTitle = new Label
            {
                Text = "🔍 تفاصيل الحركة الأمنية",
                Location = new Point(ctrX, y),
                Size = new Size(ctrWidth, 30),
                Font = GetAppFont(12f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Controls.Add(lblSidebarTitle);
            y += 38;

            Action<string, TextBox, bool> addSidebarField = (label, txt, multiline) =>
            {
                Label lbl = new Label
                {
                    Text = label,
                    Location = new Point(ctrX, y),
                    Size = new Size(ctrWidth, 22),
                    Font = GetAppFont(9.5f, FontStyle.Bold),
                    ForeColor = UITheme.TextMuted,
                    TextAlign = ContentAlignment.TopLeft,
                    RightToLeft = RightToLeft.Yes
                };
                pnlSidebar.Controls.Add(lbl);
                y += 24;

                txt.Location = new Point(ctrX, y);
                txt.Font = GetAppFont(10f);
                txt.ReadOnly = true;
                txt.BackColor = UITheme.SoftTintBg;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.RightToLeft = RightToLeft.Yes;

                if (multiline)
                {
                    txt.Multiline = true;
                    txt.Size = new Size(ctrWidth, 180);
                    txt.ScrollBars = ScrollBars.Vertical;
                    y += 186;
                }
                else
                {
                    txt.Size = new Size(ctrWidth, 32);
                    y += 36;
                }
                pnlSidebar.Controls.Add(txt);
            };

            txtEmployeePassport = new TextBox();
            addSidebarField("رقم جواز الموظف", txtEmployeePassport, false);

            txtEmployeeName = new TextBox();
            addSidebarField("اسم الموظف الفعلي", txtEmployeeName, false);

            txtLogTimestamp = new TextBox();
            addSidebarField("توقيت الحركة", txtLogTimestamp, false);

            txtActionName = new TextBox();
            addSidebarField("نوع الإجراء", txtActionName, false);

            txtTableName = new TextBox();
            addSidebarField("الجدول المتأثر", txtTableName, false);

            txtActionDetails = new TextBox();
            addSidebarField("التفاصيل الكاملة للحركة", txtActionDetails, true);

            pnlSidebar.AutoScrollMinSize = new Size(0, y + 20);
        }

        private async System.Threading.Tasks.Task LoadInitialDataAsync()
        {
            var data = await System.Threading.Tasks.Task.Run(() =>
            {
                DataTable dtEmp = null, dtAct = null, dtTab = null, dtLogs = null;
                try { dtEmp = DatabaseHelper.ExecuteQuery("SELECT DISTINCT EmployeeName FROM EmployeeLog ORDER BY EmployeeName ASC"); } catch { }
                try { dtAct = DatabaseHelper.ExecuteQuery("SELECT DISTINCT ActionName FROM EmployeeLog ORDER BY ActionName ASC"); } catch { }
                try { dtTab = DatabaseHelper.ExecuteQuery("SELECT DISTINCT TableName FROM EmployeeLog ORDER BY TableName ASC"); } catch { }
                try { dtLogs = DatabaseHelper.ExecuteQuery("SELECT LogTimestamp, EmployeeName, ActionName, TableName, EmployeePassport, ActionDetails FROM EmployeeLog ORDER BY LogTimestamp DESC"); } catch { }
                return new { Emp = dtEmp, Act = dtAct, Tab = dtTab, Logs = dtLogs };
            });

            if (this.IsDisposed) return;

            cmbEmployee.SelectedIndexChanged -= FilterControlChanged;
            cmbAction.SelectedIndexChanged -= FilterControlChanged;
            cmbTable.SelectedIndexChanged -= FilterControlChanged;

            cmbEmployee.Items.Clear();
            cmbEmployee.Items.Add("عرض الكل");
            if (data.Emp != null)
                foreach (DataRow row in data.Emp.Rows) cmbEmployee.Items.Add(row["EmployeeName"].ToString());
            cmbEmployee.SelectedIndex = 0;

            cmbAction.Items.Clear();
            cmbAction.Items.Add("عرض الكل");
            if (data.Act != null)
                foreach (DataRow row in data.Act.Rows) cmbAction.Items.Add(row["ActionName"].ToString());
            cmbAction.SelectedIndex = 0;

            cmbTable.Items.Clear();
            cmbTable.Items.Add("عرض الكل");
            if (data.Tab != null)
                foreach (DataRow row in data.Tab.Rows) cmbTable.Items.Add(row["TableName"].ToString());
            cmbTable.SelectedIndex = 0;

            cmbEmployee.SelectedIndexChanged += FilterControlChanged;
            cmbAction.SelectedIndexChanged += FilterControlChanged;
            cmbTable.SelectedIndexChanged += FilterControlChanged;

            if (data.Logs != null)
            {
                dgvLogs.DataSource = data.Logs;
                if (dgvLogs.Columns.Count >= 6)
                {
                    dgvLogs.Columns["LogTimestamp"].HeaderText = "توقيت الحركة";
                    dgvLogs.Columns["EmployeeName"].HeaderText = "الموظف";
                    dgvLogs.Columns["ActionName"].HeaderText = "نوع الإجراء";
                    dgvLogs.Columns["TableName"].HeaderText = "الجدول المتأثر";
                    dgvLogs.Columns["EmployeePassport"].Visible = false;
                    dgvLogs.Columns["ActionDetails"].Visible = false;
                    dgvLogs.Columns["LogTimestamp"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvLogs.Columns["EmployeeName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvLogs.Columns["ActionName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvLogs.Columns["TableName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }


        private void LoadFilterOptions()
        {
            try
            {
                cmbEmployee.Items.Clear();
                cmbEmployee.Items.Add("عرض الكل");
                DataTable dtEmp = DatabaseHelper.ExecuteQuery("SELECT DISTINCT EmployeeName FROM EmployeeLog ORDER BY EmployeeName ASC");
                foreach (DataRow row in dtEmp.Rows)
                {
                    cmbEmployee.Items.Add(row["EmployeeName"].ToString());
                }
                cmbEmployee.SelectedIndex = 0;

                cmbAction.Items.Clear();
                cmbAction.Items.Add("عرض الكل");
                DataTable dtAct = DatabaseHelper.ExecuteQuery("SELECT DISTINCT ActionName FROM EmployeeLog ORDER BY ActionName ASC");
                foreach (DataRow row in dtAct.Rows)
                {
                    cmbAction.Items.Add(row["ActionName"].ToString());
                }
                cmbAction.SelectedIndex = 0;

                cmbTable.Items.Clear();
                cmbTable.Items.Add("عرض الكل");
                DataTable dtTab = DatabaseHelper.ExecuteQuery("SELECT DISTINCT TableName FROM EmployeeLog ORDER BY TableName ASC");
                foreach (DataRow row in dtTab.Rows)
                {
                    cmbTable.Items.Add(row["TableName"].ToString());
                }
                cmbTable.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadAuditLogsData()
        {
            try
            {
                string query = "SELECT LogTimestamp, EmployeeName, ActionName, TableName, EmployeePassport, ActionDetails FROM EmployeeLog ORDER BY LogTimestamp DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvLogs.DataSource = dt;

                // Configure Grid Columns
                if (dgvLogs.Columns.Count >= 6)
                {
                    dgvLogs.Columns["LogTimestamp"].HeaderText = "توقيت الحركة";
                    dgvLogs.Columns["EmployeeName"].HeaderText = "الموظف";
                    dgvLogs.Columns["ActionName"].HeaderText = "نوع الإجراء";
                    dgvLogs.Columns["TableName"].HeaderText = "الجدول المتأثر";

                    // Hide details in main grid
                    dgvLogs.Columns["EmployeePassport"].Visible = false;
                    dgvLogs.Columns["ActionDetails"].Visible = false;

                    // Align columns to the right for RTL layout
                    dgvLogs.Columns["LogTimestamp"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvLogs.Columns["EmployeeName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvLogs.Columns["ActionName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvLogs.Columns["TableName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل سجل الحركات الأمنية:\n" + ex.Message, "خطأ قاعدة بيانات", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        private void ApplyFilters()
        {
            if (dgvLogs.DataSource is DataTable dt)
            {
                try { dt.Locale = new System.Globalization.CultureInfo("ar"); } catch { }

                List<string> filters = new List<string>();

                // 1. Employee Filter
                string empSelected = cmbEmployee.SelectedItem?.ToString() ?? "عرض الكل";
                if (empSelected != "عرض الكل")
                {
                    filters.Add(string.Format("EmployeeName = '{0}'", empSelected.Replace("'", "''")));
                }

                // 2. Action Filter
                string actSelected = cmbAction.SelectedItem?.ToString() ?? "عرض الكل";
                if (actSelected != "عرض الكل")
                {
                    filters.Add(string.Format("ActionName = '{0}'", actSelected.Replace("'", "''")));
                }

                // 3. Table Filter
                string tabSelected = cmbTable.SelectedItem?.ToString() ?? "عرض الكل";
                if (tabSelected != "عرض الكل")
                {
                    filters.Add(string.Format("TableName = '{0}'", tabSelected.Replace("'", "''")));
                }

                // 4. Date Filter
                if (dtpLogDate.Checked)
                {
                    DateTime selectedDate = dtpLogDate.Value.Date;
                    DateTime nextDay = selectedDate.AddDays(1);
                    // Filter matching the selected day from 00:00:00 to 23:59:59
                    filters.Add(string.Format("(LogTimestamp >= #{0:yyyy-MM-dd}# AND LogTimestamp < #{1:yyyy-MM-dd}#)", selectedDate, nextDay));
                }

                try
                {
                    if (filters.Count > 0)
                    {
                        dt.DefaultView.RowFilter = string.Join(" AND ", filters);
                    }
                    else
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                }
                catch
                {
                    dt.DefaultView.RowFilter = "";
                }

                ClearSidebar();
            }
        }

        private void FilterControlChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbEmployee.SelectedIndex = 0;
            cmbAction.SelectedIndex = 0;
            cmbTable.SelectedIndex = 0;
            dtpLogDate.Checked = false;
            ApplyFilters();
        }

        private void dgvLogs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLogs.SelectedRows.Count == 0)
            {
                ClearSidebar();
                return;
            }

            var row = dgvLogs.SelectedRows[0];
            string passport = row.Cells["EmployeePassport"].Value?.ToString() ?? "";
            string name = row.Cells["EmployeeName"].Value?.ToString() ?? "";
            string timestamp = row.Cells["LogTimestamp"].Value?.ToString() ?? "";
            string action = row.Cells["ActionName"].Value?.ToString() ?? "";
            string table = row.Cells["TableName"].Value?.ToString() ?? "";
            string details = row.Cells["ActionDetails"].Value?.ToString() ?? "";

            txtEmployeePassport.Text = passport;
            txtEmployeeName.Text = name;
            txtLogTimestamp.Text = timestamp;
            txtActionName.Text = action;
            txtTableName.Text = table;
            txtActionDetails.Text = details;
        }

        private void ClearSidebar()
        {
            txtEmployeePassport.Clear();
            txtEmployeeName.Clear();
            txtLogTimestamp.Clear();
            txtActionName.Clear();
            txtTableName.Clear();
            txtActionDetails.Clear();
        }
    }
}
