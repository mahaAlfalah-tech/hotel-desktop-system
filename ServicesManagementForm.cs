using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class ServicesManagementForm : Form
    {
        private DataTable _dtPackages;
        private DataTable _dtServices;
        private string _selectedItemName = "";

        public ServicesManagementForm()
        {
            InitializeComponent();
        }

        private async void ServicesManagementForm_Load(object sender, EventArgs e)
        {
            // Explicitly force labels to align right to bypass WinForms RTL alignment flip bug
            lblHeaderTitle.RightToLeft = RightToLeft.No;
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleRight;

            lblHeaderSubtitle.RightToLeft = RightToLeft.No;
            lblHeaderSubtitle.TextAlign = ContentAlignment.MiddleRight;

            lblSidebarTitle.RightToLeft = RightToLeft.No;
            lblSidebarTitle.TextAlign = ContentAlignment.MiddleRight;

            lblItemName.RightToLeft = RightToLeft.No;
            lblItemName.TextAlign = ContentAlignment.MiddleRight;

            lblPrice.RightToLeft = RightToLeft.No;
            lblPrice.TextAlign = ContentAlignment.MiddleRight;

            ConfigureGridColumns();
            UITheme.ApplyFont(this);
            await RefreshDataAsync();
        }

        private void ConfigureGridColumns()
        {
            // Packages Grid
            dgvPackages.AutoGenerateColumns = false;
            dgvPackages.Columns.Clear();
            dgvPackages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPackages.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PackageName", Name = "PackageName", HeaderText = "اسم الخدمة الأساسية / الباقة" });
            dgvPackages.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BasePrice", Name = "BasePrice", HeaderText = "سعر الخدمة الأساسي (د.ل)" });
            dgvPackages.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", Name = "Description", HeaderText = "وصف محتويات الباقة" });

            // Services Grid
            dgvServices.AutoGenerateColumns = false;
            dgvServices.Columns.Clear();
            dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ServiceName", Name = "ServiceName", HeaderText = "اسم الخدمة الترفيهية" });
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", Name = "Price", HeaderText = "سعر الخدمة المفردة (د.ل)" });
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", Name = "Description", HeaderText = "تفاصيل ووصف الخدمة ومميزاتها" });
        }

        private async Task RefreshDataAsync()
        {
            try
            {
                // استبعاد الباقات المجانية (سعرها 0)
                string queryPackages = "SELECT * FROM Packages WHERE BasePrice > 0 ORDER BY PackageName ASC";
                _dtPackages = await Task.Run(() => DatabaseHelper.ExecuteQuery(queryPackages));
                dgvPackages.DataSource = null;
                dgvPackages.DataSource = _dtPackages;

                // نفس الشيء للخدمات لو حبيت
                string queryServices = "SELECT * FROM Services WHERE Price > 0 ORDER BY ServiceName ASC";
                _dtServices = await Task.Run(() => DatabaseHelper.ExecuteQuery(queryServices));
                dgvServices.DataSource = null;
                dgvServices.DataSource = _dtServices;

                _selectedItemName = "";
                txtItemName.Text = "";
                numPrice.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            await RefreshDataAsync();
        }

        private void dgvPackages_SelectionChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedIndex == 0 && dgvPackages.CurrentRow != null && dgvPackages.CurrentRow.Index >= 0)
            {
                try
                {
                    _selectedItemName = dgvPackages.CurrentRow.Cells["PackageName"].Value.ToString();
                    txtItemName.Text = _selectedItemName;
                    numPrice.Value = Convert.ToDecimal(dgvPackages.CurrentRow.Cells["BasePrice"].Value);
                }
                catch { }
            }
        }

        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedIndex == 1 && dgvServices.CurrentRow != null && dgvServices.CurrentRow.Index >= 0)
            {
                try
                {
                    _selectedItemName = dgvServices.CurrentRow.Cells["ServiceName"].Value.ToString();
                    txtItemName.Text = _selectedItemName;
                    numPrice.Value = Convert.ToDecimal(dgvServices.CurrentRow.Cells["Price"].Value);
                }
                catch { }
            }
        }

        private async void btnUpdatePrice_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedItemName))
            {
                MessageBox.Show("من فضلك، اختر باقة أو خدمة أولاً لتحديث سعرها.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal price = numPrice.Value;

            try
            {
                if (tabControl.SelectedIndex == 0)
                {
                    // Update Package Price
                    string query = "UPDATE Packages SET BasePrice = @price WHERE PackageName = @name";
                    await Task.Run(() => DatabaseHelper.ExecuteNonQuery(query, new Dictionary<string, object>
                    {
                        { "@price", price },
                        { "@name", _selectedItemName }
                    }));
                    MessageBox.Show($"تم تحديث السعر الأساسي لباقة ({txtItemName.Text}) بنجاح إلى ({price:N2} د.ل).", "تم التحديث بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Update Service Price
                    string query = "UPDATE Services SET Price = @price WHERE ServiceName = @name";
                    await Task.Run(() => DatabaseHelper.ExecuteNonQuery(query, new Dictionary<string, object>
                    {
                        { "@price", price },
                        { "@name", _selectedItemName }
                    }));
                    MessageBox.Show($"تم تحديث سعر خدمة ({txtItemName.Text}) بنجاح إلى ({price:N2} د.ل).", "تم التحديث بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحديث الأسعار بقاعدة البيانات:\n" + ex.Message, "خطأ في التحديث", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void dgvPackages_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
