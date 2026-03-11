namespace Daily_Journal
{
    partial class SettingsForm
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
            journalNameLabel = new Label();
            journalNameTextBox = new TextBox();
            fontGroupBox = new GroupBox();
            fontLabel = new Label();
            fontButton = new Button();
            fontSampleLabel = new Label();
            passwordGroupBox = new GroupBox();
            enablePasswordCheckBox = new CheckBox();
            currentPasswordLabel = new Label();
            currentPasswordTextBox = new TextBox();
            newPasswordLabel = new Label();
            newPasswordTextBox = new TextBox();
            confirmPasswordLabel = new Label();
            confirmPasswordTextBox = new TextBox();
            showPasswordCheckBox = new CheckBox();
            saveButton = new Button();
            cancelButton = new Button();
            fontGroupBox.SuspendLayout();
            passwordGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe Script", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(199, 21, 133);
            titleLabel.Location = new Point(120, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(160, 35);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "\u2699\uFE0F Settings";
            // 
            // journalNameLabel
            // 
            journalNameLabel.AutoSize = true;
            journalNameLabel.Font = new Font("Segoe UI", 11F);
            journalNameLabel.Location = new Point(30, 80);
            journalNameLabel.Name = "journalNameLabel";
            journalNameLabel.Size = new Size(109, 20);
            journalNameLabel.TabIndex = 1;
            journalNameLabel.Text = "Journal Name:";
            // 
            // journalNameTextBox
            // 
            journalNameTextBox.Font = new Font("Segoe UI", 11F);
            journalNameTextBox.Location = new Point(30, 105);
            journalNameTextBox.Name = "journalNameTextBox";
            journalNameTextBox.Size = new Size(340, 27);
            journalNameTextBox.TabIndex = 2;
            // 
            // fontGroupBox
            // 
            fontGroupBox.Controls.Add(fontLabel);
            fontGroupBox.Controls.Add(fontButton);
            fontGroupBox.Controls.Add(fontSampleLabel);
            fontGroupBox.Font = new Font("Segoe UI", 11F);
            fontGroupBox.ForeColor = Color.FromArgb(199, 21, 133);
            fontGroupBox.Location = new Point(30, 150);
            fontGroupBox.Name = "fontGroupBox";
            fontGroupBox.Size = new Size(340, 120);
            fontGroupBox.TabIndex = 3;
            fontGroupBox.TabStop = false;
            fontGroupBox.Text = "Font Settings";
            // 
            // fontLabel
            // 
            fontLabel.AutoSize = true;
            fontLabel.ForeColor = Color.Black;
            fontLabel.Location = new Point(15, 30);
            fontLabel.Name = "fontLabel";
            fontLabel.Size = new Size(85, 20);
            fontLabel.TabIndex = 0;
            fontLabel.Text = "Entry Font:";
            // 
            // fontButton
            // 
            fontButton.BackColor = Color.FromArgb(255, 192, 203);
            fontButton.FlatStyle = FlatStyle.Flat;
            fontButton.ForeColor = Color.White;
            fontButton.Location = new Point(15, 55);
            fontButton.Name = "fontButton";
            fontButton.Size = new Size(150, 35);
            fontButton.TabIndex = 1;
            fontButton.Text = "\U0001F520 Choose Font";
            fontButton.UseVisualStyleBackColor = false;
            fontButton.Click += FontButton_Click;
            // 
            // fontSampleLabel
            // 
            fontSampleLabel.ForeColor = Color.Black;
            fontSampleLabel.Location = new Point(175, 55);
            fontSampleLabel.Name = "fontSampleLabel";
            fontSampleLabel.Size = new Size(150, 35);
            fontSampleLabel.TabIndex = 2;
            fontSampleLabel.Text = "Sample Text";
            fontSampleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // passwordGroupBox
            // 
            passwordGroupBox.Controls.Add(enablePasswordCheckBox);
            passwordGroupBox.Controls.Add(currentPasswordLabel);
            passwordGroupBox.Controls.Add(currentPasswordTextBox);
            passwordGroupBox.Controls.Add(newPasswordLabel);
            passwordGroupBox.Controls.Add(newPasswordTextBox);
            passwordGroupBox.Controls.Add(confirmPasswordLabel);
            passwordGroupBox.Controls.Add(confirmPasswordTextBox);
            passwordGroupBox.Controls.Add(showPasswordCheckBox);
            passwordGroupBox.Font = new Font("Segoe UI", 11F);
            passwordGroupBox.ForeColor = Color.FromArgb(199, 21, 133);
            passwordGroupBox.Location = new Point(30, 285);
            passwordGroupBox.Name = "passwordGroupBox";
            passwordGroupBox.Size = new Size(340, 250);
            passwordGroupBox.TabIndex = 4;
            passwordGroupBox.TabStop = false;
            passwordGroupBox.Text = "Password Protection";
            // 
            // enablePasswordCheckBox
            // 
            enablePasswordCheckBox.AutoSize = true;
            enablePasswordCheckBox.ForeColor = Color.Black;
            enablePasswordCheckBox.Location = new Point(15, 30);
            enablePasswordCheckBox.Name = "enablePasswordCheckBox";
            enablePasswordCheckBox.Size = new Size(186, 24);
            enablePasswordCheckBox.TabIndex = 0;
            enablePasswordCheckBox.Text = "Enable Password Lock";
            enablePasswordCheckBox.UseVisualStyleBackColor = true;
            enablePasswordCheckBox.CheckedChanged += EnablePasswordCheckBox_CheckedChanged;
            // 
            // currentPasswordLabel
            // 
            currentPasswordLabel.AutoSize = true;
            currentPasswordLabel.ForeColor = Color.Black;
            currentPasswordLabel.Location = new Point(15, 65);
            currentPasswordLabel.Name = "currentPasswordLabel";
            currentPasswordLabel.Size = new Size(136, 20);
            currentPasswordLabel.TabIndex = 1;
            currentPasswordLabel.Text = "Current Password:";
            currentPasswordLabel.Visible = false;
            // 
            // currentPasswordTextBox
            // 
            currentPasswordTextBox.Location = new Point(15, 90);
            currentPasswordTextBox.Name = "currentPasswordTextBox";
            currentPasswordTextBox.PasswordChar = '\u25CF';
            currentPasswordTextBox.Size = new Size(310, 27);
            currentPasswordTextBox.TabIndex = 2;
            currentPasswordTextBox.Visible = false;
            // 
            // newPasswordLabel
            // 
            newPasswordLabel.AutoSize = true;
            newPasswordLabel.ForeColor = Color.Black;
            newPasswordLabel.Location = new Point(15, 130);
            newPasswordLabel.Name = "newPasswordLabel";
            newPasswordLabel.Size = new Size(112, 20);
            newPasswordLabel.TabIndex = 3;
            newPasswordLabel.Text = "New Password:";
            newPasswordLabel.Visible = false;
            // 
            // newPasswordTextBox
            // 
            newPasswordTextBox.Location = new Point(15, 155);
            newPasswordTextBox.Name = "newPasswordTextBox";
            newPasswordTextBox.PasswordChar = '\u25CF';
            newPasswordTextBox.Size = new Size(310, 27);
            newPasswordTextBox.TabIndex = 4;
            newPasswordTextBox.Visible = false;
            // 
            // confirmPasswordLabel
            // 
            confirmPasswordLabel.AutoSize = true;
            confirmPasswordLabel.ForeColor = Color.Black;
            confirmPasswordLabel.Location = new Point(15, 190);
            confirmPasswordLabel.Name = "confirmPasswordLabel";
            confirmPasswordLabel.Size = new Size(133, 20);
            confirmPasswordLabel.TabIndex = 5;
            confirmPasswordLabel.Text = "Confirm Password:";
            confirmPasswordLabel.Visible = false;
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Location = new Point(15, 215);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.PasswordChar = '\u25CF';
            confirmPasswordTextBox.Size = new Size(310, 27);
            confirmPasswordTextBox.TabIndex = 6;
            confirmPasswordTextBox.Visible = false;
            // 
            // showPasswordCheckBox
            // 
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.Location = new Point(15, 250);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(138, 24);
            showPasswordCheckBox.TabIndex = 7;
            showPasswordCheckBox.Text = "Show Passwords";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            showPasswordCheckBox.CheckedChanged += ShowPasswordCheckBox_CheckedChanged;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(255, 182, 193);
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(80, 590);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(120, 45);
            saveButton.TabIndex = 5;
            saveButton.Text = "\U0001F4BE Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += SaveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(221, 160, 221);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(220, 590);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 45);
            cancelButton.TabIndex = 6;
            cancelButton.Text = "\u274C Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 245);
            ClientSize = new Size(400, 660);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            Controls.Add(passwordGroupBox);
            Controls.Add(fontGroupBox);
            Controls.Add(journalNameTextBox);
            Controls.Add(journalNameLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Journal Settings";
            fontGroupBox.ResumeLayout(false);
            fontGroupBox.PerformLayout();
            passwordGroupBox.ResumeLayout(false);
            passwordGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label titleLabel;
        private Label journalNameLabel;
        private TextBox journalNameTextBox;
        private GroupBox fontGroupBox;
        private Label fontLabel;
        private Button fontButton;
        private Label fontSampleLabel;
        private GroupBox passwordGroupBox;
        private CheckBox enablePasswordCheckBox;
        private Label currentPasswordLabel;
        private TextBox currentPasswordTextBox;
        private Label newPasswordLabel;
        private TextBox newPasswordTextBox;
        private Label confirmPasswordLabel;
        private TextBox confirmPasswordTextBox;
        private CheckBox showPasswordCheckBox;
        private Button saveButton;
        private Button cancelButton;
    }
}
