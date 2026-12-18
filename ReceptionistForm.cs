using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class ReceptionistForm : Form
    {
        // Styling tokens
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CCardBg = UITheme.CardBg;
        private static readonly Color CBorder = UITheme.CardBorder;
        private static readonly Color CPrimary = UITheme.PrimaryTeal;
        private static readonly Color CSuccess = UITheme.Success;
        private static readonly Color CWarning = UITheme.Warning;
        private static readonly Color CDanger = UITheme.Danger;
        private static readonly Color CInfo = UITheme.Info;

        private readonly HotelManager _manager = new HotelManager();

        public ReceptionistForm()
        {
            InitializeComponent();
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(sidebarPanel);
            UITheme.EnableDoubleBuffer(pnlTopHeader);
            UITheme.EnableDoubleBuffer(panelMain);
            sidebarPanel.BackColor = UITheme.SidebarBg;
            LoadLogoImage();
            SetupDashboardUI();
            ApplyCairoFonts(this);
            UITheme.ApplyFont(this);

            // Set dynamic welcome text with shift calculation
            UpdateWelcomeText();

            // Load live KPI counts immediately
            this.Load += async (s, e) => {
                await LoadLiveKPIsAsync();
            };

            // Start timer to refresh KPIs and shift text every 20 seconds
            tmrKpis = new Timer { Interval = 20000 };
            tmrKpis.Tick += async (s, e) =>
            {
                if (!this.Visible || this.IsDisposed) return;
                await LoadLiveKPIsAsync();
                UpdateWelcomeText();
            };
            tmrKpis.Start();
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
                if (c.HasChildren)
                {
                    ApplyCairoFonts(c);
                }
            }
        }

        private void LoadLogoImage()
        {
            try
            {
                string logoPath = System.IO.Path.Combine(Application.StartupPath, "logo.png");
                if (!System.IO.File.Exists(logoPath))
                {
                    logoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\logo.png");
                }
                if (System.IO.File.Exists(logoPath))
                {
                    _logoImage = Image.FromFile(logoPath);
                }
            }
            catch { }
        }

        private void SetupDashboardUI()
        {
            // --- TOP LOGO SECTION OF SIDEBAR ---
            Panel logoContainer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };

            PictureBox picLogo = new PictureBox
            {
                Size = new Size(84, 84),
                Location = new Point(88, 10), // Centered: (260 - 84) / 2 = 88
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            picLogo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillEllipse(brush, 0, 0, picLogo.Width - 1, picLogo.Height - 1);
                }

                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, picLogo.Width - 1, picLogo.Height - 1);
                    e.Graphics.SetClip(path);
                    
                    if (_logoImage != null)
                    {
                        int p = 12;
                        e.Graphics.DrawImage(_logoImage, new Rectangle(p, p, picLogo.Width - (p * 2), picLogo.Height - (p * 2)));
                    }
                    else
                    {
                        using (var f = new Font("Segoe UI Emoji", 32f))
                        {
                            e.Graphics.DrawString("🏨", f, Brushes.Black, new PointF(22, 22));
                        }
                    }
                    e.Graphics.ResetClip();
                }
            };
            logoContainer.Controls.Add(picLogo);

            Label lblRoleGreeting = new Label
            {
                Text = $"{UserSession.FullName}\n(استقبال الفندق  🔑)",
                Location = new Point(10, 100),
                Size = new Size(240, 45),
                Font = GetAppFont(9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            logoContainer.Controls.Add(lblRoleGreeting);
            sidebarPanel.Controls.Add(logoContainer);

            // --- NAVIGATION SIDEBAR BUTTONS ---
            Panel navContainer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 350,
                BackColor = Color.Transparent
            };
            sidebarPanel.Controls.Add(navContainer);

            // Add navigation buttons in reverse order for DockStyle.Top
            AddSidebarButton(navContainer, "🔧  طلبات الصيانة", ShowMaintenanceScreen);
            AddSidebarButton(navContainer, "🛏️  حالة الغرف", ShowRoomStatusScreen);
            AddSidebarButton(navContainer, "🧾  الفواتير والدفع", ShowBillingScreen);
            AddSidebarButton(navContainer, "👥  إدارة النزلاء", ShowGuestsScreen);
            AddSidebarButton(navContainer, "📅  إدارة الحجوزات", ShowBookingsScreen);

            // --- LOGOUT BUTTON AT SIDEBAR BOTTOM ---
            Panel logoutPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 10, 20, 10)
            };
            
            Button btnLogout = new Button
            {
                Text = "تسجيل خروج  🚪",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = GetAppFont(11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.BorderColor = Color.White;
            btnLogout.Click += (s, e) =>
            {
                var res = MessageBox.Show("هل أنت متأكد من رغبتك في تسجيل الخروج والرجوع لشاشة الدخول؟", "تسجيل خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                if (res == DialogResult.Yes)
                {
                    this.Close();
                }
            };
            logoutPanel.Controls.Add(btnLogout);
            sidebarPanel.Controls.Add(logoutPanel);

            // Bring navigation container to front to lay out top-to-bottom
            navContainer.BringToFront();

            // --- TOP HEADER AREA CONTENT ---
            // 1. Welcome Label Panel (Top)
            Panel pnlWelcome = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.Transparent
            };
            pnlTopHeader.Controls.Add(pnlWelcome);

            lblWelcome = new Label
            {
                Text = "مرحباً بك: غير محدد | الوردية الحالية: صباحية",
                Dock = DockStyle.Fill,
                Font = GetAppFont(11.5f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No // prevent swap bug
            };
            pnlWelcome.Controls.Add(lblWelcome);

            // 2. Operational KPI Cards Panel (Bottom of Header)
            TableLayoutPanel pnlKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 8, 0, 0)
            };
            pnlKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlTopHeader.Controls.Add(pnlKpis);
            pnlKpis.BringToFront();

            cardAvailableRooms = CreateKpiCard("الغرف المتاحة فوراً 🟦", "0 غرفة متاحة", UITheme.Info, UITheme.PastelBlue);
            cardArrivalsToday = CreateKpiCard("وصول اليوم 🟩", "0 نزلاء قادمون", UITheme.Success, UITheme.PastelMint);
            cardDeparturesToday = CreateKpiCard("مغادرة اليوم 🟥", "0 نزلاء مغادرون", UITheme.CoralAccent, UITheme.PastelPeach);

            pnlKpis.Controls.Add(cardAvailableRooms, 0, 0);
            pnlKpis.Controls.Add(cardArrivalsToday, 1, 0);
            pnlKpis.Controls.Add(cardDeparturesToday, 2, 0);
        }

        private Panel CreateKpiCard(string title, string value, Color accentColor, Color? pastelBg = null)
        {
            bool isHovered = false;
            DoubleBufferedPanel card = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(220, 74),
                Margin = new Padding(6, 4, 6, 4),
                BackColor = Color.Transparent
            };

            string iconEmoji = "📊";
            string cleanTitle = title;
            if (title.Contains("المتاحة")) { iconEmoji = "🛏️"; cleanTitle = "الغرف المتاحة فوراً"; }
            else if (title.Contains("وصول")) { iconEmoji = "🛬"; cleanTitle = "وصول اليوم"; }
            else if (title.Contains("مغادرة")) { iconEmoji = "🛫"; cleanTitle = "مغادرة اليوم"; }

            card.Paint += (s, e) =>
            {
                if (pastelBg.HasValue)
                    UITheme.DrawPastelCard(e.Graphics, card.ClientRectangle, pastelBg.Value, 18, isHovered);
                else
                    UITheme.DrawAccentCard(e.Graphics, card.ClientRectangle, CCardBg, accentColor, 16, isHovered, false, topAccent: true);

                int badgeSize = 36;
                var badgeRect = new Rectangle(14, (card.Height - badgeSize) / 2 + 2, badgeSize, badgeSize);
                using (var badgeBrush = new SolidBrush(Color.FromArgb(32, accentColor)))
                {
                    e.Graphics.FillEllipse(badgeBrush, badgeRect);
                }
                TextRenderer.DrawText(
                    e.Graphics,
                    iconEmoji,
                    new Font("Segoe UI Emoji", 13f),
                    badgeRect,
                    accentColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            Label lblTitle = new Label
            {
                Text = cleanTitle,
                Location = new Point(56, 12),
                Size = new Size(card.Width - 70, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = GetAppFont(9.5f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.No
            };

            Label lblVal = new Label
            {
                Text = value,
                Location = new Point(56, 34),
                Size = new Size(card.Width - 70, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = GetAppFont(12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.No
            };

            if (title.Contains("المتاحة")) lblAvailRoomsVal = lblVal;
            else if (title.Contains("وصول")) lblArrivalsVal = lblVal;
            else if (title.Contains("مغادرة")) lblDeparturesVal = lblVal;

            foreach (Control c in new Control[] { card, lblTitle, lblVal })
            {
                c.MouseEnter += (s, e) => { if (!isHovered) { isHovered = true; card.Invalidate(); } };
                c.MouseLeave += (s, e) =>
                {
                    if (isHovered && !card.ClientRectangle.Contains(card.PointToClient(Control.MousePosition)))
                    {
                        isHovered = false;
                        card.Invalidate();
                    }
                };
            }

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblVal);

            return card;
        }

        private void AddSidebarButton(Panel container, string text, Action onClickAction)
        {
            string icon = "";
            string labelText = text;
            
            int firstSpace = text.IndexOf(' ');
            if (firstSpace > 0)
            {
                icon = text.Substring(0, firstSpace).Trim();
                labelText = text.Substring(firstSpace).Trim();
            }

            DoubleBufferedPanel btnPanel = new DoubleBufferedPanel
            {
                Name = "btn_" + labelText,
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Padding = new Padding(12, 0, 18, 0)
            };

            btnPanel.Paint += (s, e) =>
            {
                if (_activeButton == btnPanel)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    var pillRect = new Rectangle(10, 3, btnPanel.Width - 20, btnPanel.Height - 6);
                    using (var path = UITheme.GetRoundedRectPath(pillRect, 10))
                    using (var brush = new SolidBrush(UITheme.SidebarActive))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                    using (var indBrush = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillRectangle(indBrush, btnPanel.Width - 13, 9, 4, btnPanel.Height - 18);
                    }
                }
            };

            Panel iconContainer = new Panel
            {
                Dock = DockStyle.Right,
                Size = new Size(24, 44),
                BackColor = Color.Transparent
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Size = new Size(24, 24),
                Location = new Point(0, 10),
                Font = new Font("Segoe UI Emoji", 11f),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes,
                AutoSize = false
            };
            iconContainer.Controls.Add(lblIcon);

            Label lblText = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                Font = GetAppFont(10F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 14, 0),
                RightToLeft = RightToLeft.No,
                AutoSize = false,
                BackColor = Color.Transparent
            };

            btnPanel.Controls.Add(lblText);
            btnPanel.Controls.Add(iconContainer);

            Action selectBtn = () =>
            {
                if (_activeButton != null && _activeButton != btnPanel)
                {
                    var prev = _activeButton;
                    _activeButton = null;
                    prev.BackColor = Color.Transparent;
                    prev.Invalidate();
                }
                
                _activeButton = btnPanel;
                btnPanel.BackColor = Color.Transparent;
                btnPanel.Invalidate();
                onClickAction?.Invoke();
            };

            foreach (Control c in new Control[] { btnPanel, lblIcon, lblText, iconContainer })
            {
                c.Click += (s, e) => selectBtn();
                c.MouseEnter += (s, e) =>
                {
                    if (_activeButton != btnPanel)
                    {
                        btnPanel.BackColor = UITheme.SidebarHover;
                    }
                };
                c.MouseLeave += (s, e) =>
                {
                    if (_activeButton != btnPanel)
                    {
                        btnPanel.BackColor = Color.Transparent;
                    }
                };
            }

            container.Controls.Add(btnPanel);

            // Default startup active highlight
            if (text.Contains("الحجوزات"))
            {
                selectBtn();
            }
        }

        private void UpdateWelcomeText()
        {
            string shift = (DateTime.Now.Hour >= 8 && DateTime.Now.Hour < 20) ? "صباحية" : "مسائية";
            lblWelcome.Text = $"مرحباً بك: {UserSession.FullName}   |   الوردية الحالية: {shift}   |   توقيت الخدمة: {DateTime.Now:HH:mm:ss}";
        }

        private async System.Threading.Tasks.Task LoadLiveKPIsAsync()
        {
            DateTime today = DateTime.Today;

            var stats = await System.Threading.Tasks.Task.Run(() =>
            {
                int avail = 0, arrivals = 0, departures = 0;
                try
                {
                    var dt = DatabaseHelper.ExecuteQuery(@"
                        SELECT
                            (SELECT COUNT(*) FROM Rooms WHERE Status = 'Available') AS Avail,
                            (SELECT COUNT(*) FROM Bookings WHERE CAST(CheckIn AS DATE) = @today) AS Arrivals,
                            (SELECT COUNT(*) FROM Bookings WHERE CAST(CheckOut AS DATE) = @today) AS Departures;",
                        new Dictionary<string, object> { { "@today", today } });
                    if (dt.Rows.Count > 0)
                    {
                        avail = Convert.ToInt32(dt.Rows[0]["Avail"]);
                        arrivals = Convert.ToInt32(dt.Rows[0]["Arrivals"]);
                        departures = Convert.ToInt32(dt.Rows[0]["Departures"]);
                    }
                }
                catch { }

                return new { Avail = avail, Arrivals = arrivals, Departures = departures };
            });

            if (this.IsDisposed) return;
            lblAvailRoomsVal.Text = $"{stats.Avail} غرف شاغرة";
            lblArrivalsVal.Text = $"{stats.Arrivals} نزلاء قادمون اليوم";
            lblDeparturesVal.Text = $"{stats.Departures} نزلاء مغادرون اليوم";
        }

        private async void LoadLiveKPIs()
        {
            await LoadLiveKPIsAsync();
        }

        // ==================================================================
        //  SUB-FORM LOADER LOGIC
        // ==================================================================
        private void ShowSubForm(Form childForm)
        {
            panelMain.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            childForm.Show();
        }

        private void ShowSubControl(UserControl childUC)
        {
            panelMain.Controls.Clear();
            childUC.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childUC);
            childUC.Show();
        }

        // ==================================================================
        //  NAVIGATION ROUTING HANDLERS
        // ==================================================================
        private void ShowBookingsScreen()
        {
            if (_bookingsForm == null || _bookingsForm.IsDisposed)
            {
                _bookingsForm = new BookingsListForm();
            }
            ShowSubForm(_bookingsForm);
        }

        private void ShowGuestsScreen()
        {
            if (_guestsForm == null || _guestsForm.IsDisposed)
            {
                _guestsForm = new GuestsManagementForm();
            }
            ShowSubForm(_guestsForm);
        }

        private void ShowBillingScreen()
        {
            if (_paymentsForm == null || _paymentsForm.IsDisposed)
            {
                _paymentsForm = new PaymentsForm();
            }
            ShowSubForm(_paymentsForm);
        }

        private async void ShowRoomStatusScreen()
        {
            if (_roomsControl == null)
            {
                _roomsControl = new RoomsControl(_manager);
            }
            ShowSubControl(_roomsControl);
            await _roomsControl.RefreshAllAsync();
        }

        private void ShowMaintenanceScreen()
        {
            if (_maintForm == null || _maintForm.IsDisposed)
            {
                _maintForm = new MaintenanceForm(_manager);
            }
            _maintForm.RefreshAll();
            ShowSubForm(_maintForm);
        }
    }
}
