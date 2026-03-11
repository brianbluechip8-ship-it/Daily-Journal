namespace Daily_Journal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            titleLabel = new Label();
            datePicker = new DateTimePicker();
            entryTabControl = new TabControl();
            entryTextBox = new RichTextBox();
            tabContextMenuStrip = new ContextMenuStrip(components);
            renameTabMenuItem = new ToolStripMenuItem();
            contextMenuStrip = new ContextMenuStrip(components);
            contextChangeFontMenuItem = new ToolStripMenuItem();
            contextSeparator1 = new ToolStripSeparator();
            contextAddEmojiMenuItem = new ToolStripMenuItem();
            contextAddPictureMenuItem = new ToolStripMenuItem();
            contextSeparator2 = new ToolStripSeparator();
            contextSaveMenuItem = new ToolStripMenuItem();
            contextPrintMenuItem = new ToolStripMenuItem();
            saveButton = new Button();
            loadButton = new Button();
            newEntryButton = new Button();
            statusLabel = new Label();
            menuStrip = new MenuStrip();
            fileMenuItem = new ToolStripMenuItem();
            newMenuItem = new ToolStripMenuItem();
            openMenuItem = new ToolStripMenuItem();
            saveMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            printSetupMenuItem = new ToolStripMenuItem();
            printMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            settingsMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            exitMenuItem = new ToolStripMenuItem();
            insertMenuItem = new ToolStripMenuItem();
            pictureMenuItem = new ToolStripMenuItem();
            emojiMenuItem = new ToolStripMenuItem();
            addPictureButton = new Button();
            addEmojiButton = new Button();
            tabContextMenuStrip.SuspendLayout();
            contextMenuStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenuItem, insertMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(800, 24);
            menuStrip.TabIndex = 7;
            menuStrip.Text = "menuStrip1";
            // 
            // fileMenuItem
            // 
            fileMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newMenuItem, openMenuItem, saveMenuItem, toolStripSeparator1, printSetupMenuItem, printMenuItem, toolStripSeparator2, settingsMenuItem, toolStripSeparator3, exitMenuItem });
            fileMenuItem.Name = "fileMenuItem";
            fileMenuItem.Size = new Size(37, 20);
            fileMenuItem.Text = "&File";
            // 
            // newMenuItem
            // 
            newMenuItem.Name = "newMenuItem";
            newMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newMenuItem.Size = new Size(180, 22);
            newMenuItem.Text = "&New Entry";
            newMenuItem.Click += NewMenuItem_Click;
            // 
            // openMenuItem
            // 
            openMenuItem.Name = "openMenuItem";
            openMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openMenuItem.Size = new Size(180, 22);
            openMenuItem.Text = "&Open Entry";
            openMenuItem.Click += OpenMenuItem_Click;
            // 
            // saveMenuItem
            // 
            saveMenuItem.Name = "saveMenuItem";
            saveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveMenuItem.Size = new Size(180, 22);
            saveMenuItem.Text = "&Save Entry";
            saveMenuItem.Click += SaveMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // printSetupMenuItem
            // 
            printSetupMenuItem.Name = "printSetupMenuItem";
            printSetupMenuItem.Size = new Size(180, 22);
            printSetupMenuItem.Text = "Print Set&up...";
            printSetupMenuItem.Click += PrintSetupMenuItem_Click;
            // 
            // printMenuItem
            // 
            printMenuItem.Name = "printMenuItem";
            printMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            printMenuItem.Size = new Size(180, 22);
            printMenuItem.Text = "&Print...";
            printMenuItem.Click += PrintMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(177, 6);
            // 
            // settingsMenuItem
            // 
            settingsMenuItem.Name = "settingsMenuItem";
            settingsMenuItem.Size = new Size(180, 22);
            settingsMenuItem.Text = "Se&ttings...";
            settingsMenuItem.Click += SettingsMenuItem_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(177, 6);
            // 
            // exitMenuItem
            // 
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Size = new Size(180, 22);
            exitMenuItem.Text = "E&xit";
            exitMenuItem.Click += ExitMenuItem_Click;
            // 
            // insertMenuItem
            // 
            insertMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pictureMenuItem, emojiMenuItem });
            insertMenuItem.Name = "insertMenuItem";
            insertMenuItem.Size = new Size(48, 20);
            insertMenuItem.Text = "&Insert";
            // 
            // pictureMenuItem
            // 
            pictureMenuItem.Name = "pictureMenuItem";
            pictureMenuItem.ShortcutKeys = Keys.Control | Keys.I;
            pictureMenuItem.Size = new Size(180, 22);
            pictureMenuItem.Text = "&Picture...";
            pictureMenuItem.Click += PictureMenuItem_Click;
            // 
            // emojiMenuItem
            // 
            emojiMenuItem.Name = "emojiMenuItem";
            emojiMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            emojiMenuItem.Size = new Size(180, 22);
            emojiMenuItem.Text = "&Emoji...";
            emojiMenuItem.Click += EmojiMenuItem_Click;
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top;
            titleLabel.Font = new Font("Segoe Script", 24F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(199, 21, 133);
            titleLabel.Location = new Point(0, 35);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 53);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "\u2728 My Daily Journal \u2728";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // datePicker
            // 
            datePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            datePicker.CalendarFont = new Font("Segoe UI", 12F);
            datePicker.Font = new Font("Segoe UI", 12F);
            datePicker.Format = DateTimePickerFormat.Long;
            datePicker.Location = new Point(50, 105);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(700, 29);
            datePicker.TabIndex = 1;
            datePicker.ValueChanged += DatePicker_ValueChanged;
            // 
            // entryTabControl
            // 
            entryTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            entryTabControl.Location = new Point(50, 145);
            entryTabControl.Name = "entryTabControl";
            entryTabControl.SelectedIndex = 0;
            entryTabControl.Size = new Size(700, 290);
            entryTabControl.TabIndex = 2;
            entryTabControl.MouseDown += EntryTabControl_MouseDown;
            entryTabControl.SelectedIndexChanged += EntryTabControl_SelectedIndexChanged;
            // 
            // entryTextBox
            // 
            entryTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            entryTextBox.BackColor = Color.FromArgb(255, 240, 245);
            entryTextBox.ContextMenuStrip = contextMenuStrip;
            entryTextBox.Dock = DockStyle.Fill;
            entryTextBox.Font = new Font("Segoe UI", 12F);
            entryTextBox.Location = new Point(3, 3);
            entryTextBox.Name = "entryTextBox";
            entryTextBox.Size = new Size(686, 256);
            entryTextBox.TabIndex = 0;
            entryTextBox.Text = "";
            // 
            // addPictureButton
            // 
            addPictureButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addPictureButton.BackColor = Color.FromArgb(255, 192, 203);
            addPictureButton.FlatStyle = FlatStyle.Flat;
            addPictureButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            addPictureButton.ForeColor = Color.White;
            addPictureButton.Location = new Point(50, 445);
            addPictureButton.Name = "addPictureButton";
            addPictureButton.Size = new Size(120, 40);
            addPictureButton.TabIndex = 8;
            addPictureButton.Text = "🖼️ Picture";
            addPictureButton.UseVisualStyleBackColor = false;
            addPictureButton.Click += AddPictureButton_Click;
            // 
            // addEmojiButton
            // 
            addEmojiButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addEmojiButton.BackColor = Color.FromArgb(255, 192, 203);
            addEmojiButton.FlatStyle = FlatStyle.Flat;
            addEmojiButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            addEmojiButton.ForeColor = Color.White;
            addEmojiButton.Location = new Point(180, 445);
            addEmojiButton.Name = "addEmojiButton";
            addEmojiButton.Size = new Size(120, 40);
            addEmojiButton.TabIndex = 9;
            addEmojiButton.Text = "😊 Emoji";
            addEmojiButton.UseVisualStyleBackColor = false;
            addEmojiButton.Click += AddEmojiButton_Click;
            // 
            // saveButton
            // 
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            saveButton.BackColor = Color.FromArgb(255, 182, 193);
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(50, 495);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(150, 50);
            saveButton.TabIndex = 3;
            saveButton.Text = "💾 Save Entry";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += SaveButton_Click;
            // 
            // loadButton
            // 
            loadButton.Anchor = AnchorStyles.Bottom;
            loadButton.BackColor = Color.FromArgb(221, 160, 221);
            loadButton.FlatStyle = FlatStyle.Flat;
            loadButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            loadButton.ForeColor = Color.White;
            loadButton.Location = new Point(325, 495);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(150, 50);
            loadButton.TabIndex = 4;
            loadButton.Text = "📖 Load Entry";
            loadButton.UseVisualStyleBackColor = false;
            loadButton.Click += LoadButton_Click;
            // 
            // newEntryButton
            // 
            newEntryButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            newEntryButton.BackColor = Color.FromArgb(218, 112, 214);
            newEntryButton.FlatStyle = FlatStyle.Flat;
            newEntryButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            newEntryButton.ForeColor = Color.White;
            newEntryButton.Location = new Point(600, 495);
            newEntryButton.Name = "newEntryButton";
            newEntryButton.Size = new Size(150, 50);
            newEntryButton.TabIndex = 5;
            newEntryButton.Text = "✨ New Entry";
            newEntryButton.UseVisualStyleBackColor = false;
            newEntryButton.Click += NewEntryButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            statusLabel.ForeColor = Color.FromArgb(199, 21, 133);
            statusLabel.Location = new Point(50, 560);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(0, 19);
            statusLabel.TabIndex = 6;
            // 
            // tabContextMenuStrip
            // 
            tabContextMenuStrip.Items.AddRange(new ToolStripItem[] { renameTabMenuItem });
            tabContextMenuStrip.Name = "tabContextMenuStrip";
            tabContextMenuStrip.Size = new Size(181, 26);
            // 
            // renameTabMenuItem
            // 
            renameTabMenuItem.Name = "renameTabMenuItem";
            renameTabMenuItem.Size = new Size(180, 22);
            renameTabMenuItem.Text = "\u270F\uFE0F Rename Tab...";
            renameTabMenuItem.Click += RenameTabMenuItem_Click;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { contextChangeFontMenuItem, contextSeparator1, contextAddEmojiMenuItem, contextAddPictureMenuItem, contextSeparator2, contextSaveMenuItem, contextPrintMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(181, 126);
            // 
            // contextChangeFontMenuItem
            // 
            contextChangeFontMenuItem.Name = "contextChangeFontMenuItem";
            contextChangeFontMenuItem.Size = new Size(180, 22);
            contextChangeFontMenuItem.Text = "\U0001F520 Change Font...";
            contextChangeFontMenuItem.Click += ContextChangeFontMenuItem_Click;
            // 
            // contextSeparator1
            // 
            contextSeparator1.Name = "contextSeparator1";
            contextSeparator1.Size = new Size(177, 6);
            // 
            // contextAddEmojiMenuItem
            // 
            contextAddEmojiMenuItem.Name = "contextAddEmojiMenuItem";
            contextAddEmojiMenuItem.Size = new Size(180, 22);
            contextAddEmojiMenuItem.Text = "\U0001F60A Add Emoji...";
            contextAddEmojiMenuItem.Click += ContextAddEmojiMenuItem_Click;
            // 
            // contextAddPictureMenuItem
            // 
            contextAddPictureMenuItem.Name = "contextAddPictureMenuItem";
            contextAddPictureMenuItem.Size = new Size(180, 22);
            contextAddPictureMenuItem.Text = "\U0001F5BC\uFE0F Add Picture...";
            contextAddPictureMenuItem.Click += ContextAddPictureMenuItem_Click;
            // 
            // contextSeparator2
            // 
            contextSeparator2.Name = "contextSeparator2";
            contextSeparator2.Size = new Size(177, 6);
            // 
            // contextSaveMenuItem
            // 
            contextSaveMenuItem.Name = "contextSaveMenuItem";
            contextSaveMenuItem.Size = new Size(180, 22);
            contextSaveMenuItem.Text = "\U0001F4BE Save Entry";
            contextSaveMenuItem.Click += ContextSaveMenuItem_Click;
            // 
            // contextPrintMenuItem
            // 
            contextPrintMenuItem.Name = "contextPrintMenuItem";
            contextPrintMenuItem.Size = new Size(180, 22);
            contextPrintMenuItem.Text = "\U0001F5A8\uFE0F Print...";
            contextPrintMenuItem.Click += ContextPrintMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 228, 225);
            ClientSize = new Size(800, 610);
            Controls.Add(addEmojiButton);
            Controls.Add(addPictureButton);
            Controls.Add(statusLabel);
            Controls.Add(newEntryButton);
            Controls.Add(loadButton);
            Controls.Add(saveButton);
            Controls.Add(entryTabControl);
            Controls.Add(datePicker);
            Controls.Add(titleLabel);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(816, 649);
            Name = "Form1";
            Text = "My Daily Journal";
            Load += Form1_Load;
            Resize += Form1_Resize;
            tabContextMenuStrip.ResumeLayout(false);
            contextMenuStrip.ResumeLayout(false);
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private DateTimePicker datePicker;
        private TabControl entryTabControl;
        private RichTextBox entryTextBox;
        private ContextMenuStrip tabContextMenuStrip;
        private ToolStripMenuItem renameTabMenuItem;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem contextChangeFontMenuItem;
        private ToolStripSeparator contextSeparator1;
        private ToolStripMenuItem contextAddEmojiMenuItem;
        private ToolStripMenuItem contextAddPictureMenuItem;
        private ToolStripSeparator contextSeparator2;
        private ToolStripMenuItem contextSaveMenuItem;
        private ToolStripMenuItem contextPrintMenuItem;
        private Button saveButton;
        private Button loadButton;
        private Button newEntryButton;
        private Label statusLabel;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenuItem;
        private ToolStripMenuItem newMenuItem;
        private ToolStripMenuItem openMenuItem;
        private ToolStripMenuItem saveMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem printSetupMenuItem;
        private ToolStripMenuItem printMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem settingsMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem exitMenuItem;
        private ToolStripMenuItem insertMenuItem;
        private ToolStripMenuItem pictureMenuItem;
        private ToolStripMenuItem emojiMenuItem;
        private Button addPictureButton;
        private Button addEmojiButton;
    }
}
