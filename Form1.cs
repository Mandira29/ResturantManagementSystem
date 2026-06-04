using System.Drawing.Drawing2D;

namespace Project1
{
    public partial class Form1 : Form
    {
        private readonly AuthenticationService authenticationService = new();
        private RoundedPanel? loginCard;
        private Panel? heroPanel;
        private Panel? topBar;
        private Label? heroTitle;
        private Label? heroSubtitle;
        private Label? heroPill;

        public Form1()
        {
            InitializeComponent();
            BuildModernLoginLayout();
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this app ?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            signupForm signupForm = new();
            signupForm.Show();
            Hide();
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            login_btn.Enabled = false;
            login_btn.Text = "Signing in...";

            try
            {
                AuthResult result = authenticationService.SignIn(login_username.Text, login_password.Text);

                if (!result.Succeeded || result.User is null)
                {
                    MessageBox.Show(result.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                AuthSession.SignIn(result.User);

                MainForm mainForm = new(result.User);
                mainForm.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                login_btn.Enabled = true;
                login_btn.Text = "Sign In";
            }
        }

        private void login_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            login_password.PasswordChar = login_showPassword.Checked ? '\0' : '*';
        }

        private void BuildModernLoginLayout()
        {
            SuspendLayout();

            DoubleBuffered = true;
            MinimumSize = new Size(860, 560);
            ClientSize = new Size(960, 620);
            BackColor = UiTheme.Surface;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            AcceptButton = login_btn;

            tableLayoutPanel1.Visible = false;

            topBar = new Panel
            {
                BackColor = Color.White,
                Height = 44,
                Left = 0,
                Top = 0
            };
            Controls.Add(topBar);

            close.Parent?.Controls.Remove(close);
            close.Text = "X";
            close.Size = new Size(42, 32);
            close.BackColor = UiTheme.Danger;
            close.ForeColor = Color.White;
            close.FlatStyle = FlatStyle.Flat;
            close.FlatAppearance.BorderSize = 0;
            close.Cursor = Cursors.Hand;
            topBar.Controls.Add(close);

            heroPanel = new Panel();
            heroPanel.Paint += HeroPanel_Paint;
            Controls.Add(heroPanel);

            pictureBox1.Parent?.Controls.Remove(pictureBox1);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.BackColor = Color.Transparent;
            heroPanel.Controls.Add(pictureBox1);

            heroPill = new Label
            {
                AutoSize = false,
                Text = "SURA RESTAURANT POS",
                ForeColor = Color.FromArgb(214, 247, 242),
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            heroTitle = new Label
            {
                AutoSize = false,
                Text = "One secure portal for every shift.",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                BackColor = Color.Transparent
            };

            heroSubtitle = new Label
            {
                AutoSize = false,
                Text = "Admins go straight to management. Staff land where the rush starts: order entry.",
                ForeColor = Color.FromArgb(214, 224, 238),
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                BackColor = Color.Transparent
            };

            heroPanel.Controls.Add(heroPill);
            heroPanel.Controls.Add(heroTitle);
            heroPanel.Controls.Add(heroSubtitle);

            loginCard = new RoundedPanel
            {
                BorderRadius = 26,
                BorderColor = UiTheme.Border,
                BorderSize = 1,
                BackColor = Color.White
            };
            Controls.Add(loginCard);

            loginCard.Controls.Add(label1);
            loginCard.Controls.Add(label3);
            loginCard.Controls.Add(label2);
            loginCard.Controls.Add(login_username);
            loginCard.Controls.Add(login_password);
            loginCard.Controls.Add(login_showPassword);
            loginCard.Controls.Add(login_btn);
            loginCard.Controls.Add(label4);

            label1.Text = "Sign in";
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 31, 42);

            label3.Text = "Username";
            label3.ForeColor = UiTheme.MutedText;
            label3.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);

            label2.Text = "Password";
            label2.ForeColor = UiTheme.MutedText;
            label2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);

            label4.Text = "Create staff account";
            label4.AutoSize = false;
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.ForeColor = UiTheme.Accent;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);

            UiTheme.StyleInput(login_username);
            UiTheme.StyleInput(login_password);
            login_password.PasswordChar = '*';
            login_showPassword.Text = "Show password";
            login_showPassword.ForeColor = UiTheme.MutedText;
            login_showPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            login_showPassword.Cursor = Cursors.Hand;

            UiTheme.StylePrimaryButton(login_btn);
            login_btn.Text = "Sign In";

            Resize += (_, _) => LayoutModernLogin();
            LayoutModernLogin();

            ResumeLayout(false);
        }

        private void LayoutModernLogin()
        {
            if (topBar is null || heroPanel is null || loginCard is null)
            {
                return;
            }

            int topHeight = topBar.Height;
            topBar.SetBounds(0, 0, ClientSize.Width, topHeight);
            close.Location = new Point(ClientSize.Width - close.Width - 12, 6);

            bool compact = ClientSize.Width < 780;
            int contentTop = topHeight;
            int contentHeight = ClientSize.Height - topHeight;

            heroPanel.Visible = !compact;

            if (!compact)
            {
                int heroWidth = Math.Min(430, Math.Max(340, ClientSize.Width / 2 - 40));
                heroPanel.SetBounds(0, contentTop, heroWidth, contentHeight);

                pictureBox1.SetBounds(48, 68, 108, 108);
                heroPill?.SetBounds(48, 206, heroWidth - 96, 28);
                heroTitle?.SetBounds(48, 248, heroWidth - 88, 136);
                heroSubtitle?.SetBounds(48, 394, heroWidth - 96, 96);

                int cardWidth = 390;
                int cardHeight = 432;
                int availableLeft = heroPanel.Right;
                int availableWidth = ClientSize.Width - availableLeft;
                loginCard.SetBounds(
                    availableLeft + Math.Max(24, (availableWidth - cardWidth) / 2),
                    contentTop + Math.Max(24, (contentHeight - cardHeight) / 2),
                    cardWidth,
                    cardHeight);
            }
            else
            {
                int cardWidth = Math.Min(390, ClientSize.Width - 48);
                int cardHeight = 432;
                loginCard.SetBounds(
                    (ClientSize.Width - cardWidth) / 2,
                    contentTop + Math.Max(20, (contentHeight - cardHeight) / 2),
                    cardWidth,
                    cardHeight);
            }

            int pad = 34;
            int inputWidth = loginCard.Width - (pad * 2);
            label1.SetBounds(pad, 28, inputWidth, 52);
            label3.SetBounds(pad, 104, inputWidth, 24);
            login_username.SetBounds(pad, 132, inputWidth, 34);
            label2.SetBounds(pad, 188, inputWidth, 24);
            login_password.SetBounds(pad, 216, inputWidth, 34);
            login_showPassword.SetBounds(pad, 264, inputWidth, 28);
            login_btn.SetBounds(pad, 314, inputWidth, 48);
            label4.SetBounds(pad, 378, inputWidth, 28);
        }

        private void HeroPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (heroPanel is null)
            {
                return;
            }

            using LinearGradientBrush brush = new(heroPanel.ClientRectangle, UiTheme.Primary, Color.FromArgb(17, 94, 89), 45F);
            e.Graphics.FillRectangle(brush, heroPanel.ClientRectangle);

            using Pen linePen = new(Color.FromArgb(54, 255, 255, 255), 1);
            for (int x = 0; x < heroPanel.Width; x += 42)
            {
                e.Graphics.DrawLine(linePen, x, 0, x - 120, heroPanel.Height);
            }
        }
    }
}
