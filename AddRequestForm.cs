using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class AddRequestForm : Form
    {
        private readonly HotelManager _manager;
        private DataTable _dtCostsLocal;
        private List<Technician> _techniciansList = new List<Technician>();

        public AddRequestForm(HotelManager manager)
        {
            _manager = manager;
            InitializeComponent();
            UITheme.ApplyFont(this);
        }

        private void AddRequestForm_Load(object sender, EventArgs e)
        {
            // 1. Setup local cost DataTable & Grid (Hidden in UI, kept only for initialization safety)
            SetupCostsLocalTable();

            // 2. Populate Room Numbers Combobox from Database Rooms table
            cmbRoomNo.Items.Clear();
            try
            {
                foreach (var r in _manager.Rooms.OrderBy(rm => rm.RoomNumber))
                {
                    cmbRoomNo.Items.Add(r.RoomNumber);
                }
            }
            catch { }
            if (cmbRoomNo.Items.Count > 0) cmbRoomNo.SelectedIndex = 0;

            // Initialize and wire cmbLocationType
            cmbLocationType.Items.Clear();
            cmbLocationType.Items.AddRange(new string[] { "غرفة نزيل", "المسبح", "صالة الجيم", "المطعم الرئيسي", "اللوبي/الاستقبال" });
            cmbLocationType.SelectedIndex = 0;
            cmbLocationType.SelectedIndexChanged += (s, ev) => {
                bool isRoom = cmbLocationType.SelectedItem?.ToString() == "غرفة نزيل";
                cmbRoomNo.Enabled = isRoom;
                cmbRoomNo.Visible = isRoom;
            };

            // 3. Populate Issue Types
            string[] issueTypes = { "كهرباء", "سباكة", "تكييف", "نجارة", "أخرى" };
            cmbIssueType.Items.Clear();
            cmbIssueType.Items.AddRange(issueTypes);
            if (cmbIssueType.Items.Count > 0) cmbIssueType.SelectedIndex = 0;

            // 4. Populate Priorities
            string[] priorities = { "عاجل", "عالي", "متوسط", "منخفض" };
            cmbPriority.Items.Clear();
            cmbPriority.Items.AddRange(priorities);
            if (cmbPriority.Items.Count > 0) cmbPriority.SelectedIndex = 2; // Default to 'متوسط'

            // 5. Load and Populate Technicians from DB
            LoadTechnicians();

            // Bind technicians to cmbAssignTechNew directly
            cmbAssignTechNew.DisplayMember = "TechnicianName"; // تم التحديث لعرض الاسم الصافي بالملي
            cmbAssignTechNew.ValueMember = "TechnicianPassport";
            cmbAssignTechNew.DataSource = null;
            cmbAssignTechNew.DataSource = _techniciansList;

            if (_techniciansList.Count > 0)
            {
                cmbAssignTechNew.SelectedIndex = 0;
            }

            // 6. Simplify the UI by hiding/repositioning as requested by the user
            lblTechType.Visible = false;
            rdoInternal.Visible = false;
            rdoExternal.Visible = false;
            lblLaborCost.Visible = false;
            numLaborCost.Visible = false;
            pnlCosts.Visible = false;

            // Reposition cmbAssignTechNew & lblAssignTechNew
            lblAssignTechNew.Location = new Point(lblAssignTechNew.Location.X, 218);
            cmbAssignTechNew.Location = new Point(cmbAssignTechNew.Location.X, 215);

            // Reposition chkOutOfOrder
            chkOutOfOrder.Location = new Point(chkOutOfOrder.Location.X, 255);

            // Shrink main panel and form size
            pnlMain.Height = 295;
            btnSubmit.Location = new Point(btnSubmit.Location.X, 325);
            btnCancel.Location = new Point(btnCancel.Location.X, 325);
            this.ClientSize = new Size(this.ClientSize.Width, 385);
        }

        private void SetupCostsLocalTable()
        {
            _dtCostsLocal = new DataTable();
            _dtCostsLocal.Columns.Add("Type", typeof(string));
            _dtCostsLocal.Columns.Add("Statement", typeof(string));
            _dtCostsLocal.Columns.Add("Qty", typeof(int));
            _dtCostsLocal.Columns.Add("Price", typeof(decimal));
            _dtCostsLocal.Columns.Add("Total", typeof(decimal), "Qty * Price");

            dgvCosts.AutoGenerateColumns = false;
            dgvCosts.Columns.Clear();

            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Type", Name = "Type", HeaderText = "النوع", Width = 50 });
            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Statement", Name = "Statement", HeaderText = "البيان", Width = 110 });
            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Qty", Name = "Qty", HeaderText = "الكمية", Width = 45 });
            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", Name = "Price", HeaderText = "السعر", Width = 55 });
            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Total", Name = "Total", HeaderText = "الإجمالي", Width = 60 });

            dgvCosts.DataSource = _dtCostsLocal;

            cmbCostType.SelectedIndex = 0;
        }

        private void LoadTechnicians()
        {
            _techniciansList.Clear();
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Technicians");
                foreach (DataRow row in dt.Rows)
                {
                    _techniciansList.Add(new Technician
                    {
                        TechnicianPassport = row["TechnicianPassport"].ToString(),
                        TechnicianName = row["TechnicianName"].ToString(),
                        TechnicianPhone = row["TechnicianPhone"].ToString(),
                        Specialization = row["Specialization"].ToString(),

                        // Map old fields to keep existing code compiling
                        TechnicianID = 0,
                        FullName = row["TechnicianName"].ToString(),
                        Specialty = row["Specialization"].ToString(),
                        TechnicianType = "Internal",
                        IsAvailable = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل الفنيين من قاعدة البيانات" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string location = "";
            if (cmbLocationType.SelectedItem?.ToString() == "غرفة نزيل")
            {
                location = cmbRoomNo.Text.Trim();
                if (string.IsNullOrEmpty(location))
                {
                    MessageBox.Show("من فضلك، اختر أو اكتب رقم الغرفة أولاً.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbRoomNo.Focus();
                    return;
                }
            }
            else
            {
                location = cmbLocationType.SelectedItem?.ToString() ?? "";
            }

            string issueType = cmbIssueType.SelectedItem.ToString();
            string priority = cmbPriority.SelectedItem.ToString();
            string desc = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("من فضلك، اكتب تفاصيل ووصف العطل الفني بوضوح أولاً.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return;
            }

            // Get selected technician details
            string techPassport = "";
            string techName = "غير معين";
            if (cmbAssignTechNew.SelectedItem is Technician tech)
            {
                techPassport = tech.TechnicianPassport;
                techName = tech.TechnicianName;
            }

            // قراءة حالة التشيك بوكس بالظبط من الواجهة
            bool isOOO = chkOutOfOrder.Checked;

            // Transactional Save in SQL Server
            using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert request using composite primary key (RoomNumber, RequestTimestamp)
                        string reqQuery = @"
                            INSERT INTO MaintenanceRequests (RoomNumber, RequestTimestamp, IssueType, Description, Priority, Status, AssignedTechnicianPassport)
                            VALUES (@room, @timestamp, @type, @desc, @prio, N'قيد الانتظار', @techPassport);";

                        using (var cmd = new SqlCommand(reqQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@room", location);
                            cmd.Parameters.AddWithValue("@timestamp", DateTime.Now);
                            cmd.Parameters.AddWithValue("@type", issueType);
                            cmd.Parameters.AddWithValue("@desc", desc);
                            cmd.Parameters.AddWithValue("@prio", priority);
                            cmd.Parameters.AddWithValue("@techPassport", techPassport);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. 🌟 اتخاذ القرار بناءً على ضغطة الـ CheckBox بالظبط 🌟
                        if (int.TryParse(location, out int parsedRoomNo))
                        {
                            // لو التشيك بوكس مضغوط (True) تتحول لـ OutOfOrder، ولو مش مضغوط (False) تقعد Available
                            string targetStatus = isOOO ? "OutOfOrder" : "Available";

                            // تحديث السيرفر فوراً بالوضع الجديد
                            string roomQuery = "UPDATE Rooms SET Status = @status WHERE RoomNumber = @room";
                            using (var cmd = new SqlCommand(roomQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@status", targetStatus);
                                cmd.Parameters.AddWithValue("@room", parsedRoomNo);
                                cmd.ExecuteNonQuery();
                            }

                           
                            var room = _manager.GetRoom(parsedRoomNo);
                            if (room != null)
                            {
                                room.Status = isOOO ? RoomStatus.OutOfOrder : RoomStatus.Available;
                            }
                        }

                        trans.Commit();
                        MessageBox.Show($"تم تسجيل بلاغ الصيانة بنجاح للمكان ({location}) وتعيينه للفني ({techName}) بنجاح.", "تم تسجيل بلاغ الصيانة", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show($"حدث خطأ أثناء حفظ بلاغ الصيانة:\n{ex.Message}", "خطأ في الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}