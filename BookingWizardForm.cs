using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class BookingWizardForm : Form
    {
        private BookingSession _session = new BookingSession();
        private List<Room> _availCache = new List<Room>();
        
        private Panel[] _panels;
        private int _currentStep = 1;
        private Guest _prefilledPrimaryGuest = null;
        private List<string> _availableTypes = new List<string>();
        private DataTable _dtAvailableRooms = null;
        private DataTable _dtPackages = null;
        private DataTable _dtServices = null;

        private readonly Color CBr = UITheme.CardBorder;
        private readonly Color CBg = UITheme.PageBg;
        private readonly Color CTeal = UITheme.PrimaryTeal;

        public BookingWizardForm(Guest prefilled) : this()
        {
            _prefilledPrimaryGuest = prefilled;
        }

        public BookingWizardForm() 
        { 
            InitializeComponent(); 
            _panels = new Panel[] { null, panel1, panel2, panel3, panel4, panel5, panel6 };
            dtIn.MinDate = DateTime.Today;
            dtOut.MinDate = DateTime.Today.AddDays(1);
            
            // Apply soft Teal & Sky-Gray colors
            this.BackColor = CBg;
            pnlBottom.BackColor = Color.White;
            pnlStepBar.BackColor = Color.White;
            cardStep1.BackColor = Color.Transparent;
            
            for (int i = 1; i <= 6; i++)
            {
                if (_panels[i] != null)
                {
                    _panels[i].BackColor = CBg;
                }
            }

            // Apply fonts and styles to the next/prev buttons
            btnNext.Font = GetAppFont(10.5f, FontStyle.Bold);
            btnNext.BackColor = CTeal;
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;

            btnPrev.Font = GetAppFont(10.5f, FontStyle.Bold);
            btnPrev.BackColor = Color.White;
            btnPrev.ForeColor = CTeal;
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.FlatAppearance.BorderColor = CTeal;
            btnPrev.FlatAppearance.BorderSize = 1;

            lblStepTitle.Font = GetAppFont(12.5f, FontStyle.Bold);
            lblTitleStep1.Font = GetAppFont(12f, FontStyle.Bold);
            lblDtIn.Font = GetAppFont(10f, FontStyle.Bold);
            lblDtOut.Font = GetAppFont(10f, FontStyle.Bold);
            dtIn.Font = GetAppFont(10f);
            dtOut.Font = GetAppFont(10f);
            numRooms.Font = GetAppFont(10f);

            lblDtIn.Left = dtIn.Left;
            lblDtIn.Width = dtIn.Width;
            lblDtOut.Left = dtOut.Left;
            lblDtOut.Width = dtOut.Width;
            lblNumRooms.Left = numRooms.Left;
            lblNumRooms.Width = numRooms.Width;

            ShowStep(1); 
            lblNumRooms.BringToFront(); // Ensure the required rooms label is in the very front
            
            // Recursively apply fonts and AutoSize to static controls
            ApplyGlobalFontsAndAutoSize(this);
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        // Recursive Helper to automatically style all controls with Cairo, set Labels to AutoSize = true, and preserve right-alignment
        private void ApplyGlobalFontsAndAutoSize(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.Name == "lblStepTitle")
                    {
                        lbl.Font = GetAppFont(13f, FontStyle.Bold);
                    }
                    else if (lbl.Font.Bold)
                    {
                        lbl.Font = GetAppFont(lbl.Font.Size, FontStyle.Bold);
                    }
                    else
                    {
                        lbl.Font = GetAppFont(lbl.Font.Size, FontStyle.Regular);
                    }
                    
                    // Enforce AutoSize = false to maintain exact positioning and avoid WinForms RTL alignment bugs
                    lbl.AutoSize = false;
                    lbl.Height = Math.Max(lbl.Height, 35); // Force Cairo minimum height to prevent vertical clipping (increased to 35px)
                    
                    // Enforce native RTL and MiddleLeft alignment to counteract WinForms text alignment mirroring
                    lbl.RightToLeft = RightToLeft.Yes;
                    lbl.TextAlign = ContentAlignment.MiddleLeft;
                }
                else if (c is Button btn)
                {
                    btn.Font = GetAppFont(btn.Font.Size, FontStyle.Bold);
                    btn.Height = Math.Max(btn.Height + 5, 45); // Increase button height dynamically for line comfort
                }
                else if (c is TextBox txt)
                {
                    txt.Font = GetAppFont(txt.Font.Size);
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = GetAppFont(cmb.Font.Size);
                }
                else if (c is NumericUpDown num)
                {
                    num.Font = GetAppFont(num.Font.Size);
                }
                else if (c is Panel pnl)
                {
                    if (pnl.Dock == DockStyle.None)
                    {
                        pnl.Height += 5; // Expand panels vertically to prevent clipping
                    }
                }
                
                if (c.HasChildren)
                {
                    ApplyGlobalFontsAndAutoSize(c);
                }
            }
        }

        private void pnlStepBar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; 
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int totalSteps = 6; 
            int padding = 50;
            int availableWidth = pnlStepBar.Width - (2 * padding);
            int spacing = availableWidth / (totalSteps - 1);
            for (int i = 1; i <= totalSteps; i++)
            {
                // Mirror step circle coordinate to flow from right to left (RTL)
                int cx = padding + (totalSteps - i) * spacing; 
                int cy = pnlStepBar.Height / 2;
                bool isDone = i < _currentStep; 
                bool isCurrent = i == _currentStep;
                
                // Color dots with Teal & Mint Green
                using (Brush circleBrush = isCurrent ? new SolidBrush(CTeal) : isDone ? new SolidBrush(Color.FromArgb(16, 185, 129)) : new SolidBrush(CBr))
                {
                    g.FillEllipse(circleBrush, cx - 15, cy - 15, 30, 30);
                }
                
                if (i < totalSteps)
                {
                    // Line goes from cx - 15 (left of step i) to cx - spacing + 15 (right of step i + 1)
                    using (Pen linePen = (i < _currentStep) ? new Pen(Color.FromArgb(16, 185, 129), 3) : new Pen(CBr, 3))
                    {
                        g.DrawLine(linePen, cx - 15, cy, cx - spacing + 15, cy);
                    }
                }
                
                string txt = i.ToString();
                using (Font font = GetAppFont(9.5f, FontStyle.Bold))
                {
                    g.DrawString(txt, font, Brushes.White, cx - 6, cy - 8);
                }
            }
            
            // Clean separator line
            using (Pen sepPen = new Pen(Color.FromArgb(229, 231, 235)))
            {
                g.DrawLine(sepPen, 0, pnlStepBar.Height - 1, pnlStepBar.Width, pnlStepBar.Height - 1);
            }
        }

        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {
            using (Pen sepPen = new Pen(Color.FromArgb(229, 231, 235)))
            {
                e.Graphics.DrawLine(sepPen, 0, 0, pnlBottom.Width, 0);
            }
        }

        private void cardStep1_Paint(object sender, PaintEventArgs e)
        {
            BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, cardStep1.Width, cardStep1.Height), Color.White, 16);
        }

        private void dtIn_ValueChanged(object sender, EventArgs e)
        {
            dtOut.MinDate = dtIn.Value.AddDays(1);
            _session.CheckIn = dtIn.Value.Date;
        }

        private void dtOut_ValueChanged(object sender, EventArgs e)
        {
            _session.CheckOut = dtOut.Value.Date;
        }

        private void numRooms_ValueChanged(object sender, EventArgs e)
        {
            _session.RoomsCount = (int)numRooms.Value;
        }

        private async Task LoadAvailableRoomsCacheAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    DataTable dtTypes = DatabaseHelper.ExecuteQuery(
                        "SELECT DISTINCT RoomType, CASE RoomType " +
                        "WHEN N'غرفة فردية (Single Room)' THEN 1 " +
                        "WHEN N'غرفة زوجية (Double Room)' THEN 2 " +
                        "WHEN N'جناح (Suite)' THEN 3 ELSE 4 END AS SortOrder " +
                        "FROM Rooms " +
                        "ORDER BY SortOrder ASC"
                    );
                    _availableTypes = new List<string>();
                    foreach (System.Data.DataRow row in dtTypes.Rows)
                    {
                        _availableTypes.Add(row["RoomType"].ToString());
                    }

                    _dtAvailableRooms = DatabaseHelper.ExecuteQuery(
                        "SELECT RoomNumber, PricePerNight, RoomType FROM Rooms WHERE Status = 'Available' ORDER BY RoomNumber ASC"
                    );
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل الغرف الشاغرة:\n{ex.Message}\n{ex.StackTrace}", "خطأ قاعدة بيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (_availableTypes == null || _availableTypes.Count == 0)
                {
                    _availableTypes = new List<string> { "غرفة فردية (Single Room)", "غرفة زوجية (Double Room)", "جناح (Suite)" };
                }
            }
        }

        private async Task LoadStep5DataAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    _dtPackages = DatabaseHelper.ExecuteQuery("SELECT PackageName, BasePrice FROM Packages");
                    // ORDER BY ServiceName (ServiceID may not exist in older installations)
                    _dtServices = DatabaseHelper.ExecuteQuery("SELECT ServiceName, Price FROM Services ORDER BY ServiceName ASC");
                });
            }
            catch { }
        }

        private async void ShowStep(int step)
        {
            _panels[_currentStep].Visible = false;
            _currentStep = step;
            lblStepTitle.Text = GetStepTitle(step);
            btnPrev.Enabled = (_currentStep > 1 && _currentStep < 6);
            
            if (_currentStep == 5) btnNext.Text = "تأكيد الحجز  ✔️";
            else if (_currentStep == 6) btnNext.Text = "خروج وإغلاق  🚪";
            else btnNext.Text = "التالي  ←";

            if (_currentStep == 2)
            {
                btnNext.Enabled = false;
                btnPrev.Enabled = false;
                await LoadAvailableRoomsCacheAsync();
                btnNext.Enabled = true;
                btnPrev.Enabled = (_currentStep > 1 && _currentStep < 6);
                BuildStep2();
            }
            else if (_currentStep == 3) BuildStep3();
            else if (_currentStep == 4) BuildStep4();
            else if (_currentStep == 5)
            {
                btnNext.Enabled = false;
                btnPrev.Enabled = false;
                await LoadStep5DataAsync();
                btnNext.Enabled = true;
                btnPrev.Enabled = (_currentStep > 1 && _currentStep < 6);
                BuildStep5();
            }

            _panels[_currentStep].Visible = true;
            
            // Format dynamic step elements recursively
            ApplyGlobalFontsAndAutoSize(_panels[_currentStep]);
            UITheme.ApplyFont(this);
            
            pnlStepBar.Invalidate();
        }

        private string GetStepTitle(int step)
        {
            switch (step)
            {
                case 1: return "الخطوة 1 — تحديد فترة الحجز وعدد غرف الفندق المطلوبة للنزلاء";
                case 2: return "الخطوة 2 — توزيع النزلاء واختيار أرقام الغرف المتوفرة الشاغرة";
                case 3: return "الخطوة 3 — تسجيل حقول بيانات النزلاء الأساسية والمطابقة لكل غرفة";
                case 4: return "الخطوة 4 — مراجعة ضوابط وشروط الإقامة وقوانين الاختلاط والمحارم";
                case 5: return "الخطوة 5 — مراجعة ملخص الفاتورة النهائي واختيار باقة الإقامة المعتمدة";
                case 6: return "الخطوة 6 — إتمام الحجز بنجاح وإصدار مرجع الوثيقة الفندقية";
                default: return "";
            }
        }

        private void L(Panel p, string text, int x, int y, int w) {
            Label lbl = new Label { Text = text, Location = new Point(x, y), Size = new Size(w, 22), ForeColor = Color.Black, Font = GetAppFont(10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            p.Controls.Add(lbl);
        }

        private void BuildStep2()
        {
            Panel parent = _panels[2]; parent.Controls.Clear(); Panel mainScroll = CreateScrollPanel(parent); int yOff = 10;

            List<string> availableTypes = new List<string>(_availableTypes);
            if (availableTypes.Count == 0)
            {
                availableTypes.AddRange(new string[] { "غرفة فردية (Single Room)", "غرفة زوجية (Double Room)", "جناح (Suite)" });
            }

            for (int i = 0; i < _session.RoomsCount; i++)
            {
                if (_session.Rooms.Count <= i) _session.Rooms.Add(new BookedRoomSetup());
                var currentRoomSetup = _session.Rooms[i];
                Panel card = Card($"⚙️ إعداد وتسكين الغرفة رقم {i + 1}", mainScroll, yOff, 140);
                
                int yLbl = 42; int yTxt = 78;

                L(card, "نوع الغرفة المطلوب", card.Width - 280, yLbl, 240);
                ComboBox cmbType = new ComboBox { Location = new Point(card.Width - 280, yTxt), Size = new Size(240, 27), DropDownStyle = ComboBoxStyle.DropDownList, Font = GetAppFont(10f), BackColor = Color.White, IntegralHeight = false, DropDownHeight = 110 };
                cmbType.Items.AddRange(availableTypes.ToArray());
                
                cmbType.SelectedItem = string.IsNullOrEmpty(currentRoomSetup.RoomTypeName) ? availableTypes[0] : (availableTypes.Contains(currentRoomSetup.RoomTypeName) ? currentRoomSetup.RoomTypeName : availableTypes[0]);
                card.Controls.Add(cmbType);

                L(card, "رقم الغرفة المتاح شاغر", card.Width - 560, yLbl, 240);
                ComboBox cmbRoomNo = new ComboBox { Location = new Point(card.Width - 560, yTxt), Size = new Size(240, 27), DropDownStyle = ComboBoxStyle.DropDownList, Font = GetAppFont(10f), BackColor = Color.White, IntegralHeight = false, DropDownHeight = 110 };
                card.Controls.Add(cmbRoomNo);

                Label lblNumGuests = new Label { Text = "عدد النزلاء الفعلي", Location = new Point(20, yLbl), Size = new Size(240, 22), ForeColor = Color.Black, Font = GetAppFont(10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.White, RightToLeft = RightToLeft.Yes };
                card.Controls.Add(lblNumGuests);

                NumericUpDown numGuests = new NumericUpDown { Location = new Point(20, yTxt), Size = new Size(240, 27), Minimum = 1, Maximum = 4, Value = currentRoomSetup.Guests.Count == 0 ? 1 : currentRoomSetup.Guests.Count, Font = GetAppFont(10f), BackColor = Color.White };
                card.Controls.Add(numGuests);

                ComboBox tc = cmbRoomNo; ComboBox tt = cmbType;
                Action updateRoomsList = () => {
                    tc.Items.Clear(); 
                    string selectedType = tt.SelectedItem?.ToString() ?? "غرفة فردية (Single Room)";
                    if (_dtAvailableRooms != null)
                    {
                        var rows = _dtAvailableRooms.Select("RoomType = '" + selectedType.Replace("'", "''") + "'");
                        foreach (var r in rows)
                        {
                            tc.Items.Add(r["RoomNumber"].ToString());
                        }
                    }
                    if (tc.Items.Count > 0) tc.SelectedIndex = 0;
                };

                int idx = i;
                Action saveCurrentCardState = () => {
                    var rSetup = _session.Rooms[idx];
                    rSetup.RoomTypeName = cmbType.SelectedItem?.ToString() ?? "غرفة فردية (Single Room)";
                    if (cmbRoomNo.SelectedItem != null) { 
                        rSetup.RoomNumber = int.Parse(cmbRoomNo.SelectedItem.ToString()); 
                        if (_dtAvailableRooms != null)
                        {
                            var rows = _dtAvailableRooms.Select("RoomNumber = " + rSetup.RoomNumber);
                            if (rows.Length > 0)
                            {
                                rSetup.PricePerNight = Convert.ToDouble(rows[0]["PricePerNight"]);
                            }
                            else
                            {
                                rSetup.PricePerNight = 100;
                            }
                        }
                        else
                        {
                            rSetup.PricePerNight = 100;
                        }
                    }
                    else
                    {
                        rSetup.RoomNumber = 0;
                    }
                    int desiredGuests = (int)numGuests.Value;
                    while (rSetup.Guests.Count < desiredGuests) rSetup.Guests.Add(new Guest());
                    while (rSetup.Guests.Count > desiredGuests) rSetup.Guests.RemoveAt(rSetup.Guests.Count - 1);

                    if (idx == 0 && _prefilledPrimaryGuest != null && rSetup.Guests.Count > 0)
                    {
                        rSetup.Guests[0] = _prefilledPrimaryGuest;
                    }
                };

                Action updateGuestRange = () => {
                    string selectedType = cmbType.SelectedItem?.ToString() ?? "غرفة فردية (Single Room)";
                    if (selectedType.Contains("فردية") || selectedType.Contains("Single"))
                    {
                        numGuests.Minimum = 1;
                        numGuests.Maximum = 1;
                        numGuests.Value = 1;
                        numGuests.Visible = false;
                        numGuests.Enabled = false;
                        lblNumGuests.Visible = false;
                    }
                    else if (selectedType.Contains("زوجية") || selectedType.Contains("Double"))
                    {
                        numGuests.Minimum = 1;
                        numGuests.Maximum = 2;
                        if (numGuests.Value > 2) numGuests.Value = 2;
                        numGuests.Visible = true;
                        numGuests.Enabled = true;
                        lblNumGuests.Visible = true;
                    }
                    else
                    {
                        numGuests.Minimum = 1;
                        numGuests.Maximum = 4;
                        if (numGuests.Value > 4) numGuests.Value = 4;
                        numGuests.Visible = true;
                        numGuests.Enabled = true;
                        lblNumGuests.Visible = true;
                    }
                };

                cmbType.SelectedIndexChanged += (s, e) => {
                    updateRoomsList();
                    updateGuestRange();
                    saveCurrentCardState();
                };

                cmbRoomNo.SelectedIndexChanged += (s, e) => {
                    saveCurrentCardState();
                };

                numGuests.ValueChanged += (s, e) => {
                    saveCurrentCardState();
                };

                updateRoomsList();
                updateGuestRange();
                if (currentRoomSetup.RoomNumber > 0 && cmbRoomNo.Items.Contains(currentRoomSetup.RoomNumber.ToString())) 
                {
                    cmbRoomNo.SelectedItem = currentRoomSetup.RoomNumber.ToString();
                }
                saveCurrentCardState();

                yOff += card.Height + 15;
            }
            mainScroll.AutoScrollMinSize = new Size(0, yOff);
        }

        private void BuildStep3()
        {
            Panel parent = _panels[3]; parent.Controls.Clear(); Panel mainScroll = CreateScrollPanel(parent); int yOff = 10;
            for (int i = 0; i < _session.Rooms.Count; i++)
            {
                var rSetup = _session.Rooms[i]; int cardHeight = 65 + (rSetup.Guests.Count * 90);
                Panel card = Card($"👤 حقول البيانات الشخصية لغرفة رقم {rSetup.RoomNumber} ({rSetup.RoomTypeName})", mainScroll, yOff, cardHeight);
                int guestY = 55;
                
                for (int j = 0; j < rSetup.Guests.Count; j++)
                {
                    var guest = rSetup.Guests[j]; 
                    int rIdx = i, gIdx = j;

                    Label lblRole = new Label { Text = (i == 0 && j == 0) ? "الحاجز الرئيسي" : (j == 0 ? "النزيل الرئيسي" : $"المرافق {j + 1}"), Location = new Point(card.Width - 140, guestY + 25), Size = new Size(120, 20), Font = GetAppFont(11.5f, FontStyle.Bold), ForeColor = Color.Black, TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.White, RightToLeft = RightToLeft.Yes };
                    card.Controls.Add(lblRole);

                    if (i == 0 && j == 0)
                    {
                        TextBox txtFirstName = new TextBox { Name = $"txtFirstName_r{rIdx}_g{gIdx}", Location = new Point(card.Width - 255, guestY + 25), Size = new Size(95, 27), Text = guest.FirstName, Font = GetAppFont(10f), BackColor = Color.White };
                        TextBox txtFatherName = new TextBox { Name = $"txtFatherName_r{rIdx}_g{gIdx}", Location = new Point(card.Width - 360, guestY + 25), Size = new Size(95, 27), Text = guest.FatherName, Font = GetAppFont(10f), BackColor = Color.White };
                        TextBox txtLastName = new TextBox { Name = $"txtLastName_r{rIdx}_g{gIdx}", Location = new Point(card.Width - 465, guestY + 25), Size = new Size(95, 27), Text = guest.LastName, Font = GetAppFont(10f), BackColor = Color.White };

                        L(card, "الاسم الأول", card.Width - 255, guestY, 95);
                        L(card, "اسم الأب", card.Width - 360, guestY, 95);
                        L(card, "اللقب", card.Width - 465, guestY, 95);

                        card.Controls.AddRange(new Control[] { txtFirstName, txtFatherName, txtLastName });

                        txtFirstName.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].FirstName = txtFirstName.Text.Trim(); };
                        txtFatherName.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].FatherName = txtFatherName.Text.Trim(); };
                        txtLastName.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].LastName = txtLastName.Text.Trim(); };

                        txtFirstName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
                        txtFatherName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
                        txtLastName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;

                        int phoneWidth = 120;
                        int phoneX = card.Width - 465 - 15 - phoneWidth;

                        int genderWidth = 85;
                        int genderX = phoneX - 15 - genderWidth;

                        int docWidth = 130;
                        int docX = genderX - 15 - docWidth;

                        L(card, "رقم الهاتف", phoneX, guestY, phoneWidth);
                        TextBox txtPhone = new TextBox { Name = $"txtPhone_r{rIdx}_g{gIdx}", Location = new Point(phoneX, guestY + 25), Size = new Size(phoneWidth, 27), Text = guest.PhoneNumber, Font = GetAppFont(10f), BackColor = Color.White }; 
                        card.Controls.Add(txtPhone); 
                        txtPhone.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].PhoneNumber = txtPhone.Text.Trim(); };
                        txtPhone.KeyPress += InputValidator.AllowOnlyDigits;

                        L(card, "الجنس", genderX, guestY, genderWidth);
                        ComboBox cmbGender = new ComboBox { Name = $"cmbGender_r{rIdx}_g{gIdx}", Location = new Point(genderX, guestY + 25), Size = new Size(genderWidth, 27), DropDownStyle = ComboBoxStyle.DropDownList, Font = GetAppFont(10f), BackColor = Color.White }; 
                        cmbGender.Items.AddRange(new string[] { "ذكر", "أنثى" }); cmbGender.SelectedItem = string.IsNullOrEmpty(guest.Gender) ? "ذكر" : guest.Gender;
                        card.Controls.Add(cmbGender); 
                        cmbGender.SelectedIndexChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].Gender = cmbGender.SelectedItem?.ToString() ?? "ذكر"; };
                        _session.Rooms[rIdx].Guests[gIdx].Gender = cmbGender.SelectedItem?.ToString() ?? "ذكر";

                        L(card, "رقم الجواز", docX, guestY, docWidth);
                        TextBox txtDoc = new TextBox { Name = $"txtDoc_r{rIdx}_g{gIdx}", Location = new Point(docX, guestY + 25), Size = new Size(docWidth, 27), Text = guest.DocNumber, Font = GetAppFont(10f), BackColor = Color.White }; 
                        card.Controls.Add(txtDoc); 
                        txtDoc.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].DocNumber = txtDoc.Text.Trim(); };
                        InputValidator.SetupPassportTextBox(txtDoc);
                    }
                    else
                    {
                        TextBox txtFirstName = new TextBox { Name = $"txtFirstName_r{rIdx}_g{gIdx}", Location = new Point(card.Width - 290, guestY + 25), Size = new Size(130, 27), Text = guest.FirstName, Font = GetAppFont(10f), BackColor = Color.White };
                        TextBox txtFatherName = new TextBox { Name = $"txtFatherName_r{rIdx}_g{gIdx}", Location = new Point(card.Width - 435, guestY + 25), Size = new Size(130, 27), Text = guest.FatherName, Font = GetAppFont(10f), BackColor = Color.White };
                        TextBox txtLastName = new TextBox { Name = $"txtLastName_r{rIdx}_g{gIdx}", Location = new Point(card.Width - 580, guestY + 25), Size = new Size(130, 27), Text = guest.LastName, Font = GetAppFont(10f), BackColor = Color.White };

                        L(card, "الاسم الأول", card.Width - 290, guestY, 130);
                        L(card, "اسم الأب", card.Width - 435, guestY, 130);
                        L(card, "اللقب", card.Width - 580, guestY, 130);

                        card.Controls.AddRange(new Control[] { txtFirstName, txtFatherName, txtLastName });

                        txtFirstName.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].FirstName = txtFirstName.Text.Trim(); };
                        txtFatherName.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].FatherName = txtFatherName.Text.Trim(); };
                        txtLastName.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].LastName = txtLastName.Text.Trim(); };

                        txtFirstName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
                        txtFatherName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;
                        txtLastName.KeyPress += InputValidator.AllowOnlyLettersAndSpaces;

                        int genderWidth = 100;
                        int genderX = card.Width - 580 - 15 - genderWidth;

                        int docWidth = 140;
                        int docX = genderX - 15 - docWidth;

                        L(card, "الجنس", genderX, guestY, genderWidth);
                        ComboBox cmbGender = new ComboBox { Name = $"cmbGender_r{rIdx}_g{gIdx}", Location = new Point(genderX, guestY + 25), Size = new Size(genderWidth, 27), DropDownStyle = ComboBoxStyle.DropDownList, Font = GetAppFont(10f), BackColor = Color.White }; 
                        cmbGender.Items.AddRange(new string[] { "ذكر", "أنثى" }); cmbGender.SelectedItem = string.IsNullOrEmpty(guest.Gender) ? "ذكر" : guest.Gender;
                        card.Controls.Add(cmbGender); 
                        cmbGender.SelectedIndexChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].Gender = cmbGender.SelectedItem?.ToString() ?? "ذكر"; };
                        _session.Rooms[rIdx].Guests[gIdx].Gender = cmbGender.SelectedItem?.ToString() ?? "ذكر";

                        L(card, "رقم الجواز", docX, guestY, docWidth);
                        TextBox txtDoc = new TextBox { Name = $"txtDoc_r{rIdx}_g{gIdx}", Location = new Point(docX, guestY + 25), Size = new Size(docWidth, 27), Text = guest.DocNumber, Font = GetAppFont(10f), BackColor = Color.White }; 
                        card.Controls.Add(txtDoc); 
                        txtDoc.TextChanged += (s, ev) => { _session.Rooms[rIdx].Guests[gIdx].DocNumber = txtDoc.Text.Trim(); };
                        InputValidator.SetupPassportTextBox(txtDoc);
                    }
                    guestY += 85;
                }
                yOff += cardHeight + 15;
            }
            mainScroll.AutoScrollMinSize = new Size(0, yOff);
        }

        private void BuildStep4()
        {
            Panel parent = _panels[4]; parent.Controls.Clear(); Panel mainScroll = CreateScrollPanel(parent); int yOff = 10; bool anyIssue = false;
            for (int i = 0; i < _session.Rooms.Count; i++)
            {
                var ri = _session.Rooms[i]; int currentIdx = i;
                if (ri.HasMixedGenders)
                {
                    anyIssue = true; Panel card = Card($"⚠️ مراجعة ضوابط وعقد الغرفة رقم {i + 1}", mainScroll, yOff, 200);
                    
                    Label w = new Label { Text = "تنبيه الفندق: يوجد مسجلون من الجنسين داخل الغرفة. يرجى تحديد صلة القرابة القانونية الفندقية للمسجلين", Location = new Point(20, 45), Size = new Size(card.Width - 40, 25), ForeColor = Color.Black, Font = GetAppFont(10f, FontStyle.Bold), TextAlign = ContentAlignment.TopRight, BackColor = Color.White, RightToLeft = RightToLeft.Yes }; 
                    card.Controls.Add(w);
                    
                    int rbMarriedWidth = 400;
                    int rbMarriedX = card.Width - 420;
                    RadioButton rbMarried = Radio("زوجين (طلب وثيقة الزواج)", card, rbMarriedX, 80); rbMarried.Width = rbMarriedWidth;
                    rbMarried.BackColor = Color.White;
                    rbMarried.Font = GetAppFont(10f);
                    rbMarried.RightToLeft = RightToLeft.Yes;
                    
                    int rbMahramWidth = 400;
                    int rbMahramX = 20;
                    RadioButton rbMahram = Radio("محارم (أب وابنته، أخ وأخته... إلخ)", card, rbMahramX, 80); rbMahram.Width = rbMahramWidth;
                    rbMahram.BackColor = Color.White;
                    rbMahram.Font = GetAppFont(10f);
                    rbMahram.RightToLeft = RightToLeft.Yes;
                    
                    int lblDocTitleWidth = 350;
                    int lblDocTitleX = card.Width - 20 - lblDocTitleWidth;
                    Label lblDocTitle = new Label { Text = "رقم وثيقة عقد الزواج الرسمية المعتمدة للفندق  *", Location = new Point(lblDocTitleX, 130), Size = new Size(lblDocTitleWidth, 25), Font = GetAppFont(10f, FontStyle.Bold), ForeColor = Color.Black, TextAlign = ContentAlignment.TopRight, Visible = false, BackColor = Color.White, RightToLeft = RightToLeft.Yes };
                    
                    int txtMarriageDocWidth = 300;
                    int txtMarriageDocX = lblDocTitleX - 20 - txtMarriageDocWidth;
                    TextBox txtMarriageDoc = new TextBox { Name = $"txtMarriageDoc_r{currentIdx}", Location = new Point(txtMarriageDocX, 125), Size = new Size(txtMarriageDocWidth, 27), MaxLength = 30, Visible = false, Text = ri.MarriageDocNumber, Font = GetAppFont(10f), BackColor = Color.White };
                    InputValidator.SetupPassportTextBox(txtMarriageDoc);
                    
                    card.Controls.Add(lblDocTitle); card.Controls.Add(txtMarriageDoc);
                    
                    rbMarried.Checked = (ri.Relation == RoomRelation.Married); rbMahram.Checked = (ri.Relation == RoomRelation.Mahram);

                    Action toggleDocRow = () => { 
                        bool show = rbMarried.Checked; 
                        lblDocTitle.Visible = show; 
                        txtMarriageDoc.Visible = show; 
                    };
                    rbMarried.CheckedChanged += (s, e) => { 
                        if (rbMarried.Checked) { 
                            _session.Rooms[currentIdx].Relation = RoomRelation.Married; 
                            toggleDocRow(); 
                        } 
                    };
                    rbMahram.CheckedChanged += (s, e) => { 
                        if (rbMahram.Checked) { 
                            _session.Rooms[currentIdx].Relation = RoomRelation.Mahram; 
                            _session.Rooms[currentIdx].MarriageDocNumber = string.Empty;
                            txtMarriageDoc.Text = string.Empty;
                            toggleDocRow(); 
                        } 
                    };
                    toggleDocRow();
                    txtMarriageDoc.TextChanged += (s, e) => { _session.Rooms[currentIdx].MarriageDocNumber = txtMarriageDoc.Text.Trim(); };
                    
                    yOff += 220;
                }
                else
                {
                    Panel card = Card($"الغرفة رقم {i + 1} — حالة التوافق والضوابط", mainScroll, yOff, 90); 
                    Label lblOk = new Label { Text = $"✔️ الغرفة {i + 1} ({ri.RoomTypeName}) — لا يوجد تعارض أو اختلاط في شروط النزلاء والمشاركة العامة بالفندق.", Location = new Point(20, 45), Size = new Size(card.Width - 40, 25), ForeColor = Color.Black, Font = GetAppFont(10f, FontStyle.Bold), TextAlign = ContentAlignment.TopRight, BackColor = Color.White };
                    card.Controls.Add(lblOk); 
                    yOff += 110;
                }
            }
            if (!anyIssue) { Label lblAllClean = new Label { Text = "✔️ جميع الغرف المحجوزة متوافقة تماماً مع ضوابط وشروط الإقامة المعتمدة.", Location = new Point(20, yOff + 10), Size = new Size(850, 30), ForeColor = Color.Black, Font = GetAppFont(11.5f, FontStyle.Bold), TextAlign = ContentAlignment.TopRight }; mainScroll.Controls.Add(lblAllClean); yOff += 50; }
            mainScroll.AutoScrollMinSize = new Size(0, yOff);
        }

        private void BuildStep5()
        {
            Action refreshTotal = null;
            Panel parent = _panels[5]; parent.Controls.Clear(); Panel mainScroll = CreateScrollPanel(parent); int yOff = 10;
            Panel c1 = Card("تفاصيل الإقامة المحجوزة والمواعيد", mainScroll, yOff, 85);
            
            Label lblDates = new Label { Text = $"تاريخ الوصول: {_session.CheckIn:yyyy-MM-dd}      تاريخ المغادرة: {_session.CheckOut:yyyy-MM-dd}      إجمالي عدد الليالي: {_session.Nights} ليلة كاملة", Location = new Point(20, 45), Size = new Size(c1.Width - 40, 25), Font = GetAppFont(10f, FontStyle.Bold), ForeColor = Color.Black, TextAlign = ContentAlignment.TopRight, BackColor = Color.White };
            c1.Controls.Add(lblDates); yOff += 105;

            for (int i = 0; i < _session.Rooms.Count; i++)
            {
                var ri = _session.Rooms[i]; 
                Panel cRoom = Card($"🏨 الغرفة {i + 1}  —  رقم {ri.RoomNumber} ({ri.RoomTypeName})", mainScroll, yOff, 55 + (ri.Guests.Count * 30) + 40);
                int gY = 45; 
                ri.Guests.ForEach(g => {
                    string phoneText = string.IsNullOrEmpty(g.PhoneNumber) ? "" : $"  |  هاتف  {g.PhoneNumber}";
                    Label lblG = new Label { Text = $"• {g.FullName}{phoneText}  |  الجنس  {g.Gender}  |  جواز  {g.DocNumber}", Location = new Point(20, gY), Size = new Size(cRoom.Width - 40, 25), ForeColor = Color.Black, Font = GetAppFont(10f), TextAlign = ContentAlignment.TopRight, BackColor = Color.White }; 
                    cRoom.Controls.Add(lblG); gY += 30;
                });
                
                Panel sep = new Panel { Size = new Size(cRoom.Width - 40, 1), BackColor = CBr, Location = new Point(20, gY) };
                cRoom.Controls.Add(sep); gY += 10;

                Label lblCost = new Label { Text = $"الحساب  {ri.PricePerNight} د.ل × {_session.Nights} ليلة = {ri.PricePerNight * _session.Nights} د.ل", Location = new Point(20, gY), Size = new Size(cRoom.Width - 40, 25), ForeColor = Color.Black, Font = GetAppFont(10f, FontStyle.Bold), TextAlign = ContentAlignment.TopRight, BackColor = Color.White };
                cRoom.Controls.Add(lblCost); 
                
                yOff += cRoom.Height + 20;
            }

            List<MealPlanItem> mealPlans = new List<MealPlanItem>();
            if (_dtPackages != null && _dtPackages.Rows.Count > 0)
            {
                foreach (System.Data.DataRow row in _dtPackages.Rows)
                {
                    string name = row["PackageName"].ToString();
                    decimal price = Convert.ToDecimal(row["BasePrice"]);
                    string desc = row.Table.Columns.Contains("Description") && row["Description"] != DBNull.Value 
                        ? row["Description"].ToString() 
                        : name;
                    mealPlans.Add(new MealPlanItem(name, desc, price));
                }
            }
            else
            {
                decimal bbPrice = 20.00m;
                decimal hbPrice = 45.00m;
                decimal fbPrice = 70.00m;
                mealPlans.Add(new MealPlanItem("[إقامة فقط - Room Only]", "[إقامة فقط - Room Only]", 0.00m));
                mealPlans.Add(new MealPlanItem("[فطور فقط - Bed & Breakfast]", "[فطور فقط - Bed & Breakfast]", bbPrice));
                mealPlans.Add(new MealPlanItem("[نصف إقامة - Half Board]", "[نصف إقامة - Half Board]", hbPrice));
                mealPlans.Add(new MealPlanItem("[إقامة كاملة - Full Board]", "[إقامة كاملة - Full Board]", fbPrice));
            }

            Panel cSvc = Card("قائمة اختيار باقات الإقامة والخدمات التفاعلية المتوفرة بالفندق", mainScroll, yOff, 240);
            
            Label lblMealPlan = new Label {
                Text = "باقة الطعام المعتمدة للإقامة",
                Location = new Point(cSvc.Width - 340, 40),
                Size = new Size(320, 22),
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.TopRight,
                BackColor = Color.White
            };
            cSvc.Controls.Add(lblMealPlan);

            ComboBox cmbMealPlans = new ComboBox {
                Location = new Point(cSvc.Width - 340, 70),
                Size = new Size(320, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = GetAppFont(10f),
                BackColor = Color.White,
                IntegralHeight = false,
                DropDownHeight = 110
            };
            cmbMealPlans.Items.AddRange(mealPlans.ToArray());
            
            int defaultMealIdx = 0;
            if (string.IsNullOrEmpty(_session.SelectedMealPlan) || _session.SelectedMealPlan == "[إقامة بدون خدمات - Room Only]")
            {
                _session.SelectedMealPlan = "[إقامة فقط - Room Only]";
            }
            if (!string.IsNullOrEmpty(_session.SelectedMealPlan))
            {
                for (int m = 0; m < mealPlans.Count; m++)
                {
                    if (mealPlans[m].Name == _session.SelectedMealPlan)
                    {
                        defaultMealIdx = m;
                        break;
                    }
                }
            }
            cmbMealPlans.SelectedIndex = defaultMealIdx;
            cSvc.Controls.Add(cmbMealPlans);

            Label lblExtraServices = new Label {
                Text = "الخدمات الترفيهية الإضافية (اختيار متعدد)",
                Location = new Point(20, 40),
                Size = new Size(cSvc.Width - 380, 22),
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.TopRight,
                BackColor = Color.White
            };
            cSvc.Controls.Add(lblExtraServices);

            List<CheckBox> chkServices = new List<CheckBox>();
            int svcY = 70;
            if (_dtServices != null)
            {
                foreach (System.Data.DataRow row in _dtServices.Rows)
                {
                    // Use ServiceName as the key (string) - works with or without ServiceID column
                    string svcName  = row["ServiceName"].ToString();
                    decimal svcPrice = Convert.ToDecimal(row["Price"]);

                    CheckBox chk = new CheckBox
                    {
                        Text     = $"{svcName} — ({svcPrice:N2} د.ل)",
                        Location = new Point(20, svcY),
                        Size     = new Size(cSvc.Width - 380, 30),
                        Tag      = new KeyValuePair<string, decimal>(svcName, svcPrice),
                        Font     = GetAppFont(10f),
                        ForeColor = Color.Black,
                        BackColor = Color.White,
                        Checked  = _session.SelectedServices.ContainsKey(svcName) && _session.SelectedServices[svcName],
                        RightToLeft = RightToLeft.Yes
                    };

                    chk.CheckedChanged += (s, e) => {
                        var kvp = (KeyValuePair<string, decimal>)chk.Tag;
                        _session.SelectedServices[kvp.Key] = chk.Checked;
                        if (refreshTotal != null) refreshTotal();
                    };

                    cSvc.Controls.Add(chk);
                    chkServices.Add(chk);
                    svcY += 35;
                }
            }

            Label lblTotal = new Label { Location = new Point(20, yOff + cSvc.Height + 15), Size = new Size(parent.Width - 60, 35), Font = GetAppFont(12f, FontStyle.Bold), ForeColor = CTeal, TextAlign = ContentAlignment.TopRight, BackColor = Color.White };

            refreshTotal = () => {
                decimal total = _session.RoomsCost;
                
                int selectedMealIdx = cmbMealPlans.SelectedIndex;
                if (selectedMealIdx >= 0 && selectedMealIdx < mealPlans.Count)
                {
                    var mealItem = mealPlans[selectedMealIdx];
                    _session.SelectedMealPlan = mealItem.Name;
                    _session.MealPlanPricePerPersonPerNight = mealItem.Price;
                    total += mealItem.Price * _session.TotalGuests * _session.Nights;
                }
                
                foreach (var chk in chkServices)
                {
                    if (chk.Checked)
                    {
                        var kvp = (KeyValuePair<string, decimal>)chk.Tag;
                        total += kvp.Value;
                    }
                }
                
                _session.TotalAmount = total;
                lblTotal.Text = $"إجمالي المبلغ المطلوب للدفع: {total:N2} د.ل";
            };

            cmbMealPlans.SelectedIndexChanged += (s, e) => refreshTotal();
            
            refreshTotal();
            
            mainScroll.Controls.Add(lblTotal);
            yOff += cSvc.Height + 70; 
            mainScroll.AutoScrollMinSize = new Size(0, yOff);
        }

        private async void Confirm()
        {
            btnNext.Enabled = false;
            try
            {
                var selectedServiceNames = new List<string>();
                selectedServiceNames.Add($"باقة وجبات الطعام: {_session.SelectedMealPlan} ({_session.MealPlanPricePerPersonPerNight:N2} د.ل)");
                
                await Task.Run(() =>
                {
                    var servicePrices = new Dictionary<string, decimal>();
                    try
                    {
                        DataTable dt = DatabaseHelper.ExecuteQuery("SELECT ServiceName, Price FROM Services");
                        foreach (DataRow row in dt.Rows)
                        {
                            string sName = row["ServiceName"].ToString();
                            decimal sPrice = Convert.ToDecimal(row["Price"]);
                            servicePrices[sName] = sPrice;
                        }
                    }
                    catch { }

                    foreach (var kvp in _session.SelectedServices)
                    {
                        if (kvp.Value)
                        {
                            decimal price = servicePrices.ContainsKey(kvp.Key) ? servicePrices[kvp.Key] : 0.00m;
                            selectedServiceNames.Add($"خدمة إضافية: {kvp.Key} ({price:N2} د.ل)");
                        }
                    }

                    foreach (var bookedRoom in _session.Rooms)
                    {
                        try
                        {
                            DatabaseHelper.ExecuteNonQuery(
                                "UPDATE Rooms SET Status = 'Occupied' WHERE RoomNumber = @room",
                                new Dictionary<string, object> { { "@room", bookedRoom.RoomNumber } }
                            );
                        }
                        catch { }
                    }
                });

                string bookingRef = BookingHistory.NextRef();
                var result = new BookingResult { 
                    BookingRef = bookingRef, 
                    CheckIn = _session.CheckIn, 
                    CheckOut = _session.CheckOut, 
                    TotalAmount = _session.TotalAmount, 
                    CreatedAt = DateTime.Now, 
                    Rooms = _session.Rooms.ToList(), 
                    SelectedServiceNames = selectedServiceNames, 
                    Status = "حجز مؤكد",
                    MealPlan = _session.SelectedMealPlan,
                    SelectedServices = string.Join(",", selectedServiceNames),
                    CreatedByPassportNumber = UserSession.PassportNumber
                };

                await Task.Run(() => BookingHistory.Add(result));

                BuildStep6(bookingRef, result); 
                ShowStep(6);
            }
            catch (Exception ex) { MessageBox.Show($"حدث خطأ أثناء إتمام الحجز\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnNext.Enabled = true; }
        }

        private void BuildStep6(string bookingRef, BookingResult result)
        {
            Panel p = _panels[6]; p.Controls.Clear(); Panel inner = new Panel { Size = new Size(600, 490), BackColor = Color.Transparent }; p.Controls.Add(inner);
            inner.Paint += (s, e) => {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, inner.Width, inner.Height), Color.White, 20);
            };

            Action centerInner = () => { inner.Location = new Point((p.Width - inner.Width) / 2, (p.Height - inner.Height) / 2); };
            p.Resize += (s, e) => centerInner(); centerInner();

            Label lblOk = new Label { Text = "✔️", Font = GetAppFont(48f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129), Size = new Size(560, 120), TextAlign = ContentAlignment.MiddleLeft, Location = new Point(20, 25), BackColor = Color.White, RightToLeft = RightToLeft.Yes, Padding = new Padding(20, 0, 0, 0) };
            Label lblTitle = new Label { Text = "تم تسجيل وإتمام الحجز الفندقي بنجاح وصحة", Font = GetAppFont(16f, FontStyle.Bold), ForeColor = Color.Black, Size = new Size(560, 50), TextAlign = ContentAlignment.MiddleLeft, Location = new Point(20, 145), BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            Label lblRef = new Label { Text = bookingRef, Font = GetAppFont(22f, FontStyle.Bold), ForeColor = CTeal, Size = new Size(560, 55), TextAlign = ContentAlignment.MiddleLeft, Location = new Point(20, 205), BackColor = Color.White, RightToLeft = RightToLeft.Yes };
            string desc = $"{result.Rooms.Count} غرفة محجوزة مخصصة  |  {result.Rooms.Sum(r=>r.Guests.Count)} نزلاء مسجلين  |  {result.Nights} ليلة\nالإجمالي المالي المعتمد: {result.TotalAmount:N2} د.ل";
            Label lblDesc = new Label { Text = desc, Font = GetAppFont(11f), ForeColor = Color.FromArgb(75, 85, 99), Size = new Size(560, 95), TextAlign = ContentAlignment.MiddleLeft, Location = new Point(20, 270), BackColor = Color.White, RightToLeft = RightToLeft.Yes };

            Button btnInvoice = new Button { Text = "🧾 عرض وطباعة الفاتورة", Size = new Size(210, 48), Location = new Point(320, 405), BackColor = UITheme.TableHeaderBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = GetAppFont(10.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnInvoice.FlatAppearance.BorderSize = 0;
            btnInvoice.Click += (s, e) => { using (var viewer = new FrmInvoiceViewer(bookingRef)) { viewer.ShowDialog(); } };

            Button btnNew = new Button { Text = "إغلاق الشاشة  🚪", Size = new Size(200, 48), Location = new Point(80, 405), BackColor = CTeal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = GetAppFont(11f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnNew.FlatAppearance.BorderSize = 0; btnNew.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
            
            inner.Controls.AddRange(new Control[] { lblOk, lblTitle, lblRef, lblDesc, btnInvoice, btnNew });
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (_currentStep == 1) { ShowStep(2); }
            else if (_currentStep == 2) {
                this.Focus();
                var selectedRooms = _session.Rooms.Take(_session.RoomsCount).Select(r => r.RoomNumber).ToList();
                if (selectedRooms.Any(r => r == 0)) {
                    ShowError("الرجاء تحديد غرف صالحة وشاغرة لجميع الخيارات.");
                    return;
                }
                if (selectedRooms.Distinct().Count() < selectedRooms.Count) {
                    ShowError("الرجاء عدم تكرار اختيار نفس رقم الغرفة في أكثر من إعداد.");
                    return;
                }
                ShowStep(3);
            }
            else if (_currentStep == 3) {
                this.Focus();
                for (int i = 0; i < _session.Rooms.Count; i++) {
                    var r = _session.Rooms[i];
                    for (int j = 0; j < r.Guests.Count; j++) {
                        var g = r.Guests[j];
                        if (string.IsNullOrWhiteSpace(g.FirstName)) {
                            Control txt = panel3.Controls.Find($"txtFirstName_r{i}_g{j}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(txt, $"الاسم الأول للنزيل {j + 1} في الغرفة {r.RoomNumber}");
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(g.FatherName)) {
                            Control txt = panel3.Controls.Find($"txtFatherName_r{i}_g{j}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(txt, $"اسم الأب للنزيل {j + 1} في الغرفة {r.RoomNumber}");
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(g.LastName)) {
                            Control txt = panel3.Controls.Find($"txtLastName_r{i}_g{j}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(txt, $"اللقب للنزيل {j + 1} في الغرفة {r.RoomNumber}");
                            return;
                        }
                        if (i == 0 && j == 0 && string.IsNullOrWhiteSpace(g.PhoneNumber)) {
                            Control txt = panel3.Controls.Find($"txtPhone_r{i}_g{j}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(txt, "رقم الهاتف للحاجز الرئيسي");
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(g.Gender)) {
                            Control cmb = panel3.Controls.Find($"cmbGender_r{i}_g{j}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(cmb, $"الجنس للنزيل {j + 1} في الغرفة {r.RoomNumber}");
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(g.DocNumber)) {
                            Control txt = panel3.Controls.Find($"txtDoc_r{i}_g{j}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(txt, $"رقم جواز السفر للنزيل {j + 1} في الغرفة {r.RoomNumber}");
                            return;
                        }
                    }
                }
                ShowStep(4);
            }
            else if (_currentStep == 4) {
                this.Focus();
                for (int i = 0; i < _session.Rooms.Count; i++) {
                    var r = _session.Rooms[i];
                    if (r.HasMixedGenders) {
                        if (r.Relation == RoomRelation.None) {
                            System.Media.SystemSounds.Beep.Play();
                            ShowError($"لا يمكن إكمال الحجز — الغرفة رقم {i + 1} تحتوي على نزلاء من الجنسين بدون تحديد صلة قرابة محارم أو زواج.");
                            return;
                        }
                        if (r.Relation == RoomRelation.Married && string.IsNullOrWhiteSpace(r.MarriageDocNumber)) {
                            Control txt = panel4.Controls.Find($"txtMarriageDoc_r{i}", true).FirstOrDefault();
                            InputValidator.PlayBeepAndShowWarning(txt, $"رقم وثيقة عقد الزواج للغرفة رقم {i + 1}");
                            return;
                        }
                    }
                }
                ShowStep(5);
            }
            else if (_currentStep == 5) { Confirm(); }
            else if (_currentStep == 6) { this.DialogResult = DialogResult.OK; this.Close(); }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            ShowStep(_currentStep - 1);
        }

        private void ShowError(string msg) => MessageBox.Show(msg, "تحقق من مطابقة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private Panel CreateScrollPanel(Panel parent) { Panel sp = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = CBg }; parent.Controls.Add(sp); return sp; }
        
        private Panel Card(string title, Panel container, int top, int height) {
            Panel card = new Panel { Location = new Point(15, top), Size = new Size(container.Width - 45, height), BackColor = Color.Transparent, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, RightToLeft = RightToLeft.Yes };
            card.Paint += (s, e) => {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, card.Width, card.Height), Color.White, 16);
            };
            Label lblTitle = new Label { Text = title, Location = new Point(20, 15), Size = new Size(card.Width - 40, 25), Font = GetAppFont(12f, FontStyle.Bold), ForeColor = Color.Black, TextAlign = ContentAlignment.TopRight, BackColor = Color.White, RightToLeft = RightToLeft.No };
            card.Controls.Add(lblTitle);
            container.Controls.Add(card); return card;
        }
 
        private RadioButton Radio(string text, Panel p, int x, int y) { RadioButton rb = new RadioButton { Text = text, Location = new Point(x, y), Size = new Size(300, 25), ForeColor = Color.Black, Font = GetAppFont(10f), BackColor = Color.White, RightToLeft = RightToLeft.Yes, TextAlign = ContentAlignment.MiddleRight }; p.Controls.Add(rb); return rb; }
    }

    public class MealPlanItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public MealPlanItem(string name, string desc, decimal price)
        {
            Name = name;
            Description = desc;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Name} — ({Price:N2} د.ل)";
        }
    }
}
