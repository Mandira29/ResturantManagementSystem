namespace Project1
{
    public partial class MainForm : Form
    {
        private const int ExpandedSidebarWidth = 284;
        private const int CollapsedSidebarWidth = 78;
        private const int TopBarHeight = 50;

        private readonly AuthenticatedUser currentUser;
        private readonly Dictionary<Button, NavigationPage> navigationRoutes = new();
        private readonly Dictionary<Button, string> navigationLabels = new();
        private readonly System.Windows.Forms.Timer sidebarAnimationTimer = new() { Interval = 12 };
        private System.Windows.Forms.Timer? pageAnimationTimer;
        private bool sidebarCollapsed;
        private int sidebarTargetWidth = ExpandedSidebarWidth;
        private Button? activeNavigationButton;
        private Button? sidebarToggle;
        private Label? roleBadge;
        private Panel? topBar;

        private enum NavigationPage
        {
            Dashboard,
            Shop,
            Inventory,
            Categories,
            Customers
        }

        public MainForm()
            : this(AuthSession.CurrentUser ?? AuthenticatedUser.FromStatus(0, "Staff", "User"))
        {
        }

        internal MainForm(AuthenticatedUser user)
        {
            currentUser = user;
            InitializeComponent();
            BuildModernShell();
            ApplyRolePermissions();
            ShowInitialPage();
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this app ?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout ?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AuthSession.SignOut();
                Form1 loginForm = new();
                loginForm.Show();
                Hide();
            }
        }

        private void dashbpard_btn_Click(object sender, EventArgs e)
        {
            ShowPage(NavigationPage.Dashboard);
        }

        private void inventry_btn_Click(object sender, EventArgs e)
        {
            ShowPage(NavigationPage.Inventory);
        }

        private void shop_btn_Click(object sender, EventArgs e)
        {
            ShowPage(NavigationPage.Shop);
        }

        private void categories_btn_Click(object sender, EventArgs e)
        {
            ShowPage(NavigationPage.Categories);
        }

        private void customers_btn_Click(object sender, EventArgs e)
        {
            ShowPage(NavigationPage.Customers);
        }

        private void BuildModernShell()
        {
            SuspendLayout();

            DoubleBuffered = true;
            MinimumSize = new Size(1040, 720);
            BackColor = UiTheme.Surface;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            tableLayoutPanel1.Visible = false;
            panel2.Visible = false;

            topBar = new Panel
            {
                BackColor = Color.White
            };
            Controls.Add(topBar);

            label2.Parent?.Controls.Remove(label2);
            label2.Text = "Restaurant Management System";
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(31, 41, 55);
            label2.AutoSize = false;
            topBar.Controls.Add(label2);

            roleBadge = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(230, 247, 245),
                ForeColor = UiTheme.Accent,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };
            topBar.Controls.Add(roleBadge);

            sidebarToggle = new Button
            {
                Text = "<",
                Size = new Size(38, 34)
            };
            UiTheme.StyleSecondaryButton(sidebarToggle);
            sidebarToggle.Click += (_, _) => ToggleSidebar();
            topBar.Controls.Add(sidebarToggle);

            close.Parent?.Controls.Remove(close);
            close.Text = "X";
            close.Size = new Size(42, 34);
            close.BackColor = UiTheme.Danger;
            close.ForeColor = Color.White;
            close.FlatStyle = FlatStyle.Flat;
            close.FlatAppearance.BorderSize = 0;
            close.Cursor = Cursors.Hand;
            topBar.Controls.Add(close);

            panel1.BackColor = UiTheme.Sidebar;
            panel1.Width = ExpandedSidebarWidth;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.BackColor = Color.Transparent;
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.TextAlign = ContentAlignment.MiddleCenter;

            RegisterNavigation(dashbpard_btn, NavigationPage.Dashboard, "Dashboard", "D");
            RegisterNavigation(shop_btn, NavigationPage.Shop, "Order Entry", "O");
            RegisterNavigation(inventry_btn, NavigationPage.Inventory, "Inventory", "I");
            RegisterNavigation(categories_btn, NavigationPage.Categories, "Categories", "C");
            RegisterNavigation(customers_btn, NavigationPage.Customers, "Customers", "U");

            UiTheme.StyleSecondaryButton(logout_btn);
            logout_btn.Text = "Log Out";

            sidebarAnimationTimer.Tick += SidebarAnimationTimer_Tick;
            Resize += (_, _) => LayoutShell();

            LayoutShell();
            ResumeLayout(false);
        }

        private void RegisterNavigation(Button button, NavigationPage page, string expandedLabel, string collapsedLabel)
        {
            navigationRoutes[button] = page;
            navigationLabels[button] = expandedLabel;
            button.Tag = collapsedLabel;
            UiTheme.StyleNavButton(button);

            button.MouseEnter += (_, _) =>
            {
                if (button != activeNavigationButton)
                {
                    UiTheme.TransitionBackColor(button, UiTheme.SidebarHover);
                }
            };

            button.MouseLeave += (_, _) =>
            {
                if (button != activeNavigationButton)
                {
                    UiTheme.TransitionBackColor(button, UiTheme.Sidebar);
                }
            };
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = currentUser.IsAdmin;

            label1.Text = sidebarCollapsed
                ? currentUser.DisplayRole
                : $"Welcome,\n{currentUser.Username}";

            if (roleBadge is not null)
            {
                roleBadge.Text = $"{currentUser.DisplayRole} access";
            }

            dashbpard_btn.Visible = isAdmin;
            inventry_btn.Visible = isAdmin;
            categories_btn.Visible = isAdmin;
            customers_btn.Visible = isAdmin;
            shop_btn.Visible = true;

            LayoutShell();
        }

        private void ShowInitialPage()
        {
            ShowPage(currentUser.IsAdmin ? NavigationPage.Dashboard : NavigationPage.Shop);
        }

        private void ShowPage(NavigationPage page)
        {
            if (!CanAccess(page))
            {
                MessageBox.Show("This screen is restricted to admin accounts.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowInitialPage();
                return;
            }

            HideAllPages();
            Control nextPage = GetPageControl(page);
            AnimatePageIn(nextPage);
            SetActiveNavigation(page);
        }

        private bool CanAccess(NavigationPage page) =>
            currentUser.IsAdmin || page == NavigationPage.Shop;

        private Control GetPageControl(NavigationPage page) =>
            page switch
            {
                NavigationPage.Dashboard => dashboardForm1,
                NavigationPage.Shop => shopForm1,
                NavigationPage.Inventory => inventryForm1,
                NavigationPage.Categories => categoriesForm1,
                NavigationPage.Customers => customersForm1,
                _ => shopForm1
            };

        private void HideAllPages()
        {
            dashboardForm1.Visible = false;
            shopForm1.Visible = false;
            inventryForm1.Visible = false;
            categoriesForm1.Visible = false;
            customersForm1.Visible = false;
        }

        private void AnimatePageIn(Control page)
        {
            pageAnimationTimer?.Stop();
            pageAnimationTimer?.Dispose();

            Rectangle targetBounds = GetContentBounds();
            page.SetBounds(targetBounds.Left + 18, targetBounds.Top, targetBounds.Width, targetBounds.Height);
            page.Visible = true;
            page.BringToFront();

            int frame = 0;
            const int totalFrames = 9;
            pageAnimationTimer = new System.Windows.Forms.Timer { Interval = 15 };
            pageAnimationTimer.Tick += (_, _) =>
            {
                frame++;
                float progress = Math.Min(1F, frame / (float)totalFrames);
                int offset = (int)(18 * (1F - progress));
                page.Left = targetBounds.Left + offset;

                if (progress >= 1F)
                {
                    pageAnimationTimer?.Stop();
                    pageAnimationTimer?.Dispose();
                    pageAnimationTimer = null;
                    page.Bounds = targetBounds;
                }
            };
            pageAnimationTimer.Start();
        }

        private void SetActiveNavigation(NavigationPage page)
        {
            foreach ((Button button, NavigationPage route) in navigationRoutes)
            {
                bool isActive = route == page;
                button.BackColor = isActive ? UiTheme.SidebarActive : UiTheme.Sidebar;
                button.ForeColor = Color.White;

                if (isActive)
                {
                    activeNavigationButton = button;
                }
            }
        }

        private void ToggleSidebar()
        {
            sidebarCollapsed = !sidebarCollapsed;
            sidebarTargetWidth = sidebarCollapsed ? CollapsedSidebarWidth : ExpandedSidebarWidth;
            sidebarToggle!.Text = sidebarCollapsed ? ">" : "<";
            sidebarAnimationTimer.Start();
            ApplyRolePermissions();
        }

        private void SidebarAnimationTimer_Tick(object? sender, EventArgs e)
        {
            int difference = sidebarTargetWidth - panel1.Width;
            int step = Math.Sign(difference) * Math.Min(Math.Abs(difference), 18);

            panel1.Width += step;
            LayoutShell();

            if (panel1.Width == sidebarTargetWidth)
            {
                sidebarAnimationTimer.Stop();
            }
        }

        private void LayoutShell()
        {
            if (topBar is null || sidebarToggle is null)
            {
                return;
            }

            topBar.SetBounds(0, 0, ClientSize.Width, TopBarHeight);
            sidebarToggle.Location = new Point(14, 8);
            label2.SetBounds(68, 13, Math.Min(360, ClientSize.Width - 420), 28);
            close.Location = new Point(ClientSize.Width - close.Width - 14, 8);

            if (roleBadge is not null)
            {
                roleBadge.SetBounds(close.Left - 152, 10, 132, 30);
            }

            panel1.SetBounds(0, TopBarHeight, panel1.Width, ClientSize.Height - TopBarHeight);
            ArrangeSidebarControls();

            Rectangle contentBounds = GetContentBounds();
            dashboardForm1.Bounds = contentBounds;
            shopForm1.Bounds = contentBounds;
            inventryForm1.Bounds = contentBounds;
            categoriesForm1.Bounds = contentBounds;
            customersForm1.Bounds = contentBounds;

            topBar.BringToFront();
            panel1.BringToFront();
        }

        private Rectangle GetContentBounds()
        {
            int left = panel1.Right + 14;
            int top = TopBarHeight + 14;
            int width = Math.Max(280, ClientSize.Width - left - 14);
            int height = Math.Max(320, ClientSize.Height - top - 14);

            return new Rectangle(left, top, width, height);
        }

        private void ArrangeSidebarControls()
        {
            bool collapsed = sidebarCollapsed || panel1.Width <= CollapsedSidebarWidth + 12;
            int buttonWidth = Math.Max(48, panel1.Width - 20);
            int y = 28;

            pictureBox1.Visible = !collapsed;
            label1.Visible = true;

            if (!collapsed)
            {
                pictureBox1.SetBounds((panel1.Width - 86) / 2, y, 86, 86);
                y += 96;
                label1.SetBounds(18, y, panel1.Width - 36, 54);
                label1.Text = $"Welcome,\n{currentUser.Username}";
                y += 76;
            }
            else
            {
                label1.SetBounds(8, y, panel1.Width - 16, 36);
                label1.Text = currentUser.DisplayRole;
                y += 58;
            }

            foreach (Button button in navigationRoutes.Keys.Where(button => button.Visible))
            {
                button.SetBounds(10, y, buttonWidth, 48);
                button.Text = collapsed ? button.Tag?.ToString() ?? string.Empty : navigationLabels[button];
                button.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                button.Padding = collapsed ? Padding.Empty : new Padding(18, 0, 0, 0);
                y += 58;
            }

            logout_btn.SetBounds(10, Math.Max(y + 20, panel1.Height - 72), buttonWidth, 48);
            logout_btn.Text = collapsed ? "Out" : "Log Out";
        }
    }
}
