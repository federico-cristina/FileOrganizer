namespace FileOrganizer.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.destinationPathSelectButton = new System.Windows.Forms.Button();
            this.sourcePathSelectButton = new System.Windows.Forms.Button();
            this.destinationLabel = new System.Windows.Forms.Label();
            this.destinationTextBox = new System.Windows.Forms.TextBox();
            this.sourceLabel = new System.Windows.Forms.Label();
            this.sourceTextBox = new System.Windows.Forms.TextBox();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.mainGroupBox = new System.Windows.Forms.GroupBox();
            this.resetButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.outputGroupBox = new System.Windows.Forms.GroupBox();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.optionsGroupBox = new System.Windows.Forms.GroupBox();
            this.moveCheckBox = new System.Windows.Forms.CheckBox();
            this.suffixRadioButton = new System.Windows.Forms.RadioButton();
            this.renameTextBox = new System.Windows.Forms.TextBox();
            this.renameRadioButton = new System.Windows.Forms.RadioButton();
            this.overwriteCheckBox = new System.Windows.Forms.CheckBox();
            this.sortFormatTextBox = new System.Windows.Forms.TextBox();
            this.sortSubdirsCheckBox = new System.Windows.Forms.CheckBox();
            this.maintainSubdirsCheckBox = new System.Windows.Forms.CheckBox();
            this.includeSubdirsCheckBox = new System.Windows.Forms.CheckBox();
            this.extensionCheckBox = new System.Windows.Forms.CheckBox();
            this.extensionDataGridView = new System.Windows.Forms.DataGridView();
            this.ExtensionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DestinationDirectoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.filterTextBox = new System.Windows.Forms.TextBox();
            this.filterCheckBox = new System.Windows.Forms.CheckBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.mainGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.outputGroupBox.SuspendLayout();
            this.optionsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.extensionDataGridView).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // destinationPathSelectButton
            // 
            this.destinationPathSelectButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.destinationPathSelectButton.Location = new System.Drawing.Point(407, 51);
            this.destinationPathSelectButton.Name = "destinationPathSelectButton";
            this.destinationPathSelectButton.Size = new System.Drawing.Size(75, 23);
            this.destinationPathSelectButton.TabIndex = 3;
            this.destinationPathSelectButton.Text = "Select...";
            this.destinationPathSelectButton.UseVisualStyleBackColor = true;
            this.destinationPathSelectButton.Click += this.OnDestinationFolderSelectButtonClick;
            // 
            // sourcePathSelectButton
            // 
            this.sourcePathSelectButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.sourcePathSelectButton.Location = new System.Drawing.Point(407, 22);
            this.sourcePathSelectButton.Name = "sourcePathSelectButton";
            this.sourcePathSelectButton.Size = new System.Drawing.Size(75, 23);
            this.sourcePathSelectButton.TabIndex = 1;
            this.sourcePathSelectButton.Text = "Select...";
            this.sourcePathSelectButton.UseVisualStyleBackColor = true;
            this.sourcePathSelectButton.Click += this.OnSourceFolderSelectButtonClick;
            // 
            // destinationLabel
            // 
            this.destinationLabel.AutoSize = true;
            this.destinationLabel.Location = new System.Drawing.Point(12, 55);
            this.destinationLabel.Name = "destinationLabel";
            this.destinationLabel.Size = new System.Drawing.Size(104, 15);
            this.destinationLabel.TabIndex = 5;
            this.destinationLabel.Text = "Destination folder:";
            // 
            // destinationTextBox
            // 
            this.destinationTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.destinationTextBox.Location = new System.Drawing.Point(122, 51);
            this.destinationTextBox.Name = "destinationTextBox";
            this.destinationTextBox.Size = new System.Drawing.Size(279, 23);
            this.destinationTextBox.TabIndex = 4;
            // 
            // sourceLabel
            // 
            this.sourceLabel.AutoSize = true;
            this.sourceLabel.Location = new System.Drawing.Point(36, 26);
            this.sourceLabel.Name = "sourceLabel";
            this.sourceLabel.Size = new System.Drawing.Size(80, 15);
            this.sourceLabel.TabIndex = 2;
            this.sourceLabel.Text = "Source folder:";
            // 
            // sourceTextBox
            // 
            this.sourceTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.sourceTextBox.Location = new System.Drawing.Point(122, 22);
            this.sourceTextBox.Name = "sourceTextBox";
            this.sourceTextBox.Size = new System.Drawing.Size(279, 23);
            this.sourceTextBox.TabIndex = 0;
            this.sourceTextBox.TextChanged += this.OnSourceFolderTextChange;
            // 
            // mainGroupBox
            // 
            this.mainGroupBox.Controls.Add(this.resetButton);
            this.mainGroupBox.Controls.Add(this.stopButton);
            this.mainGroupBox.Controls.Add(this.startButton);
            this.mainGroupBox.Controls.Add(this.sourceTextBox);
            this.mainGroupBox.Controls.Add(this.destinationPathSelectButton);
            this.mainGroupBox.Controls.Add(this.destinationTextBox);
            this.mainGroupBox.Controls.Add(this.sourcePathSelectButton);
            this.mainGroupBox.Controls.Add(this.sourceLabel);
            this.mainGroupBox.Controls.Add(this.destinationLabel);
            this.mainGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainGroupBox.Location = new System.Drawing.Point(0, 0);
            this.mainGroupBox.Name = "mainGroupBox";
            this.mainGroupBox.Size = new System.Drawing.Size(488, 290);
            this.mainGroupBox.TabIndex = 6;
            this.mainGroupBox.TabStop = false;
            this.mainGroupBox.Text = "Settings";
            // 
            // resetButton
            // 
            this.resetButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.resetButton.Location = new System.Drawing.Point(407, 261);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(75, 23);
            this.resetButton.TabIndex = 9;
            this.resetButton.Text = "Reset";
            this.resetButton.UseVisualStyleBackColor = true;
            this.resetButton.Click += this.OnResetButtonClick;
            // 
            // stopButton
            // 
            this.stopButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.stopButton.Enabled = false;
            this.stopButton.Location = new System.Drawing.Point(116, 261);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(75, 23);
            this.stopButton.TabIndex = 8;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += this.OnStopButtonClick;
            // 
            // startButton
            // 
            this.startButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.startButton.Enabled = false;
            this.startButton.Location = new System.Drawing.Point(6, 261);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(104, 23);
            this.startButton.TabIndex = 6;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += this.OnStartButtonClick;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.optionsGroupBox);
            this.splitContainer1.Size = new System.Drawing.Size(800, 425);
            this.splitContainer1.SplitterDistance = 488;
            this.splitContainer1.TabIndex = 7;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.mainGroupBox);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.outputGroupBox);
            this.splitContainer2.Size = new System.Drawing.Size(488, 425);
            this.splitContainer2.SplitterDistance = 290;
            this.splitContainer2.TabIndex = 7;
            // 
            // outputGroupBox
            // 
            this.outputGroupBox.Controls.Add(this.outputTextBox);
            this.outputGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputGroupBox.Location = new System.Drawing.Point(0, 0);
            this.outputGroupBox.Name = "outputGroupBox";
            this.outputGroupBox.Size = new System.Drawing.Size(488, 131);
            this.outputGroupBox.TabIndex = 0;
            this.outputGroupBox.TabStop = false;
            this.outputGroupBox.Text = "Output";
            // 
            // outputTextBox
            // 
            this.outputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.outputTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputTextBox.Location = new System.Drawing.Point(3, 19);
            this.outputTextBox.Multiline = true;
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.PlaceholderText = "Output logs will appear here...";
            this.outputTextBox.ReadOnly = true;
            this.outputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.outputTextBox.Size = new System.Drawing.Size(482, 109);
            this.outputTextBox.TabIndex = 0;
            this.outputTextBox.WordWrap = false;
            // 
            // optionsGroupBox
            // 
            this.optionsGroupBox.Controls.Add(this.moveCheckBox);
            this.optionsGroupBox.Controls.Add(this.suffixRadioButton);
            this.optionsGroupBox.Controls.Add(this.renameTextBox);
            this.optionsGroupBox.Controls.Add(this.renameRadioButton);
            this.optionsGroupBox.Controls.Add(this.overwriteCheckBox);
            this.optionsGroupBox.Controls.Add(this.sortFormatTextBox);
            this.optionsGroupBox.Controls.Add(this.sortSubdirsCheckBox);
            this.optionsGroupBox.Controls.Add(this.maintainSubdirsCheckBox);
            this.optionsGroupBox.Controls.Add(this.includeSubdirsCheckBox);
            this.optionsGroupBox.Controls.Add(this.extensionCheckBox);
            this.optionsGroupBox.Controls.Add(this.extensionDataGridView);
            this.optionsGroupBox.Controls.Add(this.filterTextBox);
            this.optionsGroupBox.Controls.Add(this.filterCheckBox);
            this.optionsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.optionsGroupBox.Location = new System.Drawing.Point(0, 0);
            this.optionsGroupBox.Name = "optionsGroupBox";
            this.optionsGroupBox.Size = new System.Drawing.Size(308, 425);
            this.optionsGroupBox.TabIndex = 0;
            this.optionsGroupBox.TabStop = false;
            this.optionsGroupBox.Text = "Options";
            // 
            // moveCheckBox
            // 
            this.moveCheckBox.AutoSize = true;
            this.moveCheckBox.Location = new System.Drawing.Point(6, 25);
            this.moveCheckBox.Name = "moveCheckBox";
            this.moveCheckBox.Size = new System.Drawing.Size(209, 19);
            this.moveCheckBox.TabIndex = 21;
            this.moveCheckBox.Text = "Delete files from the original folder";
            this.moveCheckBox.UseVisualStyleBackColor = true;
            // 
            // suffixRadioButton
            // 
            this.suffixRadioButton.AutoSize = true;
            this.suffixRadioButton.Checked = true;
            this.suffixRadioButton.Location = new System.Drawing.Point(26, 100);
            this.suffixRadioButton.Name = "suffixRadioButton";
            this.suffixRadioButton.Size = new System.Drawing.Size(144, 19);
            this.suffixRadioButton.TabIndex = 20;
            this.suffixRadioButton.TabStop = true;
            this.suffixRadioButton.Text = "Add incremental suffix";
            this.suffixRadioButton.UseVisualStyleBackColor = true;
            // 
            // renameTextBox
            // 
            this.renameTextBox.Enabled = false;
            this.renameTextBox.Location = new System.Drawing.Point(103, 74);
            this.renameTextBox.Name = "renameTextBox";
            this.renameTextBox.Size = new System.Drawing.Size(193, 23);
            this.renameTextBox.TabIndex = 19;
            this.renameTextBox.Text = "%BaseName%";
            // 
            // renameRadioButton
            // 
            this.renameRadioButton.AutoSize = true;
            this.renameRadioButton.Location = new System.Drawing.Point(26, 75);
            this.renameRadioButton.Name = "renameRadioButton";
            this.renameRadioButton.Size = new System.Drawing.Size(71, 19);
            this.renameRadioButton.TabIndex = 18;
            this.renameRadioButton.Text = "Rename:";
            this.renameRadioButton.UseVisualStyleBackColor = true;
            this.renameRadioButton.CheckedChanged += this.renameRadioButton_CheckedChanged;
            // 
            // overwriteCheckBox
            // 
            this.overwriteCheckBox.AutoSize = true;
            this.overwriteCheckBox.Location = new System.Drawing.Point(6, 50);
            this.overwriteCheckBox.Name = "overwriteCheckBox";
            this.overwriteCheckBox.Size = new System.Drawing.Size(200, 19);
            this.overwriteCheckBox.TabIndex = 17;
            this.overwriteCheckBox.Text = "Overwrite files with same name...";
            this.overwriteCheckBox.UseVisualStyleBackColor = true;
            this.overwriteCheckBox.CheckedChanged += this.overwriteCheckBox_CheckedChanged;
            // 
            // sortFormatTextBox
            // 
            this.sortFormatTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.sortFormatTextBox.Enabled = false;
            this.sortFormatTextBox.Location = new System.Drawing.Point(26, 200);
            this.sortFormatTextBox.Name = "sortFormatTextBox";
            this.sortFormatTextBox.Size = new System.Drawing.Size(270, 23);
            this.sortFormatTextBox.TabIndex = 16;
            this.sortFormatTextBox.Text = "%LastWrite.Year%-%LastWrite.Month:D02%";
            // 
            // sortSubdirsCheckBox
            // 
            this.sortSubdirsCheckBox.AutoSize = true;
            this.sortSubdirsCheckBox.Location = new System.Drawing.Point(6, 175);
            this.sortSubdirsCheckBox.Name = "sortSubdirsCheckBox";
            this.sortSubdirsCheckBox.Size = new System.Drawing.Size(146, 19);
            this.sortSubdirsCheckBox.TabIndex = 15;
            this.sortSubdirsCheckBox.Text = "Sort in subdirectories...";
            this.sortSubdirsCheckBox.UseVisualStyleBackColor = true;
            this.sortSubdirsCheckBox.CheckedChanged += this.sortSubdirsCheckBox_CheckedChanged;
            // 
            // maintainSubdirsCheckBox
            // 
            this.maintainSubdirsCheckBox.AutoSize = true;
            this.maintainSubdirsCheckBox.Enabled = false;
            this.maintainSubdirsCheckBox.Location = new System.Drawing.Point(26, 150);
            this.maintainSubdirsCheckBox.Name = "maintainSubdirsCheckBox";
            this.maintainSubdirsCheckBox.Size = new System.Drawing.Size(150, 19);
            this.maintainSubdirsCheckBox.TabIndex = 14;
            this.maintainSubdirsCheckBox.Text = "Maintain subdirectories";
            this.maintainSubdirsCheckBox.UseVisualStyleBackColor = true;
            // 
            // includeSubdirsCheckBox
            // 
            this.includeSubdirsCheckBox.AutoSize = true;
            this.includeSubdirsCheckBox.Location = new System.Drawing.Point(6, 125);
            this.includeSubdirsCheckBox.Name = "includeSubdirsCheckBox";
            this.includeSubdirsCheckBox.Size = new System.Drawing.Size(144, 19);
            this.includeSubdirsCheckBox.TabIndex = 13;
            this.includeSubdirsCheckBox.Text = "Include subirectories...";
            this.includeSubdirsCheckBox.UseVisualStyleBackColor = true;
            this.includeSubdirsCheckBox.CheckedChanged += this.includeSubdirsCheckBox_CheckedChanged;
            // 
            // extensionCheckBox
            // 
            this.extensionCheckBox.AutoSize = true;
            this.extensionCheckBox.Location = new System.Drawing.Point(6, 283);
            this.extensionCheckBox.Name = "extensionCheckBox";
            this.extensionCheckBox.Size = new System.Drawing.Size(130, 19);
            this.extensionCheckBox.TabIndex = 12;
            this.extensionCheckBox.Text = "Filter by extension...";
            this.extensionCheckBox.UseVisualStyleBackColor = true;
            this.extensionCheckBox.CheckedChanged += this.extensionCheckBox_CheckedChanged;
            // 
            // extensionDataGridView
            // 
            this.extensionDataGridView.AllowUserToResizeRows = false;
            this.extensionDataGridView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.extensionDataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.extensionDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.extensionDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.extensionDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.extensionDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.ExtensionColumn, this.DestinationDirectoryColumn });
            this.extensionDataGridView.Enabled = false;
            this.extensionDataGridView.Location = new System.Drawing.Point(26, 308);
            this.extensionDataGridView.Name = "extensionDataGridView";
            this.extensionDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.extensionDataGridView.RowHeadersVisible = false;
            this.extensionDataGridView.Size = new System.Drawing.Size(270, 111);
            this.extensionDataGridView.TabIndex = 11;
            // 
            // ExtensionColumn
            // 
            this.ExtensionColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.ExtensionColumn.HeaderText = "Extension(s)";
            this.ExtensionColumn.Name = "ExtensionColumn";
            this.ExtensionColumn.Width = 95;
            // 
            // DestinationDirectoryColumn
            // 
            this.DestinationDirectoryColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DestinationDirectoryColumn.HeaderText = "Destination Directory";
            this.DestinationDirectoryColumn.Name = "DestinationDirectoryColumn";
            // 
            // filterTextBox
            // 
            this.filterTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.filterTextBox.Enabled = false;
            this.filterTextBox.Location = new System.Drawing.Point(26, 254);
            this.filterTextBox.Name = "filterTextBox";
            this.filterTextBox.Size = new System.Drawing.Size(270, 23);
            this.filterTextBox.TabIndex = 10;
            this.filterTextBox.Text = "*";
            // 
            // filterCheckBox
            // 
            this.filterCheckBox.AutoSize = true;
            this.filterCheckBox.Location = new System.Drawing.Point(6, 229);
            this.filterCheckBox.Name = "filterCheckBox";
            this.filterCheckBox.Size = new System.Drawing.Size(123, 19);
            this.filterCheckBox.TabIndex = 9;
            this.filterCheckBox.Text = "Filter source files...";
            this.filterCheckBox.UseVisualStyleBackColor = true;
            this.filterCheckBox.CheckedChanged += this.filterCheckBox_CheckedChanged;
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.SystemColors.Control;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolStripStatusLabel, this.toolStripProgressBar });
            this.statusStrip.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.statusStrip.Location = new System.Drawing.Point(0, 428);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(800, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 8;
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel.Text = "Ready";
            // 
            // toolStripProgressBar
            // 
            this.toolStripProgressBar.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripProgressBar.Name = "toolStripProgressBar";
            this.toolStripProgressBar.Size = new System.Drawing.Size(100, 16);
            this.toolStripProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.toolStripProgressBar.Visible = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.splitContainer1);
            this.Name = "MainForm";
            this.Text = "FileOrganizer";
            this.FormClosing += this.OnMainFormClosing;
            this.Load += this.OnMainFormLoad;
            this.mainGroupBox.ResumeLayout(false);
            this.mainGroupBox.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.outputGroupBox.ResumeLayout(false);
            this.outputGroupBox.PerformLayout();
            this.optionsGroupBox.ResumeLayout(false);
            this.optionsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.extensionDataGridView).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button sourcePathSelectButton;
        private System.Windows.Forms.TextBox sourceTextBox;
        private System.Windows.Forms.Label destinationLabel;
        private System.Windows.Forms.TextBox destinationTextBox;
        private System.Windows.Forms.Button destinationPathSelectButton;
        private System.Windows.Forms.Label sourceLabel;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.GroupBox mainGroupBox;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox outputGroupBox;
        private System.Windows.Forms.TextBox outputTextBox;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.GroupBox optionsGroupBox;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.TextBox filterTextBox;
        private System.Windows.Forms.CheckBox filterCheckBox;
        private System.Windows.Forms.CheckBox extensionCheckBox;
        private System.Windows.Forms.DataGridView extensionDataGridView;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.CheckBox includeSubdirsCheckBox;
        private System.Windows.Forms.CheckBox maintainSubdirsCheckBox;
        private System.Windows.Forms.CheckBox sortSubdirsCheckBox;
        private System.Windows.Forms.TextBox sortFormatTextBox;
        private System.Windows.Forms.RadioButton renameRadioButton;
        private System.Windows.Forms.CheckBox overwriteCheckBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExtensionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DestinationDirectoryColumn;
        private System.Windows.Forms.TextBox renameTextBox;
        private System.Windows.Forms.RadioButton suffixRadioButton;
        private System.Windows.Forms.CheckBox moveCheckBox;
    }
}