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
    public partial class MaintenanceForm : Form
    {
        private readonly HotelManager _manager;
        private List<Technician> _techniciansList = new List<Technician>();

        // Active card-filter state (null means no card filter active)
        private string _activeCardFilter = null;

        // Cached card counts so OnPaint NEVER hits SQL Server
        private int _countNew = 0;
        private int _countInProgress = 0;
        private int _countCritical = 0;
        private int _countCompleted = 0;
        private List<MaintenanceRequest> _cachedRequests = null;

        public MaintenanceForm(HotelManager manager)
        {
            _manager = manager;
            InitializeComponent();
            this.pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.PrimaryDark))
                {
                    e.Graphics.DrawLine(pen, 0, this.pnlHeader.Height - 1, this.pnlHeader.Width, this.pnlHeader.Height - 1);
                }
            };
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(cardNew);
            UITheme.EnableDoubleBuffer(cardInProgress);
            UITheme.EnableDoubleBuffer(cardCritical);
            UITheme.EnableDoubleBuffer(cardCompleted);
            UITheme.EnableDoubleBuffer(pnlGridContainer);
            UITheme.EnableDoubleBuffer(pnlActionsCard);
            UITheme.EnableDoubleBuffer(dgvRequests);
            UITheme.ApplyFont(this);
        }

        private async void MaintenanceForm_Load(object sender, EventArgs e)
        {
            cardNew.BackColor = Color.Transparent;
            cardInProgress.BackColor = Color.Transparent;
            cardCritical.BackColor = Color.Transparent;
            cardCompleted.BackColor = Color.Transparent;
            pnlFiltersInner.BackColor = Color.Transparent;
            pnlGridContainer.BackColor = Color.Transparent;
            pnlActionsCard.BackColor = Color.Transparent;

            // 1. Populate Filter Issue Types
            string[] issueTypes = { "كهرباء", "سباكة", "تكييف", "نجارة", "أخرى" };
            cmbFilterType.Items.Clear();
            cmbFilterType.Items.Add("الكل");
            cmbFilterType.Items.AddRange(issueTypes);
            cmbFilterType.SelectedIndex = 0;

            // 2. Populate Filter Priorities
            string[] priorities = { "عاجل", "عالي", "متوسط", "منخفض" };
            cmbFilterPriority.Items.Clear();
            cmbFilterPriority.Items.Add("الكل");
            cmbFilterPriority.Items.AddRange(priorities);
            cmbFilterPriority.SelectedIndex = 0;

            // 3. Populate Filter Statuses
            string[] statuses = { "قيد الانتظار", "قيد التنفيذ", "مؤجل - يحتاج لقطع غيار", "مكتمل ومصلح" };
            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.Add("الكل");
            cmbFilterStatus.Items.AddRange(statuses);
            cmbFilterStatus.SelectedIndex = 0;

            // 4. Wire btnOpenAddDialog
            btnOpenAddDialog.Click += new System.EventHandler(this.btnOpenAddDialog_Click);

            // Create and add btnManageTechs button dynamically in the left column
            Button btnManageTechs = new Button
            {
                Text = "👨‍🔧  إدارة الفنيين والتقنيين",
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnManageTechs.FlatAppearance.BorderSize = 0;
            btnManageTechs.Click += (s, ev) =>
            {
                using (var dlg = new TechniciansManagementForm())
                {
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        LoadTechnicians();
                        cmbTechnician.DataSource = null;
                        cmbTechnician.DataSource = new List<Technician>(_techniciansList);
                    }
                }
            };
            pnlLeftColumn.Controls.Add(btnManageTechs);
            btnManageTechs.BringToFront();
            pnlLeftSpacer.BringToFront();
            pnlActionsCard.BringToFront();

            cmbNewStatus.Items.Clear();
            cmbNewStatus.Items.AddRange(new string[] { "قيد الانتظار", "قيد التنفيذ", "مؤجل - يحتاج لقطع غيار", "مكتمل ومصلح" });
            cmbNewStatus.SelectedIndex = 0;

            // 6. Wire Card click events recursively
            cardNew.Click += (s, ev) => ToggleCardFilter("قيد الانتظار");
            cardInProgress.Click += (s, ev) => ToggleCardFilter("قيد التنفيذ");
            cardCritical.Click += (s, ev) => ToggleCardFilter("عاجل");
            cardCompleted.Click += (s, ev) => ToggleCardFilter("مكتمل");

            // Setup grid columns
            ConfigureGridColumns();

            // Load technicians and requests asynchronously so form opens instantaneously
            var initData = await System.Threading.Tasks.Task.Run(() =>
            {
                var techs = new List<Technician>();
                try
                {
                    DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Technicians");
                    foreach (DataRow row in dt.Rows)
                    {
                        techs.Add(new Technician
                        {
                            TechnicianPassport = row["TechnicianPassport"].ToString(),
                            TechnicianName = row["TechnicianName"].ToString(),
                            TechnicianPhone = row["TechnicianPhone"].ToString(),
                            Specialization = row["Specialization"].ToString(),
                            TechnicianID = 0,
                            FullName = row["TechnicianName"].ToString(),
                            Specialty = row["Specialization"].ToString(),
                            TechnicianType = "Internal",
                            IsAvailable = true
                        });
                    }
                }
                catch { }
                var reqs = _manager.MaintenanceRequests;
                return new { Techs = techs, Reqs = reqs };
            });

            if (this.IsDisposed) return;

            _techniciansList = initData.Techs;
            cmbTechnician.DisplayMember = "TechnicianName";
            cmbTechnician.ValueMember = "TechnicianPassport";
            cmbTechnician.DataSource = null;
            cmbTechnician.DataSource = new List<Technician>(_techniciansList);

            _cachedRequests = initData.Reqs;
            ApplyRequestsAndBind(reloadFromDb: false);
            UITheme.ApplyFont(this);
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

        private void ConfigureGridColumns()
        {
            dgvRequests.AutoGenerateColumns = false;
            dgvRequests.Columns.Clear();

            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", Name = "ID", HeaderText = "رقم البلاغ", Width = 80 });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RoomNumber", Name = "RoomNumber", HeaderText = "مكان العطل (الغرفة/المرفق)", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IssueType", Name = "IssueType", HeaderText = "نوع العطل", Width = 110 });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Priority", Name = "Priority", HeaderText = "الأولية", Width = 95 });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AssignedTo", Name = "AssignedTo", HeaderText = "الفني المسؤول", Width = 180 });
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", Name = "Status", HeaderText = "الحالة الحالية", Width = 140 });
        }

        public void RefreshAll()
        {
            ApplyRequestsAndBind(reloadFromDb: true);
        }

        private void ApplyRequestsAndBind(bool reloadFromDb)
        {
            // Fetch requests ONCE (never inside Paint!)
            if (reloadFromDb || _cachedRequests == null)
            {
                _cachedRequests = _manager.MaintenanceRequests;
            }

            var allReqs = _cachedRequests;
            _countNew = allReqs.Count(r => r.Status == "قيد الانتظار" || r.Status == "جديد");
            _countInProgress = allReqs.Count(r => r.Status == "قيد التنفيذ");
            _countCritical = allReqs.Count(r => r.Priority == "عاجل" && !r.Status.Contains("مكتمل"));
            _countCompleted = allReqs.Count(r => r.Status.Contains("مكتمل"));

            cardNew.Invalidate();
            cardInProgress.Invalidate();
            cardCritical.Invalidate();
            cardCompleted.Invalidate();

            var list = allReqs.AsEnumerable();

            // Search by room text or description
            string search = txtSearchRoom.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(r => r.RoomNumber.ToString().Contains(search) || r.Description.Contains(search));
            }

            // Filter Status Dropdown
            if (cmbFilterStatus.SelectedIndex > 0)
            {
                string stat = cmbFilterStatus.SelectedItem.ToString();
                list = list.Where(r => r.Status == stat);
            }

            // Filter Priority
            if (cmbFilterPriority.SelectedIndex > 0)
            {
                string prio = cmbFilterPriority.SelectedItem.ToString();
                list = list.Where(r => r.Priority == prio);
            }

            // Filter Issue Type
            if (cmbFilterType.SelectedIndex > 0)
            {
                string typ = cmbFilterType.SelectedItem.ToString();
                list = list.Where(r => r.IssueType == typ);
            }

            // Filter Date
            if (dtpFilterDate.Checked)
            {
                DateTime date = dtpFilterDate.Value.Date;
                list = list.Where(r => r.CreatedAt.Date == date);
            }

            // Active Card Filter
            if (!string.IsNullOrEmpty(_activeCardFilter))
            {
                if (_activeCardFilter == "عاجل")
                    list = list.Where(r => r.Priority == "عاجل" && !r.Status.Contains("مكتمل"));
                else if (_activeCardFilter == "مكتمل")
                    list = list.Where(r => r.Status.Contains("مكتمل"));
                else if (_activeCardFilter == "قيد الانتظار")
                    list = list.Where(r => r.Status == "قيد الانتظار" || r.Status == "جديد");
                else
                    list = list.Where(r => r.Status == _activeCardFilter);
            }

            // Bind to DataGridView safely without auto-generating default English columns
            dgvRequests.AutoGenerateColumns = false;
            dgvRequests.DataSource = null;
            dgvRequests.DataSource = list.Select(r => new {
                ID = r.ID,
                RoomNumber = r.RoomNumber,
                IssueType = r.IssueType,
                Description = r.Description,
                Priority = r.Priority,
                Status = r.Status,
                AssignedTo = r.AssignedTo,
                CreatedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            // Refresh selections
            UpdateActionsVisibility();
        }

        private void ToggleCardFilter(string filterType)
        {
            if (_activeCardFilter == filterType)
            {
                _activeCardFilter = null; // Toggle off
            }
            else
            {
                _activeCardFilter = filterType; // Toggle on
            }
            ApplyRequestsAndBind(reloadFromDb: false);
        }

        private void UpdateActionsVisibility()
        {
            if (dgvRequests.Columns.Count == 0 || !dgvRequests.Columns.Contains("ID") || dgvRequests.CurrentRow == null || dgvRequests.CurrentRow.Index < 0)
            {
                lblSelectPrompt.Visible = true;
                lblAssignTech.Visible = false;
                cmbTechnician.Visible = false;
                btnAssignTech.Visible = false;
                btnMarkCompleted.Visible = false;
                lblPostpone.Visible = false;
                cmbNewStatus.Visible = false;
                btnUpdateStatus.Visible = false;

                lblDetailLocation.Visible = false;
                lblDetailIssueType.Visible = false;
                lblDetailPriority.Visible = false;
                lblDetailTech.Visible = false;
                lblDetailStatus.Visible = false;
                lblDetailDescTitle.Visible = false;
                txtDetailDesc.Visible = false;
                return;
            }

            bool hasSelection = dgvRequests.CurrentRow != null && dgvRequests.CurrentRow.Index >= 0;
            lblSelectPrompt.Visible = !hasSelection;

            lblAssignTech.Visible = hasSelection;
            cmbTechnician.Visible = hasSelection;
            btnAssignTech.Visible = hasSelection;
            btnMarkCompleted.Visible = hasSelection;
            lblPostpone.Visible = hasSelection;
            cmbNewStatus.Visible = hasSelection;
            btnUpdateStatus.Visible = hasSelection;

            lblDetailLocation.Visible = hasSelection;
            lblDetailIssueType.Visible = hasSelection;
            lblDetailPriority.Visible = hasSelection;
            lblDetailTech.Visible = hasSelection;
            lblDetailStatus.Visible = hasSelection;
            lblDetailDescTitle.Visible = hasSelection;
            txtDetailDesc.Visible = hasSelection;

            if (hasSelection)
            {
                try
                {
                    var idVal = dgvRequests.CurrentRow.Cells["ID"].Value;
                    if (idVal != null)
                    {
                        int id = Convert.ToInt32(idVal);
                        var req = _manager.MaintenanceRequests.FirstOrDefault(r => r.ID == id);
                        if (req != null)
                        {
                            lblDetailLocation.Text = "📍 مكان العطل: " + req.RoomNumber;
                            lblDetailIssueType.Text = "🛠️ نوع العطل: " + req.IssueType;
                            lblDetailPriority.Text = "🚨 الأولوية: " + req.Priority;
                            lblDetailStatus.Text = "📊 الحالة الحالية: " + req.Status;

                            string currentTechName = "غير معين";
                            if (!string.IsNullOrEmpty(req.AssignedTo))
                            {
                                var tech = _techniciansList.FirstOrDefault(t => t.TechnicianPassport == req.AssignedTo || t.FullName == req.AssignedTo || t.DisplayName == req.AssignedTo);
                                currentTechName = tech != null ? tech.TechnicianName : req.AssignedTo;
                            }
                            lblDetailTech.Text = "👨‍🔧 الفني المسؤول: " + currentTechName;

                            var matchingTech = cmbTechnician.Items.Cast<Technician>().FirstOrDefault(t => t.FullName == req.AssignedTo || t.DisplayName == req.AssignedTo);
                            if (matchingTech != null)
                            {
                                cmbTechnician.SelectedItem = matchingTech;
                            }
                            else
                            {
                                cmbTechnician.SelectedIndex = cmbTechnician.Items.Count > 0 ? 0 : -1;
                            }
                            cmbNewStatus.SelectedItem = cmbNewStatus.Items.Contains(req.Status) ? req.Status : (cmbNewStatus.Items.Count > 0 ? cmbNewStatus.Items[0] : null);
                        }
                    }
                }
                catch
                {
                    // Fallback to safe defaults
                }
            }
        }

        private void dgvRequests_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActionsVisibility();
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtSearchRoom.Text = "";
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterPriority.SelectedIndex = 0;
            cmbFilterType.SelectedIndex = 0;
            dtpFilterDate.Checked = false;
            _activeCardFilter = null;
            RefreshAll();
        }

        // ══════════════════════════════════════════════════════════════════
        // 🌟 دالة البلاغ الجديد المحدثة لتقوم بالتحديث التلقائي للداشبورد 🌟
        // ══════════════════════════════════════════════════════════════════
        private void btnOpenAddDialog_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddRequestForm(_manager))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var lastRequest = _manager.MaintenanceRequests.OrderByDescending(r => r.ID).FirstOrDefault();
                        if (lastRequest != null && int.TryParse(lastRequest.RoomNumber, out int roomNo))
                        {
                            // 1. تحديث حالة الغرفة في السيرفر لتقعد تحت الصيانة
                            string updateRoomSql = "UPDATE Rooms SET Status = 'Maintenance' WHERE RoomNumber = @room";
                            DatabaseHelper.ExecuteNonQuery(updateRoomSql, new Dictionary<string, object> { { "@room", roomNo } });

                            // 2. تحديث كاش المنظومة الداخلي
                            var room = _manager.GetRoom(roomNo);
                            if (room != null)
                            {
                                room.Status = RoomStatus.Maintenance;
                            }
                        }
                    }
                    catch { /* تجنب أي انهيار في حال كان البلاغ لمرفق عام وليس لغرفة */ }

                    // إعادة تنشيط الشاشة الحالية وجداولها
                    RefreshAll();

                    // 🎯 استدعاء وإرسال نبضة التحديث التلقائي إلى شاشة الداشبورد الأب 🎯
                    if (this.Owner != null)
                    {
                        this.Owner.Refresh();

                        // البحث عن دالة تحديث الأرقام داخل كلاس الداشبورد الرئيسي واستدعاؤها
                        var loadStatsMethod = this.Owner.GetType().GetMethod("LoadDashboardStats");
                        if (loadStatsMethod != null)
                        {
                            loadStatsMethod.Invoke(this.Owner, null);
                        }
                    }
                }
            }
        }

        private void btnAssignTech_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0) return;
            int id = (int)dgvRequests.SelectedRows[0].Cells["ID"].Value;
            var req = _manager.MaintenanceRequests.FirstOrDefault(r => r.ID == id);

            if (req != null && cmbTechnician.SelectedItem is Technician tech)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE MaintenanceRequests SET AssignedTechnicianPassport = @tech, Status = CASE WHEN Status = N'جديد' OR Status = N'قيد الانتظار' THEN N'قيد التنفيذ' ELSE Status END WHERE RoomNumber = @room AND RequestTimestamp = @timestamp",
                        new Dictionary<string, object>
                        {
                            { "@tech", tech.TechnicianPassport },
                            { "@room", req.RoomNumber },
                            { "@timestamp", req.RequestTimestamp }
                        }
                    );

                    RefreshAll();
                    MessageBox.Show($"تم إسناد البلاغ بنجاح إلى الفني المختص ({tech.DisplayName})!", "تم الإسناد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء تعيين الفني" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("يرجى اختيار فني صالح أولاً.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0) return;
            int id = (int)dgvRequests.SelectedRows[0].Cells["ID"].Value;
            var req = _manager.MaintenanceRequests.FirstOrDefault(r => r.ID == id);

            if (req != null)
            {
                using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (var trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string updateStatusQuery = "UPDATE MaintenanceRequests SET Status = N'مكتمل ومصلح' WHERE RoomNumber = @room AND RequestTimestamp = @timestamp";
                            using (var cmd = new SqlCommand(updateStatusQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@room", req.RoomNumber);
                                cmd.Parameters.AddWithValue("@timestamp", req.RequestTimestamp);
                                cmd.ExecuteNonQuery();
                            }

                            if (int.TryParse(req.RoomNumber, out int parsedRoomNo))
                            {
                                var room = _manager.GetRoom(parsedRoomNo);
                                if (room != null && (room.Status == RoomStatus.Maintenance || room.Status == RoomStatus.OutOfOrder))
                                {
                                    string updateRoomQuery = "UPDATE Rooms SET Status = 'Available' WHERE RoomNumber = @room";
                                    using (var cmd = new SqlCommand(updateRoomQuery, conn, trans))
                                    {
                                        cmd.Parameters.AddWithValue("@room", parsedRoomNo);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            trans.Commit();
                            MessageBox.Show($"تم تسجيل إنجاز وإغلاق بلاغ الصيانة #{id} بنجاح، وإرجاع المكان للخدمة.", "تم إغلاق البلاغ بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show($"حدث خطأ أثناء محاولة إغلاق البلاغ:\n{ex.Message}", "خطأ في الإجراء", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                RefreshAll();
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0) return;
            int id = (int)dgvRequests.SelectedRows[0].Cells["ID"].Value;
            string stat = cmbNewStatus.SelectedItem.ToString();

            _manager.UpdateRequestStatus(id, stat);
            RefreshAll();
            MessageBox.Show($"تم تحديث حالة البلاغ رقم #{id} بنجاح إلى: ({stat}).", "تم التحديث", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ══════════════════════════════════════════════════════════════════
        //  رسم كروت الإحصائيات الفخمة (Premium Custom Paint Event Handlers)
        // ══════════════════════════════════════════════════════════════════
        private void CardNew_Paint(object sender, PaintEventArgs e)
        {
            bool isSelected = _activeCardFilter == "قيد الانتظار";
            DrawStatCard(e.Graphics, cardNew.ClientRectangle, "طلبات جديدة", _countNew.ToString(), "بانتظار الإسناد لفني", UITheme.PrimaryTeal, UITheme.PastelCyan, isSelected);
        }

        private void CardInProgress_Paint(object sender, PaintEventArgs e)
        {
            bool isSelected = _activeCardFilter == "قيد التنفيذ";
            DrawStatCard(e.Graphics, cardInProgress.ClientRectangle, "قيد التنفيذ", _countInProgress.ToString(), "أعطال يجري إصلاحها الآن", UITheme.Warning, UITheme.PastelPeach, isSelected);
        }

        private void CardCritical_Paint(object sender, PaintEventArgs e)
        {
            bool isSelected = _activeCardFilter == "عاجل";
            DrawStatCard(e.Graphics, cardCritical.ClientRectangle, "عاجل / متأخرة", _countCritical.ToString(), "تتطلب التدخل الفوري", UITheme.Danger, Color.FromArgb(254, 226, 226), isSelected);
        }

        private void CardCompleted_Paint(object sender, PaintEventArgs e)
        {
            bool isSelected = _activeCardFilter == "مكتمل";
            DrawStatCard(e.Graphics, cardCompleted.ClientRectangle, "مكتملة", _countCompleted.ToString(), "أعطال تم إنجازها بالكامل", UITheme.Success, UITheme.PastelMint, isSelected);
        }

        private void DrawStatCard(Graphics g, Rectangle rect, string title, string val, string desc, Color stateColor, Color backColor, bool isSelected)
        {
            UITheme.DrawPastelCard(g, rect, backColor, 18, false, isSelected, stateColor);

            int w = rect.Width;
            using (var titleFont = UITheme.GetFont(10f, FontStyle.Bold))
            using (var valFont = UITheme.GetFont(24f, FontStyle.Bold))
            using (var descFont = UITheme.GetFont(8.5f, FontStyle.Regular))
            {
                using (var brushText = new SolidBrush(UITheme.TextDark))
                using (var brushStateText = new SolidBrush(stateColor))
                using (var brushDesc = new SolidBrush(UITheme.TextMuted))
                {
                    int h = rect.Height;
                    g.DrawString(title, titleFont, brushStateText, new RectangleF(0, 8, w, 24), new StringFormat { Alignment = StringAlignment.Center });
                    g.DrawString(val, valFont, brushText, new RectangleF(0, Math.Max(28, (h - 46) / 2), w, 46), new StringFormat { Alignment = StringAlignment.Center });
                    g.DrawString(desc, descFont, brushDesc, new RectangleF(0, Math.Max(72, h - 25), w, 20), new StringFormat { Alignment = StringAlignment.Center });
                }
            }
        }

        private void pnlLeftCard_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel p)
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, p.ClientRectangle, Color.White, 12);
            }
        }

        private void pnlGridContainer_Paint(object sender, PaintEventArgs e)
        {
            BookingsListForm.DrawSmoothCard(e.Graphics, pnlGridContainer.ClientRectangle, Color.White, 12);
        }

        private void pnlFiltersInner_Paint(object sender, PaintEventArgs e)
        {
            BookingsListForm.DrawSmoothCard(e.Graphics, pnlFiltersInner.ClientRectangle, Color.White, 12);
            using (var pen = new Pen(Color.FromArgb(220, 225, 230), 1))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawRectangle(pen, 0, 0, pnlFiltersInner.Width - 1, pnlFiltersInner.Height - 1);
            }
        }

        private void pnlStats_Resize(object sender, EventArgs e)
        {
            int totalW = pnlStats.ClientSize.Width - 32;
            int cardW = Math.Max(100, (totalW - 48) / 4);
            int y = 6;
            int cardH = Math.Max(88, pnlStats.ClientSize.Height - 12);

            cardNew.SetBounds(16 + 3 * (cardW + 16), y, cardW, cardH);
            cardInProgress.SetBounds(16 + 2 * (cardW + 16), y, cardW, cardH);
            cardCritical.SetBounds(16 + 1 * (cardW + 16), y, cardW, cardH);
            cardCompleted.SetBounds(16 + 0 * (cardW + 16), y, cardW, cardH);
        }
    }
}