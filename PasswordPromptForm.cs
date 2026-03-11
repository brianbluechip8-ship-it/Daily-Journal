namespace Daily_Journal
{
    public partial class PasswordPromptForm : Form
    {
        private readonly string passwordHash;
        public bool Authenticated { get; private set; }

        private bool allowClose;

        public PasswordPromptForm(string passwordHash)
        {
            InitializeComponent();
            this.passwordHash = passwordHash;
            Authenticated = false;
            allowClose = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !allowClose && !Authenticated)
            {
                e.Cancel = true;
                return;
            }

            if (!Authenticated)
            {
                DialogResult = DialogResult.Cancel;
            }

            base.OnFormClosing(e);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (SettingsForm.VerifyPassword(passwordTextBox.Text, passwordHash))
            {
                Authenticated = true;
                allowClose = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Incorrect password. Please try again.", "Authentication Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                passwordTextBox.Clear();
                passwordTextBox.Focus();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            Authenticated = false;
            allowClose = true;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = showPasswordCheckBox.Checked ? '\0' : '\u25CF';
        }
    }
}
