using System.Security.Cryptography;
using System.Text;

namespace Daily_Journal
{
    public partial class SettingsForm : Form
    {
        public string JournalName { get; private set; }
        public bool PasswordEnabled { get; private set; }
        public Font SelectedFont { get; private set; }
        private string existingPasswordHash;

        public SettingsForm(string currentName, bool passwordEnabled, string passwordHash, Font currentFont)
        {
            InitializeComponent();
            JournalName = currentName;
            PasswordEnabled = passwordEnabled;
            existingPasswordHash = passwordHash;
            SelectedFont = currentFont;

            journalNameTextBox.Text = currentName;
            enablePasswordCheckBox.Checked = passwordEnabled;
            fontSampleLabel.Font = new Font(currentFont.FontFamily, 11F, currentFont.Style);
            UpdateFontSample();

            if (passwordEnabled)
            {
                currentPasswordLabel.Visible = true;
                currentPasswordTextBox.Visible = true;
            }
        }

        private void UpdateFontSample()
        {
            fontSampleLabel.Text = $"{SelectedFont.Name}, {SelectedFont.Size}pt";
        }

        private void FontButton_Click(object sender, EventArgs e)
        {
            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = SelectedFont;
                fontDialog.ShowColor = false;
                fontDialog.ShowEffects = true;
                fontDialog.MinSize = 8;
                fontDialog.MaxSize = 24;

                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    SelectedFont = fontDialog.Font;
                    fontSampleLabel.Font = new Font(SelectedFont.FontFamily, 11F, SelectedFont.Style);
                    UpdateFontSample();
                }
            }
        }

        private void EnablePasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = enablePasswordCheckBox.Checked;

            if (isChecked)
            {
                if (!string.IsNullOrEmpty(existingPasswordHash))
                {
                    currentPasswordLabel.Visible = true;
                    currentPasswordTextBox.Visible = true;
                    currentPasswordLabel.Text = "Current Password:";
                }
                else
                {
                    currentPasswordLabel.Visible = false;
                    currentPasswordTextBox.Visible = false;
                }

                newPasswordLabel.Visible = true;
                newPasswordTextBox.Visible = true;
                confirmPasswordLabel.Visible = true;
                confirmPasswordTextBox.Visible = true;
                showPasswordCheckBox.Visible = true;

                newPasswordLabel.Text = string.IsNullOrEmpty(existingPasswordHash) ? "Password:" : "New Password:";
            }
            else
            {
                if (!string.IsNullOrEmpty(existingPasswordHash))
                {
                    currentPasswordLabel.Visible = true;
                    currentPasswordTextBox.Visible = true;
                    currentPasswordLabel.Text = "Enter Password to Disable:";
                }

                newPasswordLabel.Visible = false;
                newPasswordTextBox.Visible = false;
                confirmPasswordLabel.Visible = false;
                confirmPasswordTextBox.Visible = false;
                showPasswordCheckBox.Visible = false;
            }
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            char passwordChar = showPasswordCheckBox.Checked ? '\0' : '\u25CF';
            currentPasswordTextBox.PasswordChar = passwordChar;
            newPasswordTextBox.PasswordChar = passwordChar;
            confirmPasswordTextBox.PasswordChar = passwordChar;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(journalNameTextBox.Text))
            {
                MessageBox.Show("Please enter a journal name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            JournalName = journalNameTextBox.Text.Trim();

            if (enablePasswordCheckBox.Checked)
            {
                if (!string.IsNullOrEmpty(existingPasswordHash) &&
                    !VerifyPassword(currentPasswordTextBox.Text, existingPasswordHash))
                {
                    MessageBox.Show("Current password is incorrect.", "Authentication Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(newPasswordTextBox.Text))
                {
                    MessageBox.Show("Please enter a password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (newPasswordTextBox.Text != confirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (newPasswordTextBox.Text.Length < 4)
                {
                    MessageBox.Show("Password must be at least 4 characters long.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PasswordEnabled = true;
                existingPasswordHash = HashPassword(newPasswordTextBox.Text);
            }
            else
            {
                if (!string.IsNullOrEmpty(existingPasswordHash))
                {
                    if (!VerifyPassword(currentPasswordTextBox.Text, existingPasswordHash))
                    {
                        MessageBox.Show("Current password is incorrect.", "Authentication Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                PasswordEnabled = false;
                existingPasswordHash = string.Empty;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public string GetPasswordHash()
        {
            return existingPasswordHash;
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool VerifyPassword(string password, string hash)
        {
            string hashOfInput = HashPassword(password);
            return StringComparer.OrdinalIgnoreCase.Compare(hashOfInput, hash) == 0;
        }
    }
}
