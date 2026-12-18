using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class UsersManagementForm : Form
    {
        private DataTable _dtUsers;
        private string _selectedPassportNumber = string.Empty;
        private bool _isProgrammaticSelectionChange = false;

        public UsersManagementForm()
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime &&
                UserSession.Role != "Admin")
            {
                throw new UnauthorizedAccessException("غير مصرح بالوصول لإدارة المستخدمين");
            }
            InitializeComponent();
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(cardTotal);
            UITheme.EnableDoubleBuffer(cardActive);
            UITheme.EnableDoubleBuffer(cardBlocked);
            UITheme.EnableDoubleBuffer(pnlSidebar);
            UITheme.EnableDoubleBuffer(dgvUsers);
        }

        private async void UsersManagementForm_Load(object sender, EventArgs e)
        {
            // Populate roles dropdown
            cmbRole.Items.Clear();
            cmbRole.Items.Add(new RoleItem("Admin", "مدير نظام Admin"));
            cmbRole.Items.Add(new RoleItem("Receptionist", "موظف استقبال Receptionist"));
            cmbRole.Items.Add(new RoleItem("Maintenance", "مشرف صيانة Maintenance"));
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.SelectedIndex = 0;

            // Ensure right-to-left alignment for all controls inside pnlSidebar
            foreach (Control c in pnlSidebar.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.RightToLeft = RightToLeft.No;
                    lbl.TextAlign = ContentAlignment.MiddleRight;
                }
                else if (c is TextBox txt)
                {
                    txt.TextAlign = HorizontalAlignment.Right;
                    txt.RightToLeft = RightToLeft.Yes;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.RightToLeft = RightToLeft.Yes;
                }
                else if (c is CheckBox chk)
                {
                    chk.RightToLeft = RightToLeft.Yes;
                }
            }

            // Seed default users is handled dynamically in DatabaseHelper on startup

            // Wire up Input Validations
            txtFirstName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            txtFatherName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            txtLastName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            InputValidator.SetupPassportTextBox(txtPassportNumber);
            txtPhoneNumber.KeyPress += InputValidator.AllowOnlyDigits;

            // Configure DGV Columns
            ConfigureGridColumns();

            // Default to insert mode immediately
            SwitchToInsertMode();
            UITheme.ApplyFont(this);

            // Load all users asynchronously so form opens instantaneously
            await RefreshDataAsync();
        }

        private async System.Threading.Tasks.Task RefreshDataAsync()
        {
            try
            {
                DataTable dt = await System.Threading.Tasks.Task.Run(() =>
                    DatabaseHelper.ExecuteQuery("SELECT PassportNumber, FullName, FirstName, FatherName, LastName, Username, Password, Role, PhoneNumber, IsActive FROM Users ORDER BY FullName ASC"));
                if (this.IsDisposed) return;
                _dtUsers = dt;
                dgvUsers.DataSource = _dtUsers;
                cardTotal.Invalidate();
                cardActive.Invalidate();
                cardBlocked.Invalidate();
            }
            catch { }
        }



        private void SwitchToInsertMode()
        {
            _selectedPassportNumber = string.Empty;
            txtFirstName.Text = "";
            txtFatherName.Text = "";
            txtLastName.Text = "";
            txtPassportNumber.Text = "";
            txtPhoneNumber.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            chkIsActive.Checked = true;
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            
            // Disable all fields when no user is selected
            txtFirstName.Enabled = false;
            txtFatherName.Enabled = false;
            txtLastName.Enabled = false;
            txtPassportNumber.Enabled = false;
            txtPhoneNumber.Enabled = false;
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            cmbRole.Enabled = false;
            chkIsActive.Enabled = false;
            btnSave.Enabled = false;

            lblSidebarTitle.Text = "ℹ️ حدد مستخدمًا للتعديل";
            btnSave.Text = "💾 تعديل البيانات";
            
            _isProgrammaticSelectionChange = true;
            dgvUsers.ClearSelection();
            _isProgrammaticSelectionChange = false;
        }

        private void SwitchToUpdateMode(string passportNumber)
        {
            try
            {
                DataRow row = _dtUsers.AsEnumerable().FirstOrDefault(r => r.Field<string>("PassportNumber") == passportNumber);
                if (row != null)
                {
                    _selectedPassportNumber = passportNumber;
                    txtFirstName.Text = row["FirstName"]?.ToString() ?? "";
                    txtFatherName.Text = row["FatherName"]?.ToString() ?? "";
                    txtLastName.Text = row["LastName"]?.ToString() ?? "";
                    txtPassportNumber.Text = row["PassportNumber"].ToString();
                    txtPhoneNumber.Text = row["PhoneNumber"].ToString();
                    txtUsername.Text = row["Username"].ToString();
                    txtPassword.Text = row["Password"].ToString();
                    chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);

                    string roleVal = row["Role"].ToString();
                    foreach (RoleItem item in cmbRole.Items)
                    {
                        if (item.Value == roleVal)
                        {
                            cmbRole.SelectedItem = item;
                            break;
                        }
                    }

                    // Enable fields for editing
                    txtFirstName.Enabled = true;
                    txtFatherName.Enabled = true;
                    txtLastName.Enabled = true;
                    txtPassportNumber.Enabled = false; // Primary key remains locked
                    txtPhoneNumber.Enabled = true;
                    txtUsername.Enabled = true;
                    txtPassword.Enabled = true;
                    cmbRole.Enabled = true;
                    chkIsActive.Enabled = true;
                    btnSave.Enabled = true;

                    lblSidebarTitle.Text = "📝 تعديل بيانات المستخدم";
                    btnSave.Text = "💾 تعديل البيانات";
                }
            }
            catch { }
        }


        private void ConfigureGridColumns()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configure cell and header alignment to MiddleRight for proper Arabic/RTL presentation
            var cellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };
            var headerStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "PassportNumber", 
                Name = "PassportNumber", 
                HeaderText = "رقم جواز السفر",
                DefaultCellStyle = cellStyle,
                HeaderCell = { Style = headerStyle }
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "FullName", 
                Name = "FullName", 
                HeaderText = "الاسم الكامل",
                DefaultCellStyle = cellStyle,
                HeaderCell = { Style = headerStyle }
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "PhoneNumber", 
                Name = "PhoneNumber", 
                HeaderText = "رقم الهاتف",
                DefaultCellStyle = cellStyle,
                HeaderCell = { Style = headerStyle }
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Username", 
                Name = "Username", 
                HeaderText = "اسم المستخدم",
                DefaultCellStyle = cellStyle,
                HeaderCell = { Style = headerStyle }
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "RoleDisplay", 
                Name = "RoleDisplay", 
                HeaderText = "الدور/الوظيفة",
                DefaultCellStyle = cellStyle,
                HeaderCell = { Style = headerStyle }
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "StatusDisplay", 
                Name = "StatusDisplay", 
                HeaderText = "الحالة",
                DefaultCellStyle = cellStyle,
                HeaderCell = { Style = headerStyle }
            });
        }

        private void RefreshData()
        {
            try
            {
                // Fetch users
                string query = "SELECT * FROM Users ORDER BY FullName ASC";
                DataTable dtRaw = DatabaseHelper.ExecuteQuery(query);

                // Add calculated display columns
                _dtUsers = new DataTable();
                _dtUsers.Columns.Add("PassportNumber", typeof(string));
                _dtUsers.Columns.Add("FullName", typeof(string));
                _dtUsers.Columns.Add("PhoneNumber", typeof(string));
                _dtUsers.Columns.Add("Username", typeof(string));
                _dtUsers.Columns.Add("Role", typeof(string));
                _dtUsers.Columns.Add("Password", typeof(string));
                _dtUsers.Columns.Add("IsActive", typeof(bool));
                _dtUsers.Columns.Add("RoleDisplay", typeof(string));
                _dtUsers.Columns.Add("StatusDisplay", typeof(string));
                _dtUsers.Columns.Add("FirstName", typeof(string));
                _dtUsers.Columns.Add("FatherName", typeof(string));
                _dtUsers.Columns.Add("LastName", typeof(string));

                foreach (DataRow row in dtRaw.Rows)
                {
                    string role = row["Role"].ToString();
                    bool active = Convert.ToBoolean(row["IsActive"]);

                    string roleDisp = GetRoleArabic(role);
                    string statusDisp = active ? "نشط وفعال" : "ملغى / مقفل";

                    _dtUsers.Rows.Add(
                        row["PassportNumber"].ToString(),
                        row["FullName"].ToString(),
                        row["PhoneNumber"]?.ToString() ?? "",
                        row["Username"].ToString(),
                        role,
                        row["Password"].ToString(),
                        active,
                        roleDisp,
                        statusDisp,
                        row["FirstName"]?.ToString() ?? "",
                        row["FatherName"]?.ToString() ?? "",
                        row["LastName"]?.ToString() ?? ""
                    );
                }

                // Bind to Grid
                _isProgrammaticSelectionChange = true;
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = _dtUsers;
                _isProgrammaticSelectionChange = false;

                // Refresh stats cards
                cardTotal.Invalidate();
                cardActive.Invalidate();
                cardBlocked.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل بيانات المستخدمين" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetRoleArabic(string role)
        {
            switch (role)
            {
                case "Admin": return "مدير نظام (Admin)";
                case "Receptionist": return "موظف استقبال (Recep)";
                case "Maintenance": return "مشرف صيانة (Maint)";
                case "Accountant": return "محاسب مالي (Accountant)";
                default: return role;
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (_isProgrammaticSelectionChange) return;

            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.Index >= 0)
            {
                try
                {
                    string passport = dgvUsers.CurrentRow.Cells["PassportNumber"].Value.ToString();
                    SwitchToUpdateMode(passport);
                }
                catch { }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            SwitchToInsertMode();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddUserDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    RefreshData();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedPassportNumber))
            {
                MessageBox.Show("يرجى اختيار مستخدم من الجدول أولاً لتعديل بياناته.", "تنبيه اختيار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string fatherName = txtFatherName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string passportNumber = txtPassportNumber.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem != null ? ((RoleItem)cmbRole.SelectedItem).Value : "Receptionist";
            bool isActive = chkIsActive.Checked;

            if (string.IsNullOrWhiteSpace(firstName))
            {
                InputValidator.PlayBeepAndShowWarning(txtFirstName, "الاسم الأول");
                return;
            }
            if (string.IsNullOrWhiteSpace(fatherName))
            {
                InputValidator.PlayBeepAndShowWarning(txtFatherName, "اسم الأب");
                return;
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                InputValidator.PlayBeepAndShowWarning(txtLastName, "اللقب");
                return;
            }
            if (string.IsNullOrWhiteSpace(passportNumber))
            {
                InputValidator.PlayBeepAndShowWarning(txtPassportNumber, "رقم جواز السفر");
                return;
            }
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                InputValidator.PlayBeepAndShowWarning(txtPhoneNumber, "رقم الهاتف");
                return;
            }
            if (string.IsNullOrWhiteSpace(username))
            {
                InputValidator.PlayBeepAndShowWarning(txtUsername, "اسم المستخدم");
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                InputValidator.PlayBeepAndShowWarning(txtPassword, "كلمة المرور");
                return;
            }

            try
            {
                // Check if username already exists for other users
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @user AND PassportNumber != @pass";
                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, new Dictionary<string, object>
                {
                    { "@user", username },
                    { "@pass", _selectedPassportNumber }
                }));

                if (count > 0)
                {
                    MessageBox.Show("اسم المستخدم هذا مسجل مسبقاً لموظف آخر. يرجى اختيار اسم مستخدم فريد.", "تنبيه تطابق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                // Update
                string updateQuery = @"
                    UPDATE Users 
                    SET FullName = @name, PhoneNumber = @phone, Username = @user, Password = @pass, Role = @role, IsActive = @active,
                        FirstName = @firstName, FatherName = @fatherName, LastName = @lastName
                    WHERE PassportNumber = @passNo";
                
                DatabaseHelper.ExecuteNonQuery(updateQuery, new Dictionary<string, object>
                {
                    { "@name", $"{firstName} {fatherName} {lastName}".Trim().Replace("  ", " ") },
                    { "@phone", phoneNumber },
                    { "@user", username },
                    { "@pass", password },
                    { "@role", role },
                    { "@active", isActive ? 1 : 0 },
                    { "@firstName", firstName },
                    { "@fatherName", fatherName },
                    { "@lastName", lastName },
                    { "@passNo", _selectedPassportNumber }
                });

                // Audit logging
                try
                {
                    string empName = "مدير النظام";
                    string getEmpNameQuery = "SELECT FullName FROM Users WHERE PassportNumber = @pNo";
                    object nameObj = DatabaseHelper.ExecuteScalar(getEmpNameQuery, new Dictionary<string, object> { { "@pNo", UserSession.PassportNumber ?? "PASS-SYSTEM" } });
                    if (nameObj != null && nameObj != DBNull.Value)
                    {
                        empName = nameObj.ToString();
                    }
 
                    string logQuery = "INSERT INTO EmployeeLog (EmployeePassport, LogTimestamp, ActionName, EmployeeName, TableName, ActionDetails) " +
                                       "VALUES (@empPass, SYSUTCDATETIME(), N'تعديل بيانات مستخدم', @empName, 'Users', @details)";
                    DatabaseHelper.ExecuteNonQuery(logQuery, new Dictionary<string, object>
                    {
                        { "@empPass", UserSession.PassportNumber ?? "PASS-SYSTEM" },
                        { "@empName", empName },
                        { "@details", $"تم تعديل بيانات المستخدم: {firstName} {fatherName} {lastName} (جواز: {_selectedPassportNumber})، الدور الجديد: {role}، نشط: {isActive}" }
                    });
                }
                catch { }

                MessageBox.Show("تم تحديث بيانات حساب المستخدم بنجاح.", "تم التعديل بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SwitchToInsertMode();
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ البيانات:\n" + ex.Message, "خطأ في الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_dtUsers == null) return;
            string filter = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(filter))
            {
                dgvUsers.DataSource = _dtUsers;
            }
            else
            {
                var dv = _dtUsers.DefaultView;
                dv.RowFilter = $"FullName LIKE '%{filter}%' OR Username LIKE '%{filter}%' OR PassportNumber LIKE '%{filter}%'";
                dgvUsers.DataSource = dv.ToTable();
            }
        }

        // Custom Stats Cards Painters
        private void cardTotal_Paint(object sender, PaintEventArgs e)
        {
            int total = _dtUsers != null ? _dtUsers.Rows.Count : 0;
            DrawStatCard(e.Graphics, cardTotal.ClientRectangle, "إجمالي الحسابات", total.ToString(), "جميع الموظفين المسجلين بالمنظومة", UITheme.PrimaryTeal, UITheme.PastelCyan);
        }

        private void cardActive_Paint(object sender, PaintEventArgs e)
        {
            int active = _dtUsers != null ? _dtUsers.AsEnumerable().Count(r => r.Field<bool>("IsActive") == true) : 0;
            DrawStatCard(e.Graphics, cardActive.ClientRectangle, "الحسابات النشطة", active.ToString(), "الموظفين المصرح لهم بدخول النظام", UITheme.Success, UITheme.PastelMint);
        }

        private void cardBlocked_Paint(object sender, PaintEventArgs e)
        {
            int blocked = _dtUsers != null ? _dtUsers.AsEnumerable().Count(r => r.Field<bool>("IsActive") == false) : 0;
            DrawStatCard(e.Graphics, cardBlocked.ClientRectangle, "الحسابات المقفلة", blocked.ToString(), "حسابات تم تجميدها وإيقاف صلاحياتها", UITheme.Danger, UITheme.PastelPeach);
        }

        private void DrawStatCard(Graphics g, Rectangle rect, string title, string val, string desc, Color stateColor, Color backColor)
        {
            UITheme.DrawPastelCard(g, rect, backColor, 18, false);

            int w = rect.Width;
            using (var titleFont = UITheme.GetFont(9.5f, FontStyle.Bold))
            using (var valFont = UITheme.GetFont(22f, FontStyle.Bold))
            using (var descFont = UITheme.GetFont(8.5f, FontStyle.Regular))
            {
                using (var brushText = new SolidBrush(UITheme.TextDark))
                using (var brushState = new SolidBrush(stateColor))
                using (var brushDesc = new SolidBrush(UITheme.TextMuted))
                {
                    int h = rect.Height;
                    g.DrawString(title, titleFont, brushState, new RectangleF(0, 10, w, 24), new StringFormat { Alignment = StringAlignment.Center });
                    g.DrawString(val, valFont, brushText, new RectangleF(0, Math.Max(30, (h - 46) / 2), w, 46), new StringFormat { Alignment = StringAlignment.Center });
                    g.DrawString(desc, descFont, brushDesc, new RectangleF(0, Math.Max(76, h - 25), w, 20), new StringFormat { Alignment = StringAlignment.Center });
                }
            }
        }

        private void pnlStats_Resize(object sender, EventArgs e)
        {
            int totalW = pnlStats.ClientSize.Width - 32;
            int cardW = Math.Max(120, (totalW - 32) / 3);
            int y = 6;
            int cardH = Math.Max(92, pnlStats.ClientSize.Height - 12);

            cardTotal.SetBounds(16 + 2 * (cardW + 16), y, cardW, cardH);
            cardActive.SetBounds(16 + 1 * (cardW + 16), y, cardW, cardH);
            cardBlocked.SetBounds(16 + 0 * (cardW + 16), y, cardW, cardH);
        }

        private void pnlBorderBottom_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(UITheme.PrimaryDark, 1))
            {
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void pnlLeftCard_Paint(object sender, PaintEventArgs e)
        {
            BookingsListForm.DrawSmoothCard(e.Graphics, pnlSidebar.ClientRectangle, Color.White, 12);
        }

        private void cardTotal_Click(object sender, EventArgs e)
        {
            if (_dtUsers != null)
            {
                _dtUsers.DefaultView.RowFilter = "";
                dgvUsers.DataSource = _dtUsers.DefaultView.ToTable();
            }
        }

        private void cardActive_Click(object sender, EventArgs e)
        {
            if (_dtUsers != null)
            {
                var dv = _dtUsers.DefaultView;
                dv.RowFilter = "IsActive = true";
                dgvUsers.DataSource = dv.ToTable();
            }
        }

        private void cardBlocked_Click(object sender, EventArgs e)
        {
            if (_dtUsers != null)
            {
                var dv = _dtUsers.DefaultView;
                dv.RowFilter = "IsActive = false";
                dgvUsers.DataSource = dv.ToTable();
            }
        }
    }

    public class RoleItem
    {
        public string Value { get; set; }
        public string DisplayName { get; set; }

        public RoleItem(string val, string disp)
        {
            Value = val;
            DisplayName = disp;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}
