using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly HotelManager _manager = new HotelManager();
        private Panel _activeButton = null;
        private Image _logoImage = null;
        private RoomsControl _roomsControl = null;
        private AdminDashboardForm _dashboardForm = null;

        public Form1()
        {
            InitializeComponent();
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(sidebarPanel);
            UITheme.EnableDoubleBuffer(mainContainerPanel);
            LoadLogoImage();
            SetupDashboardUI();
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
                    _logoImage = Image.FromFile(logoPath); // Loaded cleanly without transparent conversion to avoid waves distortion
                }
            }
            catch { }
        }

        private void SetupDashboardUI()
        {
            // Main Window Scaling
            this.Size = new Size(1366, 788);
            this.MinimumSize = new Size(1200, 700);
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = UITheme.PageBg;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // Clear previous controls in sidebarPanel to rebuild dynamically
            sidebarPanel.Controls.Clear();
            sidebarPanel.BackColor = UITheme.SidebarBg;
            sidebarPanel.Width = 260;

            // 1. Top Logo Panel with Circular Logo (Centered with 20px padding from all sides)
            Panel logoContainer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150, // Reduced from 205 to lift the button list and show Settings button clearly
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };

            // Custom PictureBox with transparent background and circular paint logic
            PictureBox picLogo = new PictureBox
            {
                Size = new Size(84, 84), // Reduced by 30% from 120
                Location = new Point(88, 10), // Centered horizontally: (260 - 84) / 2 = 88
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            picLogo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                
                // Draw a perfect white circular background
                using (var brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillEllipse(brush, 0, 0, picLogo.Width - 1, picLogo.Height - 1);
                }

                // Draw the logo image clipped to this circle with 12px padding
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    path.AddEllipse(0, 0, picLogo.Width - 1, picLogo.Height - 1);
                    e.Graphics.SetClip(path);
                    
                    if (_logoImage != null)
                    {
                        int padding = 12;
                        e.Graphics.DrawImage(_logoImage, new Rectangle(padding, padding, picLogo.Width - (padding * 2), picLogo.Height - (padding * 2)));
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

            // User session greeting label below circular logo
            Label lblUserGreeting = new Label
            {
                Text = $"{UserSession.FullName}\n({GetRoleArabicName(UserSession.Role)})",
                Location = new Point(10, 100),
                Size = new Size(240, 45),
                Font = UITheme.GetFont(9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            logoContainer.Controls.Add(lblUserGreeting);

            // 2. Navigation Options container
            Panel navContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 4)
            };

            // Add navigation buttons in reverse order for DockStyle.Top (so they appear top-to-bottom as in image)
            string role = UserSession.Role;

            if (role == "Maintenance")
            {
                // Maintenance role only sees الصيانة tab
                AddSidebarButton(navContainer, "🔧  الصيانة", () => ShowContentForm(new MaintenanceForm(_manager)), isDefault: true);
            }
            else
            {
                // Receptionist and Admin roles
                if (role == "Admin")
                {
                    AddSidebarButton(navContainer, "⚙️  الإعدادات", () => ShowContentForm(new AdminSettingsForm()));
                    AddSidebarButton(navContainer, "📝  سجل الحركات", () => ShowContentForm(new SystemAuditLogForm()));
                    AddSidebarButton(navContainer, "👥  إدارة المستخدمين", () => ShowContentForm(new UsersManagementForm()));
                }

                AddSidebarButton(navContainer, "📄  التقارير", () => ShowContentForm(new StatisticalReportsForm()));
                AddSidebarButton(navContainer, "🔧  الصيانة", () => ShowContentForm(new MaintenanceForm(_manager)));
                
                if (role == "Admin")
                {
                    AddSidebarButton(navContainer, "🛎️  الباقات والخدمات", () => ShowContentForm(new ServicesManagementForm()));
                }
                else
                {
                    AddSidebarButton(navContainer, "🛎️  الخدمات", () => ShowPlaceholderScreen("الخدمات"));
                }

                AddSidebarButton(navContainer, "🧾  الفواتير والدفع", () => ShowContentForm(new PaymentsForm()));
                AddSidebarButton(navContainer, "👥  إدارة النزلاء", () => ShowGuestsControl());
                AddSidebarButton(navContainer, "📅  إدارة الحجوزات", () => ShowContentForm(new BookingsListForm()));
                AddSidebarButton(navContainer, "🛏️  إدارة الغرف", () => ShowRoomsControl());
                AddSidebarButton(navContainer, "🏠  لوحة التحكم", ShowDashboardScreen, isDefault: true);
            }

            // 3. Logout Button isolated at the bottom with 20px horizontal and 10px vertical margins
            Panel logoutPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.Transparent, // Floating gracefully
                Padding = new Padding(20, 10, 20, 10)
            };
            
            Button btnLogout = new Button
            {
                Text = "تسجيل خروج  🚪",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                Font = UITheme.GetFont(10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            btnLogout.Resize += (s, e) => UITheme.ApplyRoundedCorners(btnLogout, 10);
            btnLogout.Click += (s, e) =>
            {
                var res = MessageBox.Show("هل أنت متأكد من رغبتك في تسجيل الخروج وإغلاق النظام؟", "تسجيل خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    Application.Exit();
                }
            };
            logoutPanel.Controls.Add(btnLogout);

            // Add names for diagnostics
            logoContainer.Name = "logoContainer";
            navContainer.Name = "navContainer";
            logoutPanel.Name = "logoutPanel";

            // Add containers to sidebarPanel in the correct Z-order docking priority
            sidebarPanel.Controls.Add(navContainer);
            sidebarPanel.Controls.Add(logoutPanel);
            sidebarPanel.Controls.Add(logoContainer);

            // Explicitly force BringToFront / SendToBack to establish bulletproof docking priority under RTL
            navContainer.BringToFront();
            logoContainer.SendToBack();
            UITheme.ApplyFont(this);
        }

        private void AddSidebarButton(Panel container, string text, Action onClickAction, bool isDefault = false)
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
                Height = 40,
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
                    // Bright accent indicator on right edge
                    using (var indBrush = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillRectangle(indBrush, btnPanel.Width - 13, 9, 4, btnPanel.Height - 18);
                    }
                }
            };

            // Custom 24x24 icon container for exact sizing
            Panel iconContainer = new Panel
            {
                Dock = DockStyle.Right, // Visually docks on the right edge of the button
                Size = new Size(24, 40),
                BackColor = Color.Transparent
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Size = new Size(24, 24),
                Location = new Point(0, 8),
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
                Font = UITheme.GetFont(10F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 14, 0),
                RightToLeft = RightToLeft.No,
                AutoSize = false,
                BackColor = Color.Transparent
            };

            btnPanel.Controls.Add(lblText);
            btnPanel.Controls.Add(iconContainer);

            // Click event helper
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

            // Wire hover and click events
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
            
            // Set default active screen once
            if (isDefault)
            {
                selectBtn();
            }
        }

        private void ClearMainContainer()
        {
            for (int i = mainContainerPanel.Controls.Count - 1; i >= 0; i--)
            {
                Control old = mainContainerPanel.Controls[i];
                mainContainerPanel.Controls.RemoveAt(i);
                if (old != _roomsControl && old != _dashboardForm)
                {
                    old.Dispose();
                }
                else if (old == _dashboardForm)
                {
                    _dashboardForm.SetPollingEnabled(false);
                }
            }
        }

        private void ShowDashboardScreen()
        {
            if (_dashboardForm == null || _dashboardForm.IsDisposed)
            {
                _dashboardForm = new AdminDashboardForm();
            }
            else
            {
                _dashboardForm.SetPollingEnabled(true);
                _dashboardForm.LoadDashboardStats();
            }
            ShowContentForm(_dashboardForm);
        }

        private void ShowContentForm(Form f)
        {
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            
            ClearMainContainer();
            mainContainerPanel.Controls.Add(f);
            f.Show();
        }

        private void ShowRoomsControl()
        {
            if (_roomsControl == null)
            {
                _roomsControl = new RoomsControl(_manager)
                {
                    Dock = DockStyle.Fill
                };
            }
            ClearMainContainer();
            mainContainerPanel.Controls.Add(_roomsControl);
            _roomsControl.RefreshAll();
        }

        private void ShowGuestsControl()
        {
            ShowContentForm(new GuestsManagementForm());
        }

        private void ShowPlaceholderScreen(string screenName)
        {
            Panel p = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.PageBg
            };

            Panel card = new Panel
            {
                Size = new Size(600, 300),
                BackColor = Color.Transparent
            };
            
            // Position card in middle
            Action center = () => { card.Location = new Point((p.Width - card.Width) / 2, (p.Height - card.Height) / 2); };
            p.Resize += (s, e) => center();
            center();

            card.Paint += (s, e) =>
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, card.Width, card.Height), Color.White, 18);
            };

            Label lblTitle = new Label
            {
                Text = "🏨  " + screenName,
                Location = new Point(20, 40),
                Size = new Size(560, 40),
                Font = UITheme.GetFont(16f, FontStyle.Bold),
                ForeColor = UITheme.PrimaryTeal,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblTitle);

            Label lblDesc = new Label
            {
                Text = "هذه الشاشة مبرمجة كجزء من باقة التحديثات الفندقية المستقبلية الفاخرة.\n\nتكامل الأنظمة يتم بسلاسة فائقة لتقديم تجربة مستخدم متكاملة تليق بفندق السرايا.",
                Location = new Point(20, 110),
                Size = new Size(560, 120),
                Font = UITheme.GetFont(11.5f),
                ForeColor = UITheme.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblDesc);

            p.Controls.Add(card);
            
            mainContainerPanel.Controls.Clear();
            mainContainerPanel.Controls.Add(p);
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
    }
}
