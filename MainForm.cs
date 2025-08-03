using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileNameShortener
{
    public partial class MainForm : Form
    {
        private TextBox directoryTextBox;
        private Button browseButton;
        private NumericUpDown maxLengthNumeric;
        private CheckBox truncateCheckBox;
        private CheckBox removeSpacesCheckBox;
        private CheckBox removeSpecialCheckBox;
        private CheckBox numberFilesCheckBox;
        private CheckBox createBackupCheckBox;
        private CheckBox caseConversionCheckBox;
        private ComboBox caseConversionComboBox;
        private CheckBox musicMetadataCheckBox;
        private Button processButton;
        private Button undoButton;
        private Button darkModeButton;
        private TextBox logTextBox;
        private ProgressBar progressBar;
        private Label statusLabel;
        private List<(string oldPath, string newPath)> lastOperationLog;
        private bool isDarkMode = false;

        public MainForm()
        {
            lastOperationLog = new List<(string oldPath, string newPath)>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "File Name Shortener";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(500, 400);

            // Directory selection
            var directoryLabel = new Label
            {
                Text = "Directory:",
                Location = new Point(12, 15),
                Size = new Size(70, 23),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(directoryLabel);

            directoryTextBox = new TextBox
            {
                Location = new Point(88, 12),
                Size = new Size(400, 23),
                Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };
            this.Controls.Add(directoryTextBox);

            browseButton = new Button
            {
                Text = "Browse",
                Location = new Point(494, 11),
                Size = new Size(75, 25)
            };
            browseButton.Click += BrowseButton_Click;
            this.Controls.Add(browseButton);

            // Options group
            var optionsGroup = new GroupBox
            {
                Text = "Options",
                Location = new Point(12, 50),
                Size = new Size(557, 195)
            };
            this.Controls.Add(optionsGroup);

            truncateCheckBox = new CheckBox
            {
                Text = "Truncate file names",
                Location = new Point(15, 25),
                Size = new Size(150, 20),
                Checked = true
            };
            optionsGroup.Controls.Add(truncateCheckBox);

            var maxLengthLabel = new Label
            {
                Text = "Max length:",
                Location = new Point(180, 25),
                Size = new Size(80, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            optionsGroup.Controls.Add(maxLengthLabel);

            maxLengthNumeric = new NumericUpDown
            {
                Location = new Point(265, 23),
                Size = new Size(60, 23),
                Minimum = 5,
                Maximum = 200,
                Value = 50
            };
            optionsGroup.Controls.Add(maxLengthNumeric);           
 removeSpacesCheckBox = new CheckBox
            {
                Text = "Replace spaces with underscores",
                Location = new Point(15, 50),
                Size = new Size(220, 20),
                Checked = true
            };
            optionsGroup.Controls.Add(removeSpacesCheckBox);

            removeSpecialCheckBox = new CheckBox
            {
                Text = "Remove special characters",
                Location = new Point(15, 75),
                Size = new Size(200, 20),
                Checked = true
            };
            optionsGroup.Controls.Add(removeSpecialCheckBox);

            numberFilesCheckBox = new CheckBox
            {
                Text = "Add sequential numbers (001_, 002_, etc.)",
                Location = new Point(250, 50),
                Size = new Size(280, 20)
            };
            optionsGroup.Controls.Add(numberFilesCheckBox);

            createBackupCheckBox = new CheckBox
            {
                Text = "Create backup copies before renaming",
                Location = new Point(15, 100),
                Size = new Size(250, 20),
                Checked = false
            };
            optionsGroup.Controls.Add(createBackupCheckBox);

            caseConversionCheckBox = new CheckBox
            {
                Text = "Convert case:",
                Location = new Point(15, 125),
                Size = new Size(100, 20),
                Checked = false
            };
            optionsGroup.Controls.Add(caseConversionCheckBox);

            caseConversionComboBox = new ComboBox
            {
                Location = new Point(120, 123),
                Size = new Size(120, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Enabled = false
            };
            caseConversionComboBox.Items.AddRange(new[] { "lowercase", "UPPERCASE", "Title Case", "camelCase" });
            caseConversionComboBox.SelectedIndex = 0;
            caseConversionCheckBox.CheckedChanged += (s, e) => caseConversionComboBox.Enabled = caseConversionCheckBox.Checked;
            optionsGroup.Controls.Add(caseConversionComboBox);

            musicMetadataCheckBox = new CheckBox
            {
                Text = "Extract music metadata (Artist - Title)",
                Location = new Point(250, 75),
                Size = new Size(280, 20),
                Checked = false
            };
            optionsGroup.Controls.Add(musicMetadataCheckBox);

            // Process button
            processButton = new Button
            {
                Text = "Process Files",
                Location = new Point(12, 260),
                Size = new Size(100, 30),
                BackColor = Color.LightBlue
            };
            processButton.Click += ProcessButton_Click;
            this.Controls.Add(processButton);

            // Undo button
            undoButton = new Button
            {
                Text = "Undo Last Operation",
                Location = new Point(125, 260),
                Size = new Size(130, 30),
                BackColor = Color.LightCoral,
                Enabled = false
            };
            undoButton.Click += UndoButton_Click;
            this.Controls.Add(undoButton);

            // Dark mode button
            darkModeButton = new Button
            {
                Text = "🌙 Dark Mode",
                Location = new Point(270, 260),
                Size = new Size(100, 30),
                BackColor = Color.LightGray
            };
            darkModeButton.Click += DarkModeButton_Click;
            this.Controls.Add(darkModeButton);

            // Progress bar
            progressBar = new ProgressBar
            {
                Location = new Point(385, 265),
                Size = new Size(150, 20),
                Visible = false
            };
            this.Controls.Add(progressBar);

            // Status label
            statusLabel = new Label
            {
                Text = "Ready",
                Location = new Point(545, 270),
                Size = new Size(89, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(statusLabel);

            // Log text box
            var logLabel = new Label
            {
                Text = "Log:",
                Location = new Point(12, 300),
                Size = new Size(40, 20)
            };
            this.Controls.Add(logLabel);

            logTextBox = new TextBox
            {
                Location = new Point(12, 325),
                Size = new Size(557, 125),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9)
            };
            this.Controls.Add(logTextBox);

            this.ResumeLayout(false);
        } 
       private void BrowseButton_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select folder containing files to rename";
                folderDialog.SelectedPath = directoryTextBox.Text;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    directoryTextBox.Text = folderDialog.SelectedPath;
                }
            }
        }

        private async void ProcessButton_Click(object sender, EventArgs e)
        {
            string directory = directoryTextBox.Text;

            if (!Directory.Exists(directory))
            {
                MessageBox.Show("Directory does not exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var files = Directory.GetFiles(directory);
            if (files.Length == 0)
            {
                MessageBox.Show("No files found in the selected directory.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Disable controls during processing
            processButton.Enabled = false;
            progressBar.Visible = true;
            progressBar.Maximum = files.Length;
            progressBar.Value = 0;
            logTextBox.Clear();

            statusLabel.Text = "Processing...";
            LogMessage($"Processing {files.Length} files in: {directory}");

            // Clear previous undo log for new operation
            lastOperationLog.Clear();
            undoButton.Enabled = false;

            // Create backup directory if backup option is enabled
            string backupDirectory = "";
            if (createBackupCheckBox.Checked)
            {
                backupDirectory = Path.Combine(directory, "FileNameShortener_Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                try
                {
                    Directory.CreateDirectory(backupDirectory);
                    LogMessage($"Created backup directory: {Path.GetFileName(backupDirectory)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to create backup directory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    processButton.Enabled = true;
                    progressBar.Visible = false;
                    return;
                }
            }

            int totalRenamed = 0;

            try
            {
                for (int i = 0; i < files.Length; i++)
                {
                    string filePath = files[i];
                    bool renamed = await ProcessFile(filePath, i + 1, backupDirectory);
                    if (renamed) totalRenamed++;

                    progressBar.Value = i + 1;
                    Application.DoEvents(); // Keep UI responsive
                }

                statusLabel.Text = $"Complete - {totalRenamed} files renamed";
                LogMessage($"\nProcessing complete! Renamed {totalRenamed} out of {files.Length} files.");
                
                // Enable undo button if any files were renamed
                if (totalRenamed > 0)
                {
                    undoButton.Enabled = true;
                    LogMessage($"Undo available for {lastOperationLog.Count} file operations.");
                }
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Error occurred";
                LogMessage($"Error: {ex.Message}");
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable controls
                processButton.Enabled = true;
                progressBar.Visible = false;
            }
        }        
private async Task<bool> ProcessFile(string filePath, int fileNumber, string backupDirectory)
        {
            await Task.Delay(1); // Small delay to keep UI responsive

            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);
            string directoryPath = Path.GetDirectoryName(filePath) ?? "";
            string originalFileName = fileName;

            // Apply selected operations
            if (musicMetadataCheckBox.Checked)
            {
                string extractedName = ExtractMusicMetadata(filePath);
                if (!string.IsNullOrEmpty(extractedName))
                {
                    fileName = extractedName;
                }
            }

            if (numberFilesCheckBox.Checked)
            {
                fileName = $"{fileNumber:D3}_{fileName}";
            }

            if (removeSpecialCheckBox.Checked)
            {
                fileName = Regex.Replace(fileName, @"[^a-zA-Z0-9\s\.\-_]", "");
            }

            if (removeSpacesCheckBox.Checked)
            {
                fileName = fileName.Replace(" ", "_");
                fileName = Regex.Replace(fileName, @"_{2,}", "_");
                fileName = fileName.Trim('_');
            }

            if (caseConversionCheckBox.Checked)
            {
                fileName = ApplyCaseConversion(fileName, caseConversionComboBox.SelectedItem?.ToString() ?? "lowercase");
            }

            if (truncateCheckBox.Checked)
            {
                int maxLength = (int)maxLengthNumeric.Value;
                if (fileName.Length > maxLength)
                {
                    fileName = fileName.Substring(0, maxLength);
                }
            }

            // Check if any changes were made
            string newFileName = fileName + extension;
            string originalFullName = originalFileName + extension;

            if (newFileName == originalFullName)
            {
                return false; // No changes needed
            }

            string newFilePath = Path.Combine(directoryPath, newFileName);

            // Handle duplicates
            int counter = 1;
            while (File.Exists(newFilePath))
            {
                string baseFileName = Path.GetFileNameWithoutExtension(newFileName);
                string numberedName = $"{baseFileName}_{counter}{extension}";
                newFilePath = Path.Combine(directoryPath, numberedName);
                counter++;
            }

            try
            {
                // Create backup if enabled
                if (!string.IsNullOrEmpty(backupDirectory))
                {
                    string backupFilePath = Path.Combine(backupDirectory, Path.GetFileName(filePath));
                    
                    // Handle backup file name conflicts
                    int backupCounter = 1;
                    while (File.Exists(backupFilePath))
                    {
                        string backupFileName = Path.GetFileNameWithoutExtension(filePath);
                        string backupExtension = Path.GetExtension(filePath);
                        string numberedBackupName = $"{backupFileName}_backup{backupCounter}{backupExtension}";
                        backupFilePath = Path.Combine(backupDirectory, numberedBackupName);
                        backupCounter++;
                    }
                    
                    File.Copy(filePath, backupFilePath);
                    LogMessage($"📁 Backup created: {Path.GetFileName(backupFilePath)}");
                }

                File.Move(filePath, newFilePath);
                
                // Track the operation for undo functionality
                lastOperationLog.Add((filePath, newFilePath));
                
                LogMessage($"✓ {originalFullName} → {Path.GetFileName(newFilePath)}");
                return true;
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error renaming {originalFullName}: {ex.Message}");
                return false;
            }
        }

        private async void UndoButton_Click(object sender, EventArgs e)
        {
            if (lastOperationLog.Count == 0)
            {
                MessageBox.Show("No operations to undo.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"This will undo the last operation that renamed {lastOperationLog.Count} files.\n\nAre you sure you want to continue?",
                "Confirm Undo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Disable controls during undo
            processButton.Enabled = false;
            undoButton.Enabled = false;
            progressBar.Visible = true;
            progressBar.Maximum = lastOperationLog.Count;
            progressBar.Value = 0;

            statusLabel.Text = "Undoing...";
            LogMessage($"\n--- UNDO OPERATION STARTED ---");
            LogMessage($"Reversing {lastOperationLog.Count} file operations...");

            int undoCount = 0;
            var failedUndos = new List<string>();

            try
            {
                // Reverse the operations in reverse order
                for (int i = lastOperationLog.Count - 1; i >= 0; i--)
                {
                    var (originalPath, renamedPath) = lastOperationLog[i];

                    try
                    {
                        // Check if the renamed file still exists
                        if (File.Exists(renamedPath))
                        {
                            // Check if original name is available
                            if (File.Exists(originalPath))
                            {
                                // Original file exists, need to handle conflict
                                string tempName = originalPath + ".temp_undo_" + DateTime.Now.Ticks;
                                File.Move(originalPath, tempName);
                                File.Move(renamedPath, originalPath);
                                File.Delete(tempName);
                                LogMessage($"↶ {Path.GetFileName(renamedPath)} → {Path.GetFileName(originalPath)} (resolved conflict)");
                            }
                            else
                            {
                                File.Move(renamedPath, originalPath);
                                LogMessage($"↶ {Path.GetFileName(renamedPath)} → {Path.GetFileName(originalPath)}");
                            }
                            undoCount++;
                        }
                        else
                        {
                            LogMessage($"✗ Cannot undo: {Path.GetFileName(renamedPath)} not found");
                            failedUndos.Add(Path.GetFileName(renamedPath));
                        }
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"✗ Error undoing {Path.GetFileName(renamedPath)}: {ex.Message}");
                        failedUndos.Add(Path.GetFileName(renamedPath));
                    }

                    progressBar.Value = lastOperationLog.Count - i;
                    await Task.Delay(1); // Keep UI responsive
                    Application.DoEvents();
                }

                LogMessage($"--- UNDO OPERATION COMPLETE ---");
                LogMessage($"Successfully undone: {undoCount} files");
                
                if (failedUndos.Count > 0)
                {
                    LogMessage($"Failed to undo: {failedUndos.Count} files");
                    statusLabel.Text = $"Undo partial - {undoCount} of {lastOperationLog.Count}";
                }
                else
                {
                    statusLabel.Text = $"Undo complete - {undoCount} files restored";
                }

                // Clear the undo log after successful undo
                lastOperationLog.Clear();
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Undo failed";
                LogMessage($"Undo operation failed: {ex.Message}");
                MessageBox.Show($"Undo operation failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable controls
                processButton.Enabled = true;
                progressBar.Visible = false;
                // Don't re-enable undo button since we cleared the log
            }
        }

        private void DarkModeButton_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (isDarkMode)
            {
                // Dark theme colors
                this.BackColor = Color.FromArgb(45, 45, 48);
                this.ForeColor = Color.White;
                
                darkModeButton.Text = "☀️ Light Mode";
                darkModeButton.BackColor = Color.FromArgb(60, 60, 60);
                darkModeButton.ForeColor = Color.White;
                
                logTextBox.BackColor = Color.FromArgb(30, 30, 30);
                logTextBox.ForeColor = Color.LightGray;
                
                directoryTextBox.BackColor = Color.FromArgb(60, 60, 60);
                directoryTextBox.ForeColor = Color.White;
                
                processButton.BackColor = Color.FromArgb(0, 120, 215);
                undoButton.BackColor = Color.FromArgb(180, 60, 60);
                browseButton.BackColor = Color.FromArgb(60, 60, 60);
                browseButton.ForeColor = Color.White;
            }
            else
            {
                // Light theme colors
                this.BackColor = SystemColors.Control;
                this.ForeColor = SystemColors.ControlText;
                
                darkModeButton.Text = "🌙 Dark Mode";
                darkModeButton.BackColor = Color.LightGray;
                darkModeButton.ForeColor = Color.Black;
                
                logTextBox.BackColor = Color.White;
                logTextBox.ForeColor = Color.Black;
                
                directoryTextBox.BackColor = Color.White;
                directoryTextBox.ForeColor = Color.Black;
                
                processButton.BackColor = Color.LightBlue;
                undoButton.BackColor = Color.LightCoral;
                browseButton.BackColor = SystemColors.Control;
                browseButton.ForeColor = SystemColors.ControlText;
            }
            
            // Apply theme to all child controls
            ApplyThemeToControls(this.Controls);
        }

        private void ApplyThemeToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is GroupBox || control is Label)
                {
                    control.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    if (control is GroupBox)
                        control.BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : SystemColors.Control;
                }
                else if (control is CheckBox || control is ComboBox)
                {
                    control.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    if (control is ComboBox combo)
                    {
                        combo.BackColor = isDarkMode ? Color.FromArgb(60, 60, 60) : Color.White;
                        combo.ForeColor = isDarkMode ? Color.White : Color.Black;
                    }
                }
                
                if (control.HasChildren)
                    ApplyThemeToControls(control.Controls);
            }
        }

        private string ExtractMusicMetadata(string filePath)
        {
            try
            {
                string extension = Path.GetExtension(filePath).ToLower();
                string[] musicExtensions = { ".mp3", ".flac", ".m4a", ".aac", ".ogg", ".wma", ".wav" };
                
                if (!musicExtensions.Contains(extension))
                    return "";

                using (var file = TagLib.File.Create(filePath))
                {
                    string artist = file.Tag.FirstPerformer ?? file.Tag.FirstAlbumArtist ?? "";
                    string title = file.Tag.Title ?? "";
                    
                    if (!string.IsNullOrEmpty(artist) && !string.IsNullOrEmpty(title))
                    {
                        return $"{artist} - {title}";
                    }
                    else if (!string.IsNullOrEmpty(title))
                    {
                        return title;
                    }
                    else if (!string.IsNullOrEmpty(artist))
                    {
                        return artist;
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"⚠️ Could not extract metadata from {Path.GetFileName(filePath)}: {ex.Message}");
            }
            
            return "";
        }

        private string ApplyCaseConversion(string text, string caseType)
        {
            return caseType switch
            {
                "lowercase" => text.ToLower(),
                "UPPERCASE" => text.ToUpper(),
                "Title Case" => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower()),
                "camelCase" => ConvertToCamelCase(text),
                _ => text
            };
        }

        private string ConvertToCamelCase(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Split by spaces, underscores, and hyphens
            var words = text.Split(new char[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (words.Length == 0)
                return text;

            // First word lowercase, subsequent words title case
            var result = words[0].ToLower();
            for (int i = 1; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    result += char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
                }
            }
            
            return result;
        }

        private void LogMessage(string message)
        {
            if (logTextBox.InvokeRequired)
            {
                logTextBox.Invoke(new Action<string>(LogMessage), message);
                return;
            }

            logTextBox.AppendText(message + Environment.NewLine);
            logTextBox.SelectionStart = logTextBox.Text.Length;
            logTextBox.ScrollToCaret();
        }
    }
}