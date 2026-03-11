using System.Text.Json;
using System.Drawing.Printing;

namespace Daily_Journal
{
    public partial class Form1 : Form
    {
        private string currentJournalName = "My Daily Journal";
        private bool isPasswordEnabled = false;
        private string passwordHash = string.Empty;
        private Font entryFont = new Font("Segoe UI", 12F);
        private Dictionary<string, Dictionary<string, List<TabData>>> journalData = new Dictionary<string, Dictionary<string, List<TabData>>>();
        private PrintDocument printDocument;
        private string printContent = string.Empty;

        public Form1()
        {
            InitializeComponent();
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDefaultTab();
            LoadSettings();
            ApplyFontToAllTabs();
        }

        private void CreateDefaultTab()
        {
            if (entryTabControl.TabPages.Count == 0)
            {
                TabPage tabPage = new TabPage("Entry 1");
                RichTextBox richTextBox = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    Font = entryFont,
                    BackColor = Color.FromArgb(255, 240, 245),
                    ContextMenuStrip = contextMenuStrip
                };
                tabPage.Controls.Add(richTextBox);
                entryTabControl.TabPages.Add(tabPage);
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            titleLabel.Location = new Point((this.ClientSize.Width - titleLabel.Width) / 2, titleLabel.Location.Y);
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadEntriesForDate(datePicker.Value);
        }

        private void EntryTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tab changed
        }

