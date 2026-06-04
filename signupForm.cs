namespace Project1
{
    public partial class signupForm : Form
    {
        private readonly AuthenticationService authenticationService = new();

        public signupForm()
        {
            InitializeComponent();
            signup_password.PasswordChar = '*';
            signup_confirmPassword.PasswordChar = '*';
            UiTheme.StylePrimaryButton(signup_btn);
            UiTheme.StyleInput(signup_username);
            UiTheme.StyleInput(signup_password);
            UiTheme.StyleInput(signup_confirmPassword);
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
            Form1 loginForm = new();
            loginForm.Show();
            Hide();
        }

        private void signup_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            signup_password.PasswordChar = signup_showPassword.Checked ? '\0' : '*';
            signup_confirmPassword.PasswordChar = signup_showPassword.Checked ? '\0' : '*';
        }

        private void signup_btn_Click(object sender, EventArgs e)
        {
            signup_btn.Enabled = false;
            signup_btn.Text = "REGISTERING...";

            try
            {
                RegistrationResult result = authenticationService.RegisterUser(
                    signup_username.Text,
                    signup_password.Text,
                    signup_confirmPassword.Text);

                if (!result.Succeeded)
                {
                    MessageBox.Show(result.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message, "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 loginForm = new();
                loginForm.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration failed: {ex.Message}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                signup_btn.Enabled = true;
                signup_btn.Text = "REGISTER";
            }
        }
    }
}
