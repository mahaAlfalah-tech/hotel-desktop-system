using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class AddUserDialog : Form
    {
        public AddUserDialog()
        {
            InitializeComponent();
            BuildRuntimeUI();
            UITheme.ApplyFont(this);
        }

        private void BuildRuntimeUI()
        {
            int y = 16;
            int h = 32;
            int spacing = 65;

            Label lblFirstName = new Label { Text = "الاسم الأول *", Location = new Point(300, y), Size = new Size(120, 22), Font = GetAppFont(10f, FontStyle.Bold), ForeColor = UITheme.TextMuted, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.No };
            pnlBody.Controls.Add(lblFirstName);
            txtFirstName = new TextBox { Location = new Point(300, y + 25), Size = new Size(120, 32), Font = GetAppFont(10f), TextAlign = HorizontalAlignment.Right, RightToLeft = RightToLeft.Yes, BackColor = Color.White };
            txtFirstName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            pnlBody.Controls.Add(txtFirstName);

            Label lblFatherName = new Label { Text = "اسم الأب *", Location = new Point(162, y), Size = new Size(120, 22), Font = GetAppFont(10f, FontStyle.Bold), ForeColor = UITheme.TextMuted, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.No };
            pnlBody.Controls.Add(lblFatherName);
            txtFatherName = new TextBox { Location = new Point(162, y + 25), Size = new Size(120, 32), Font = GetAppFont(10f), TextAlign = HorizontalAlignment.Right, RightToLeft = RightToLeft.Yes, BackColor = Color.White };
            txtFatherName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            pnlBody.Controls.Add(txtFatherName);

            Label lblLastName = new Label { Text = "اللقب *", Location = new Point(24, y), Size = new Size(120, 22), Font = GetAppFont(10f, FontStyle.Bold), ForeColor = UITheme.TextMuted, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.No };
            pnlBody.Controls.Add(lblLastName);
            txtLastName = new TextBox { Location = new Point(24, y + 25), Size = new Size(120, 32), Font = GetAppFont(10f), TextAlign = HorizontalAlignment.Right, RightToLeft = RightToLeft.Yes, BackColor = Color.White };
            txtLastName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            pnlBody.Controls.Add(txtLastName);

            y += spacing;
            CreateLabel(pnlBody, "رقم جواز السفر (إثبات الهوية): *", y);
            txtPassportNumber = CreateTextBox(pnlBody, y + 25);
            InputValidator.SetupPassportTextBox(txtPassportNumber);

            y += spacing;
            CreateLabel(pnlBody, "رقم الهاتف", y);
            txtPhoneNumber = CreateTextBox(pnlBody, y + 25);
            txtPhoneNumber.KeyPress += InputValidator.AllowOnlyDigits;

            y += spacing;
            CreateLabel(pnlBody, "اسم المستخدم: *", y);
            txtUsername = CreateTextBox(pnlBody, y + 25);

            y += spacing;
            CreateLabel(pnlBody, "كلمة المرور: *", y);
            txtPassword = CreateTextBox(pnlBody, y + 25);

            y += spacing;
            CreateLabel(pnlBody, "الدور / الصلاحية", y);
            cmbRole = new ComboBox
            {
                Location = new Point(24, y + 25),
                Size = new Size(396, h),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = GetAppFont(10f),
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            cmbRole.Items.Add(new RoleItem("Admin", "مدير نظام (Admin)"));
            cmbRole.Items.Add(new RoleItem("Receptionist", "موظف استقبال (Receptionist)"));
            cmbRole.Items.Add(new RoleItem("Maintenance", "مشرف صيانة (Maintenance)"));
            cmbRole.SelectedIndex = 0;
            pnlBody.Controls.Add(cmbRole);

            y += spacing;
            chkIsActive = new CheckBox
            {
                Text = "الحساب نشط وفعال ومصرح له بالدخول",
                Location = new Point(24, y + 20),
                Size = new Size(396, 30),
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = UITheme.PrimaryTeal,
                Checked = true,
                RightToLeft = RightToLeft.Yes
            };
            pnlBody.Controls.Add(chkIsActive);

            y += 65;
            btnSave = new Button
            {
                Text = "💾 حفظ الحساب",
                Location = new Point(230, y),
                Size = new Size(190, 42),
                BackColor = UITheme.PrimaryTeal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = GetAppFont(10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;
            pnlBody.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "إلغاء",
                Location = new Point(24, y),
                Size = new Size(190, 42),
                BackColor = UITheme.CardBorder,
                ForeColor = UITheme.TextDark,
                FlatStyle = FlatStyle.Flat,
                Font = GetAppFont(10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            pnlBody.Controls.Add(btnCancel);
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        private void CreateLabel(Panel parent, string text, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(24, y),
                Size = new Size(396, 22),
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 90, 100),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No
            };
            parent.Controls.Add(lbl);
        }

        private TextBox CreateTextBox(Panel parent, int y)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(24, y),
                Size = new Size(396, 32),
                Font = GetAppFont(10f),
                TextAlign = HorizontalAlignment.Right,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.White
            };
            parent.Controls.Add(txt);
            return txt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string fatherName = txtFatherName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string passportNumber = txtPassportNumber.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string role = ((RoleItem)cmbRole.SelectedItem).Value;
            bool isActive = chkIsActive.Checked;

            if (string.IsNullOrWhiteSpace(firstName))
            {
                InputValidator.PlayBeepAndShowWarning(txtFirstName, "الاسم الأول للموظف");
                return;
            }
            if (string.IsNullOrWhiteSpace(fatherName))
            {
                InputValidator.PlayBeepAndShowWarning(txtFatherName, "اسم الأب للموظف");
                return;
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                InputValidator.PlayBeepAndShowWarning(txtLastName, "اللقب للموظف");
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
                // Check if passport number already exists
                string checkPassQuery = "SELECT COUNT(*) FROM Users WHERE PassportNumber = @pass";
                int passCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkPassQuery, new Dictionary<string, object>
                {
                    { "@pass", passportNumber }
                }));

                if (passCount > 0)
                {
                    MessageBox.Show("رقم جواز السفر هذا مسجل مسبقاً لموظف آخر. يرجى إدخال رقم جواز سفر فريد.", "تنبيه تطابق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassportNumber.Focus();
                    return;
                }

                // Check if username already exists
                string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = @user";
                int userCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkUserQuery, new Dictionary<string, object>
                {
                    { "@user", username }
                }));

                if (userCount > 0)
                {
                    MessageBox.Show("اسم المستخدم هذا مسجل مسبقاً لموظف آخر. يرجى اختيار اسم مستخدم فريد.", "تنبيه تطابق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                // Insert into database
                string insertQuery = @"
                    INSERT INTO Users (PassportNumber, FullName, PhoneNumber, Username, Password, Role, IsActive, FirstName, FatherName, LastName)
                    VALUES (@passNo, @name, @phone, @user, @pass, @role, @active, @firstName, @fatherName, @lastName)";

                DatabaseHelper.ExecuteNonQuery(insertQuery, new Dictionary<string, object>
                {
                    { "@passNo", passportNumber },
                    { "@name", $"{firstName} {fatherName} {lastName}".Trim().Replace("  ", " ") },
                    { "@phone", phoneNumber },
                    { "@user", username },
                    { "@pass", password },
                    { "@role", role },
                    { "@active", isActive ? 1 : 0 },
                    { "@firstName", firstName },
                    { "@fatherName", fatherName },
                    { "@lastName", lastName }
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
                                       "VALUES (@empPass, SYSUTCDATETIME(), N'تسجيل مستخدم جديد', @empName, 'Users', @details)";
                    DatabaseHelper.ExecuteNonQuery(logQuery, new Dictionary<string, object>
                    {
                        { "@empPass", UserSession.PassportNumber ?? "PASS-SYSTEM" },
                        { "@empName", empName },
                        { "@details", $"تم إضافة مستخدم موظف جديد: {firstName} {fatherName} {lastName} برقم جواز: {passportNumber} ودور: {role}" }
                    });
                }
                catch { }

                MessageBox.Show("تمت إضافة حساب المستخدم الجديد بنجاح.", "تم الحفظ بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ البيانات:\n" + ex.Message, "خطأ في الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
