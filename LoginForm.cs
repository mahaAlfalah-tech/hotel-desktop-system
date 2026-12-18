using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(pnlCard);
            UITheme.ApplyFont(this);
            UITheme.ApplyRoundedCorners(btnLogin, 10);
            UITheme.ApplyRoundedCorners(btnExit, 10);
        }

        public static bool AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Username = @username AND Password = @password AND IsActive = 1",
                    new Dictionary<string, object>
                    {
                        { "@username", username },
                        { "@password", password }
                    }
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    UserSession.PassportNumber = dt.Rows[0]["PassportNumber"].ToString();
                    UserSession.FullName = dt.Rows[0]["FullName"].ToString();
                    UserSession.Username = dt.Rows[0]["Username"].ToString();
                    UserSession.Role = dt.Rows[0]["Role"].ToString();
                    return true;
                }
            }
            catch { }
            return false;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "جاري التحقق...";
            try
            {
                bool ok = await System.Threading.Tasks.Task.Run(() => AuthenticateUser(username, password));
                if (ok)
                {
                    // Instant audit logging in background so UI opens immediately
                    string empPass = UserSession.PassportNumber;
                    string empName = UserSession.FullName;
                    string roleAr = GetRoleArabicName(UserSession.Role);
                    _ = System.Threading.Tasks.Task.Run(() =>
                    {
                        try
                        {
                            string logQuery = "INSERT INTO EmployeeLog (EmployeePassport, LogTimestamp, ActionName, EmployeeName, TableName, ActionDetails) " +
                                               "VALUES (@empPass, SYSUTCDATETIME(), N'تسجيل الدخول', @empName, 'Users', @details)";
                            DatabaseHelper.ExecuteNonQuery(logQuery, new Dictionary<string, object>
                            {
                                { "@empPass", empPass },
                                { "@empName", empName },
                                { "@details", $"تم تسجيل دخول الموظف: {empName} بنجاح إلى النظام بصلاحية: {roleAr}" }
                            });
                        }
                        catch { }
                    });

                    // Show Form1 or ReceptionistForm depending on role directly without blocking modal alert
                    Form mainForm;
                    if (UserSession.Role == "Receptionist")
                    {
                        mainForm = new ReceptionistForm();
                    }
                    else
                    {
                        mainForm = new Form1();
                    }
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة، أو تم تجميد الحساب.", "خطأ في تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "تسجيل الدخول  🚪";
                }
            }
        }

        private string GetRoleArabicName(string role)
        {
            switch (role)
            {
                case "Admin": return "مدير النظام";
                case "Receptionist": return "موظف استقبال";
                case "Maintenance": return "مشرف صيانة";
                default: return role;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            UITheme.DrawSmoothCard(e.Graphics, pnlCard.ClientRectangle, Color.White, 18);
        }
    }
}
