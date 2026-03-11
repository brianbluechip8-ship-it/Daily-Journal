namespace Daily_Journal
{
    partial class PasswordPromptForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            showPasswordCheckBox = new CheckBox();
            loginButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe Script", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(199, 21, 133);
            titleLabel.Location = new Point(60, 30);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(230, 31);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "\U0001F512 Journal Locked";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Segoe UI", 11F);
            passwordLabel.Location = new Point(40, 80);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(251, 20);
            passwordLabel.TabIndex = 1;
            passwordLabel.Text = "Enter password to unlock journal:";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Font = new Font("Segoe UI", 12F);
            passwordTextBox.Location = new Point(40, 110);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '\u25CF';
            passwordTextBox.Size = new Size(270, 29);
            passwordTextBox.TabIndex = 2;
            // 
            // showPasswordCheckBox
            // 
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.Location = new Point(40, 145);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(129, 24);
            showPasswordCheckBox.TabIndex = 5;
            showPasswordCheckBox.Text = "Show Password";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            showPasswordCheckBox.CheckedChanged += ShowPasswordCheckBox_CheckedChanged;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(255, 182, 193);
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(40, 180);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(120, 40);
            loginButton.TabIndex = 3;
            loginButton.Text = "\U0001F513 Unlock";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += LoginButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(221, 160, 221);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(190, 180);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 40);
            cancelButton.TabIndex = 4;
            cancelButton.Text = "\u274C Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // PasswordPromptForm
            // 
            AcceptButton = loginButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 245);
            ClientSize = new Size(350, 250);
            Controls.Add(showPasswordCheckBox);
            Controls.Add(cancelButton);
            Controls.Add(loginButton);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PasswordPromptForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Required";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label titleLabel;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private CheckBox showPasswordCheckBox;
        private Button loginButton;
        private Button cancelButton;
    }
}