        private void EntryTabControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                for (int i = 0; i < entryTabControl.TabPages.Count; i++)
                {
                    Rectangle tabRect = entryTabControl.GetTabRect(i);
                    if (tabRect.Contains(e.Location))
                    {
                        entryTabControl.SelectedIndex = i;
                        tabContextMenuStrip.Show(entryTabControl, e.Location);
                        break;
                    }
                }
            }
        }

        private void RenameTabMenuItem_Click(object sender, EventArgs e)
        {
            if (entryTabControl.SelectedTab != null)
            {
                string currentName = entryTabControl.SelectedTab.Text;
                string newName = PromptForInput("Rename Tab", "Enter new tab name:", currentName);

                if (!string.IsNullOrWhiteSpace(newName))
                {
                    entryTabControl.SelectedTab.Text = newName;
                    ShowStatus($"Tab renamed to '{newName}'");
                }
            }
        }

        private void NewEntryButton_Click(object sender, EventArgs e)
        {
            CreateNewTab();
        }

        private void NewMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewTab();
        }

        private void CreateNewTab()
        {
            int newTabNumber = entryTabControl.TabPages.Count + 1;
            TabPage tabPage = new TabPage($"Entry {newTabNumber}");
            RichTextBox richTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = entryFont,
                BackColor = Color.FromArgb(255, 240, 245),
                ContextMenuStrip = contextMenuStrip
            };
            tabPage.Controls.Add(richTextBox);
            entryTabControl.TabPages.Add(tabPage);
            entryTabControl.SelectedTab = tabPage;
            ShowStatus($"New entry tab created");
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            SaveCurrentEntries();
        }

        private void SaveMenuItem_Click(object sender, EventArgs e)
        {
            SaveCurrentEntries();
        }

        private void ContextSaveMenuItem_Click(object sender, EventArgs e)
        {
            SaveCurrentEntries();
        }

        private void SaveCurrentEntries()
        {
            string dateKey = datePicker.Value.ToString("yyyy-MM-dd");

            if (!journalData.ContainsKey(dateKey))
            {
                journalData[dateKey] = new Dictionary<string, List<TabData>>();
            }

            if (!journalData[dateKey].ContainsKey("tabs"))
            {
                journalData[dateKey]["tabs"] = new List<TabData>();
            }

            List<TabData> tabs = new List<TabData>();
            foreach (TabPage tabPage in entryTabControl.TabPages)
            {
                if (tabPage.Controls.Count > 0 && tabPage.Controls[0] is RichTextBox rtb)
                {
                    tabs.Add(new TabData
                    {
                        TabName = tabPage.Text,
                        Content = rtb.Rtf ?? string.Empty
                    });
                }
            }

            journalData[dateKey]["tabs"] = tabs;
            SaveJournalToFile();
            ShowStatus($"Entries saved for {datePicker.Value.ToLongDateString()}");
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            LoadEntriesForDate(datePicker.Value);
        }

        private void OpenMenuItem_Click(object sender, EventArgs e)
        {
            LoadEntriesForDate(datePicker.Value);
        }

        private void LoadEntriesForDate(DateTime date)
        {
            string dateKey = date.ToString("yyyy-MM-dd");

            entryTabControl.TabPages.Clear();

            if (journalData.ContainsKey(dateKey) && journalData[dateKey].ContainsKey("tabs"))
            {
                List<TabData> tabs = journalData[dateKey]["tabs"];
                foreach (var tabData in tabs)
                {
                    TabPage tabPage = new TabPage(tabData.TabName);
                    RichTextBox richTextBox = new RichTextBox
                    {
                        Dock = DockStyle.Fill,
                        Font = entryFont,
                        BackColor = Color.FromArgb(255, 240, 245),
                        ContextMenuStrip = contextMenuStrip,
                        Rtf = tabData.Content
                    };
                    tabPage.Controls.Add(richTextBox);
                    entryTabControl.TabPages.Add(tabPage);
                }
                ShowStatus($"Entries loaded for {date.ToLongDateString()}");
            }
            else
            {
                CreateDefaultTab();
                ShowStatus($"No entries found for {date.ToLongDateString()}");
            }
        }

        private void AddPictureButton_Click(object sender, EventArgs e)
        {
            InsertPicture();
        }

        private void PictureMenuItem_Click(object sender, EventArgs e)
        {
            InsertPicture();
        }

        private void ContextAddPictureMenuItem_Click(object sender, EventArgs e)
        {
            InsertPicture();
        }

        private void InsertPicture()
        {
            if (entryTabControl.SelectedTab?.Controls[0] is RichTextBox rtb)
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                    openFileDialog.Title = "Select an Image";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            Image img = Image.FromFile(openFileDialog.FileName);
                            Clipboard.SetImage(img);
                            rtb.Paste();
                            ShowStatus("Picture added to entry");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void AddEmojiButton_Click(object sender, EventArgs e)
        {
            ShowEmojiPicker();
        }

        private void EmojiMenuItem_Click(object sender, EventArgs e)
        {
            ShowEmojiPicker();
        }

        private void ContextAddEmojiMenuItem_Click(object sender, EventArgs e)
        {
            ShowEmojiPicker();
        }

        private void ShowEmojiPicker()
        {
            if (entryTabControl.SelectedTab?.Controls[0] is RichTextBox rtb)
            {
                Form emojiForm = new Form
                {
                    Text = "Select Emoji",
                    Size = new Size(500, 400),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.FromArgb(255, 240, 245)
                };

                FlowLayoutPanel flowPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Padding = new Padding(10)
                };

                string[] emojiCategories = EmojiHelper.GetAllEmojis();
                foreach (string emoji in emojiCategories)
                {
                    Button emojiButton = new Button
                    {
                        Text = emoji,
                        Font = new Font("Segoe UI Emoji", 20F),
                        Size = new Size(60, 60),
                        Margin = new Padding(5),
                        BackColor = Color.FromArgb(255, 192, 203),
                        FlatStyle = FlatStyle.Flat
                    };
                    emojiButton.Click += (s, e) =>
                    {
                        rtb.SelectedText = emoji;
                        emojiForm.Close();
                    };
                    flowPanel.Controls.Add(emojiButton);
                }

                emojiForm.Controls.Add(flowPanel);
                emojiForm.ShowDialog(this);
                ShowStatus("Emoji added to entry");
            }
        }

        private void ContextChangeFontMenuItem_Click(object sender, EventArgs e)
        {
            ChangeFont();
        }

        private void ChangeFont()
        {
            if (entryTabControl.SelectedTab?.Controls[0] is RichTextBox rtb)
            {
                using (FontDialog fontDialog = new FontDialog())
                {
                    fontDialog.Font = rtb.SelectionFont ?? entryFont;
                    fontDialog.ShowColor = false;

                    if (fontDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (rtb.SelectionLength > 0)
                        {
                            rtb.SelectionFont = fontDialog.Font;
                        }
                        else
                        {
                            rtb.SelectionFont = fontDialog.Font;
                        }
                        ShowStatus("Font changed");
                    }
                }
            }
        }

        private void PrintSetupMenuItem_Click(object sender, EventArgs e)
        {
            using (PageSetupDialog pageSetupDialog = new PageSetupDialog())
            {
                pageSetupDialog.Document = printDocument;
                pageSetupDialog.ShowDialog();
            }
        }

        private void PrintMenuItem_Click(object sender, EventArgs e)
        {
            PrintCurrentEntry();
        }

        private void ContextPrintMenuItem_Click(object sender, EventArgs e)
        {
            PrintCurrentEntry();
        }

        private void PrintCurrentEntry()
        {
            if (entryTabControl.SelectedTab?.Controls[0] is RichTextBox rtb)
            {
                printContent = rtb.Text;

                using (PrintDialog printDialog = new PrintDialog())
                {
                    printDialog.Document = printDocument;

                    if (printDialog.ShowDialog() == DialogResult.OK)
                    {
                        printDocument.Print();
                        ShowStatus("Entry printed");
                    }
                }
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics is null)
            {
                e.HasMorePages = false;
                return;
            }

            Font printFont = new Font("Arial", 12);
            float yPos = 100;
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;

            e.Graphics.DrawString($"{currentJournalName}", new Font("Arial", 16, FontStyle.Bold),
                Brushes.Black, leftMargin, topMargin);

            yPos = topMargin + 40;
            e.Graphics.DrawString($"Date: {datePicker.Value.ToLongDateString()}", printFont,
                Brushes.Black, leftMargin, yPos);

            yPos += 40;
            string[] lines = printContent.Split('\n');
            foreach (string line in lines)
            {
                if (yPos + printFont.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
                e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos);
                yPos += printFont.GetHeight(e.Graphics);
            }

            e.HasMorePages = false;
        }

        private void SettingsMenuItem_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm(currentJournalName, isPasswordEnabled, passwordHash, entryFont);

            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                currentJournalName = settingsForm.JournalName;
                isPasswordEnabled = settingsForm.PasswordEnabled;
                passwordHash = settingsForm.GetPasswordHash();
                entryFont = settingsForm.SelectedFont;
                
                titleLabel.Text = $"\u2728 {currentJournalName} \u2728";
                ApplyFontToAllTabs();
                SaveSettings();
                ShowStatus("Settings updated");
            }
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ApplyFontToAllTabs()
        {
            foreach (TabPage tabPage in entryTabControl.TabPages)
            {
                if (tabPage.Controls[0] is RichTextBox rtb)
                {
                    rtb.Font = entryFont;
                }
            }
        }

        private void SaveSettings()
        {
            var settings = new
            {
                JournalName = currentJournalName,
                PasswordEnabled = isPasswordEnabled,
                PasswordHash = passwordHash,
                FontName = entryFont.Name,
                FontSize = entryFont.Size,
                FontStyle = (int)entryFont.Style
            };

            string settingsJson = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("journal_settings.json", settingsJson);
        }

        private void LoadSettings()
        {
            if (File.Exists("journal_settings.json"))
            {
                try
                {
                    string settingsJson = File.ReadAllText("journal_settings.json");
                    using (JsonDocument doc = JsonDocument.Parse(settingsJson))
                    {
                        JsonElement root = doc.RootElement;
                        currentJournalName = root.GetProperty("JournalName").GetString() ?? "My Daily Journal";
                        isPasswordEnabled = root.GetProperty("PasswordEnabled").GetBoolean();
                        passwordHash = root.GetProperty("PasswordHash").GetString() ?? string.Empty;

                        string fontName = root.GetProperty("FontName").GetString() ?? "Segoe UI";
                        float fontSize = root.GetProperty("FontSize").GetSingle();
                        FontStyle fontStyle = (FontStyle)root.GetProperty("FontStyle").GetInt32();
                        
                        entryFont = new Font(fontName, fontSize, fontStyle);
                        titleLabel.Text = $"\u2728 {currentJournalName} \u2728";
                        
                        if (isPasswordEnabled)
                        {
                            PasswordPromptForm passwordForm = new PasswordPromptForm(passwordHash);
                            if (passwordForm.ShowDialog() != DialogResult.OK)
                            {
                                Environment.Exit(0);
                            }
                        }
                    }
                }
                catch
                {
                    // Use default settings if loading fails
                }
            }

            LoadJournalFromFile();
        }

        private void SaveJournalToFile()
        {
            try
            {
                string journalJson = JsonSerializer.Serialize(journalData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("journal_data.json", journalJson);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving journal: {ex.Message}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadJournalFromFile()
        {
            if (File.Exists("journal_data.json"))
            {
                try
                {
                    string journalJson = File.ReadAllText("journal_data.json");
                    journalData = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, List<TabData>>>>(journalJson)
                        ?? new Dictionary<string, Dictionary<string, List<TabData>>>();
                }
                catch
                {
                    journalData = new Dictionary<string, Dictionary<string, List<TabData>>>();
                }
            }
        }

        private void ShowStatus(string message)
        {
            statusLabel.Text = message;
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 3000 };
            timer.Tick += (s, e) =>
            {
                statusLabel.Text = string.Empty;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private string PromptForInput(string title, string prompt, string defaultValue = "")
        {
            Form inputForm = new Form
            {
                Text = title,
                Size = new Size(400, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(255, 240, 245)
            };

            Label label = new Label
            {
                Text = prompt,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F)
            };

            TextBox textBox = new TextBox
            {
                Text = defaultValue,
                Location = new Point(20, 50),
                Size = new Size(340, 25),
                Font = new Font("Segoe UI", 10F)
            };

            Button okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(200, 80),
                Size = new Size(75, 30),
                BackColor = Color.FromArgb(255, 182, 193),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White
            };

            Button cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(285, 80),
                Size = new Size(75, 30),
                BackColor = Color.FromArgb(221, 160, 221),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White
            };

            inputForm.Controls.AddRange(new Control[] { label, textBox, okButton, cancelButton });
            inputForm.AcceptButton = okButton;
            inputForm.CancelButton = cancelButton;

            return inputForm.ShowDialog() == DialogResult.OK ? textBox.Text : defaultValue;
        }
    }

    public class TabData
    {
        public string TabName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
