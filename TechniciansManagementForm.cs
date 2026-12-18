using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class TechniciansManagementForm : Form
    {
        // Styling tokens
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CCardBg = UITheme.CardBg;
        private static readonly Color CBorder = UITheme.CardBorder;
        private static readonly Color CSuccess = UITheme.Success;
        private static readonly Color CDanger = UITheme.Danger;

        public TechniciansManagementForm()
        {
            InitializeComponent();
            ApplyCairoFonts(this);
            UITheme.ApplyFont(this);
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                LoadTechniciansData();
            }

            // Wire up Input Validations
            if (txtName != null) txtName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
            if (txtPassport != null) InputValidator.SetupPassportTextBox(txtPassport);
            if (txtPhone != null) txtPhone.KeyPress += InputValidator.AllowOnlyDigits;
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        private void ApplyCairoFonts(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.Font = GetAppFont(lbl.Font.Size, lbl.Font.Bold ? FontStyle.Bold : FontStyle.Regular);
                }
                else if (c is Button btn)
                {
                    btn.Font = GetAppFont(btn.Font.Size, FontStyle.Bold);
                }
                else if (c is TextBox txt)
                {
                    txt.Font = GetAppFont(10f);
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = GetAppFont(10f);
                }
                else if (c is DataGridView dgv)
                {
                    dgv.ColumnHeadersDefaultCellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                    dgv.DefaultCellStyle.Font = GetAppFont(9.5f);
                }

                if (c.HasChildren)
                {
                    ApplyCairoFonts(c);
                }
            }
        }

        private void LoadTechniciansData()
        {
            if (dgvTechs == null) return;
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Technicians ORDER BY Specialization");
                dgvTechs.DataSource = dt;

                dgvTechs.Columns["TechnicianPassport"].HeaderText = "رقم الجواز";
                dgvTechs.Columns["TechnicianName"].HeaderText = "اسم الفني";
                dgvTechs.Columns["TechnicianPhone"].HeaderText = "الهاتف";
                dgvTechs.Columns["Specialization"].HeaderText = "التخصص المهني";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء استعلام بيانات الفنيين" + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTechs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTechs.SelectedRows.Count > 0)
            {
                var row = dgvTechs.SelectedRows[0];
                txtPassport.Text = row.Cells["TechnicianPassport"].Value?.ToString();
                txtName.Text = row.Cells["TechnicianName"].Value?.ToString();
                txtPhone.Text = row.Cells["TechnicianPhone"].Value?.ToString();
                string spec = row.Cells["Specialization"].Value?.ToString();
                if (cmbSpecialization.Items.Contains(spec))
                {
                    cmbSpecialization.SelectedItem = spec;
                }
                
                // Passport is primary key and cannot be edited on update
                txtPassport.ReadOnly = true;
                txtPassport.Enabled = false;
            }
            else
            {
                ClearInputs();
            }
        }

        private void ClearInputs()
        {
            txtPassport.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            cmbSpecialization.SelectedIndex = 0;
            txtPassport.ReadOnly = false;
            txtPassport.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string pass = txtPassport.Text.Trim();
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string spec = cmbSpecialization.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(pass))
            {
                InputValidator.PlayBeepAndShowWarning(txtPassport, "رقم جواز السفر");
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                InputValidator.PlayBeepAndShowWarning(txtName, "اسم الفني");
                return;
            }
            if (string.IsNullOrWhiteSpace(phone))
            {
                InputValidator.PlayBeepAndShowWarning(txtPhone, "رقم الهاتف");
                return;
            }
            if (string.IsNullOrWhiteSpace(spec))
            {
                InputValidator.PlayBeepAndShowWarning(cmbSpecialization, "تخصص الفني");
                return;
            }

            try
            {
                // Check if passport exists
                object obj = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Technicians WHERE TechnicianPassport = @pass",
                    new Dictionary<string, object> { { "@pass", pass } }
                );

                int exists = Convert.ToInt32(obj);

                if (exists > 0)
                {
                    // Update
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Technicians SET TechnicianName = @name, TechnicianPhone = @phone, Specialization = @spec WHERE TechnicianPassport = @pass",
                        new Dictionary<string, object>
                        {
                            { "@name", name },
                            { "@phone", phone },
                            { "@spec", spec },
                            { "@pass", pass }
                        }
                    );
                    MessageBox.Show("تم تحديث بيانات الفني بنجاح فندقياً!", "تحديث البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                }
                else
                {
                    // Insert
                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO Technicians (TechnicianPassport, TechnicianName, TechnicianPhone, Specialization) VALUES (@pass, @name, @phone, @spec)",
                        new Dictionary<string, object>
                        {
                            { "@pass", pass },
                            { "@name", name },
                            { "@phone", phone },
                            { "@spec", spec }
                        }
                    );
                    MessageBox.Show("تم تسجيل الفني والتقني الجديد بنجاح فندقياً!", "تسجيل جديد", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                }

                LoadTechniciansData();
                ClearInputs();
                
                // Set result to OK so parent form updates its dropdown
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات الفني:\n" + ex.Message, "خطأ حفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTechs.SelectedRows.Count == 0) return;
            string pass = dgvTechs.SelectedRows[0].Cells["TechnicianPassport"].Value?.ToString();

            if (string.IsNullOrEmpty(pass)) return;

            var confirm = MessageBox.Show($"هل أنت متأكد من رغبتك في حذف الفني صاحب جواز السفر رقم: {pass} نهائياً؟", "تأكيد حذف فني", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Technicians WHERE TechnicianPassport = @pass",
                    new Dictionary<string, object> { { "@pass", pass } }
                );

                MessageBox.Show("تم حذف الفني والتقني من النظام بنجاح!", "حذف ناجح", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                LoadTechniciansData();
                ClearInputs();
                
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حذف الفني (قد يكون الفني مسنداً لبلاغات صيانة نشطة):\n" + ex.Message, "خطأ حذف", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TechniciansManagementForm_Load(object sender, EventArgs e)
        {

        }
    }
}
