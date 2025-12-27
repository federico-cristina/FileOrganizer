using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileOrganizer.Forms
{
    /// <summary>
    /// It represents the main window of the program and contains its behavior.
    /// </summary>
    public partial class MainForm :
        Form
    {
        /// <summary>
        /// This immutable collection contains the formatting options that can be applied to <c>FileInfo</c> objects in formatting methods.
        /// </summary>
        private static readonly ImmutableDictionary<String, Func<FileInfo, Object>> _fileInfoFormatOptions = ImmutableDictionary.CreateRange([
            KeyValuePair.Create<String, Func<FileInfo, Object>>("basename", (fileInfo) => Path.GetFileNameWithoutExtension(fileInfo.Name)),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("parentdirectory", (fileInfo) => Path.GetDirectoryName(fileInfo.DirectoryName) ?? ""),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("rootdirectory", (fileInfo) => Path.GetPathRoot(fileInfo.DirectoryName) ?? ""),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("name", (fileInfo) => fileInfo.Name),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("extension", (fileInfo) => fileInfo.Extension),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("lastaccess", (fileInfo) => fileInfo.LastAccessTime),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("lastaccessutc", (fileInfo) => fileInfo.LastAccessTimeUtc),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("lastwrite", (fileInfo) => fileInfo.LastWriteTime),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("lastwriteutc", (fileInfo) => fileInfo.LastWriteTimeUtc),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("creation", (fileInfo) => fileInfo.CreationTime),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("creationutc", (fileInfo) => fileInfo.CreationTimeUtc),
            KeyValuePair.Create<String, Func<FileInfo, Object>>("length", (fileInfo) => fileInfo.Length),
        ]);
        /// <summary>
        /// This immutable collection contains the formatting options that can be applied to <c>DateTime</c> objects in formatting methods.
        /// </summary>
        private static readonly ImmutableDictionary<String, Func<DateTime, Object>> _dateTimeFormatOptions = ImmutableDictionary.CreateRange([
            KeyValuePair.Create<String, Func<DateTime, Object>>("date", (dateTime) => dateTime.Date),
            KeyValuePair.Create<String, Func<DateTime, Object>>("day", (dateTime) => dateTime.Day),
            KeyValuePair.Create<String, Func<DateTime, Object>>("dayofweek", (dateTime) => dateTime.DayOfWeek),
            KeyValuePair.Create<String, Func<DateTime, Object>>("dayofyear", (dateTime) => dateTime.DayOfYear),
            KeyValuePair.Create<String, Func<DateTime, Object>>("hour", (dateTime) => dateTime.Hour),
            KeyValuePair.Create<String, Func<DateTime, Object>>("kind", (dateTime) => dateTime.Kind),
            KeyValuePair.Create<String, Func<DateTime, Object>>("microsecond", (dateTime) => dateTime.Microsecond),
            KeyValuePair.Create<String, Func<DateTime, Object>>("millisecond", (dateTime) => dateTime.Millisecond),
            KeyValuePair.Create<String, Func<DateTime, Object>>("minute", (dateTime) => dateTime.Minute),
            KeyValuePair.Create<String, Func<DateTime, Object>>("month", (dateTime) => dateTime.Month),
            KeyValuePair.Create<String, Func<DateTime, Object>>("nanosecond", (dateTime) => dateTime.Nanosecond),
            KeyValuePair.Create<String, Func<DateTime, Object>>("second", (dateTime) => dateTime.Second),
            KeyValuePair.Create<String, Func<DateTime, Object>>("ticks", (dateTime) => dateTime.Ticks),
            KeyValuePair.Create<String, Func<DateTime, Object>>("timeofday", (dateTime) => dateTime.TimeOfDay),
            KeyValuePair.Create<String, Func<DateTime, Object>>("year", (dateTime) => dateTime.Year),
        ]);

        [JsonSerializable(typeof(FileExtensionFilter))]
        private record class FileExtensionFilter(String[] Extensions, String DestinationFolder, Boolean EnableSort);

        /// <summary>
        /// An inner class to record the user's selected options in a single object.
        /// </summary>
        [JsonSerializable(typeof(FileOrganizerOptions))]
        private record class FileOrganizerOptions
        {
            /* =---- Fields ------------------------------------------------= */

            /// <summary>
            /// Predefined settings and options.
            /// </summary>
            public static readonly FileOrganizerOptions Default = new();

            /* =---- Properties --------------------------------------------= */

            /// <summary>
            /// Gets the current source folder path entered by the user.
            /// </summary>
            [JsonIgnore]
            public String SourceFolder { get; init; } = String.Empty;
            /// <summary>
            /// Gets the current destination folder path entered by the user.
            /// </summary>
            [JsonIgnore]
            public String DestinationFolder { get; init; } = String.Empty;

            // +---- Flag Options ---------------------+

            #region Flag Options

            public Boolean MoveFiles { get; init; } = false;
            public Boolean OverwriteFiles { get; init; } = false;
            public Boolean RenameFiles { get; init; } = false;
            public Boolean AddIncrementalSuffixToFiles { get; init; } = true;
            public Boolean IncludeSubdirs { get; init; } = true;
            public Boolean MaintainSubdirs { get; init; } = false;
            public Boolean SortInSubdirs { get; init; } = false;
            public Boolean HasSourceFilesFilter { get; init; } = false;
            public Boolean HasExtensionsFilter { get; init; } = false;

            #endregion

            // +---- Dependant Options ----------------+

            #region Dependant Options

            public String SearchPattern { get; init; } = "*";
            [JsonIgnore]
            public SearchOption SearchOption => this.IncludeSubdirs ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            public String RenameFormat { get; init; } = "%BaseName%";
            public String SortFormat { get; init; } = "%LastWrite.Year%-%LastWrite.Month:D02%";

            public List<FileExtensionFilter> ExtensionFilters { get; init; } = [];

            #endregion

            /* =---- Methods -----------------------------------------------= */

            #region Methods

            public static FileOrganizerOptions BuildFrom(MainForm mainForm)
            {
                return mainForm.Invoke(() =>
                {
                    FileOrganizerOptions options = new()
                    {
                        SourceFolder = mainForm.sourceTextBox.Text,
                        DestinationFolder = mainForm.destinationTextBox.Text,

                        MoveFiles = mainForm.moveCheckBox.Checked,
                        OverwriteFiles = mainForm.overwriteCheckBox.Checked,
                        RenameFiles = mainForm.renameRadioButton.Checked,
                        AddIncrementalSuffixToFiles = mainForm.suffixRadioButton.Checked,
                        IncludeSubdirs = mainForm.includeSubdirsCheckBox.Checked,
                        MaintainSubdirs = mainForm.maintainSubdirsCheckBox.Checked,
                        SortInSubdirs = mainForm.sortSubdirsCheckBox.Checked,
                        HasSourceFilesFilter = mainForm.filterCheckBox.Checked,
                        HasExtensionsFilter = mainForm.extensionCheckBox.Checked,

                        RenameFormat = mainForm.renameTextBox.Text,
                        SortFormat = mainForm.sortFormatTextBox.Text,
                        SearchPattern = mainForm.filterTextBox.Text,
                    };

                    for (Int32 i = 0; i < mainForm.extensionDataGridView.RowCount; i++)
                    {
                        String[] extensions = mainForm.extensionDataGridView.Rows[i].Cells[0].Value?.ToString()?.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.TrimEntries) ?? [];

                        if (extensions.Length > 0)
                            options.ExtensionFilters.Add(new(
                                extensions,
                                mainForm.extensionDataGridView.Rows[i].Cells[1].Value?.ToString() ?? String.Empty,
                                mainForm.sortSubdirsCheckBox.Checked && ((Boolean?)mainForm.extensionDataGridView.Rows[i].Cells[2].Value ?? false)
                            ));
                    }

                    return options;
                });
            }

            public void Apply(MainForm mainForm)
            {
                mainForm.Invoke(() =>
                {
                    mainForm.sourceTextBox.Text = this.SourceFolder;
                    mainForm.destinationTextBox.Text = this.DestinationFolder;

                    mainForm.moveCheckBox.Checked = this.MoveFiles;
                    mainForm.overwriteCheckBox.Checked = this.OverwriteFiles;
                    mainForm.renameRadioButton.Checked = this.RenameFiles;
                    mainForm.suffixRadioButton.Checked = this.AddIncrementalSuffixToFiles;
                    mainForm.includeSubdirsCheckBox.Checked = this.IncludeSubdirs;
                    mainForm.maintainSubdirsCheckBox.Checked = this.MaintainSubdirs;
                    mainForm.sortSubdirsCheckBox.Checked = this.SortInSubdirs;
                    mainForm.filterCheckBox.Checked = this.HasSourceFilesFilter;
                    mainForm.extensionCheckBox.Checked = this.HasExtensionsFilter;

                    mainForm.renameTextBox.Text = this.RenameFormat;
                    mainForm.sortFormatTextBox.Text = this.SortFormat;
                    mainForm.filterTextBox.Text = this.SearchPattern;

                    foreach ((String[] extensions, String destinationFolder, Boolean enableSort) in this.ExtensionFilters)
                    {
                        if (this.SortInSubdirs == true)
                            mainForm.extensionDataGridView.Rows.Add(
                                extensions.Aggregate((accumulator, next) => $"{accumulator}; {next}"),
                                destinationFolder,
                                enableSort
                            );
                        else
                            mainForm.extensionDataGridView.Rows.Add(
                                extensions.Aggregate((accumulator, next) => $"{accumulator}; {next}"),
                                destinationFolder
                            );
                    }
                });
            }

            #endregion

            /* =------------------------------------------------------------= */
        }

        /* =---- Constructor -------------------------------------------= */

        /// <summary>
        /// Initializes the graphical components of the user interface.
        /// </summary>
        public MainForm()
            => this.InitializeComponent();

        /* =---- Properties --------------------------------------------= */

        private Boolean IsExecuting { get; set; } = false;
        private Boolean StopExecution { get; set; } = false;

        /* =---- Methods -----------------------------------------------= */

        private static DialogResult ErrorMessageBox(String? text, String? caption)
            => MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

        // +---- Logging Methods ------------------+

        #region Logging Methods

        private void Write(String? text)
            => outputTextBox.Invoke(() => outputTextBox.AppendText(text));
        private void WriteLine()
            => outputTextBox.Invoke(() => outputTextBox.AppendText(Environment.NewLine));
        private void WriteLine(String? text)
            => outputTextBox.Invoke(() => outputTextBox.AppendText($"{text}{Environment.NewLine}"));

        private Task WriteAsync(String? text)
            => outputTextBox.InvokeAsync(() => outputTextBox.AppendText(text));
        private Task WriteAsyncLine()
            => outputTextBox.InvokeAsync(() => outputTextBox.AppendText(Environment.NewLine));
        private Task WriteAsyncLine(String? text)
            => outputTextBox.InvokeAsync(() => outputTextBox.AppendText($"{text}{Environment.NewLine}"));

        #endregion

        // +---- Status Methods -------------------+

        #region Status Methods

        private static Int32 GetProgressPercentage(Int32 index, Int32 total)
            => (Int32)Math.Ceiling((Double)index / total * 100);

        private void SetProgress(Int32 index, Int32 total)
            => this.SetProgress(index, total, null);
        private void SetProgress(Int32 index, Int32 total, FileInfo? currentFileInfo)
        {
            Int32 progressPercentage = MainForm.GetProgressPercentage(index, total);

            statusStrip.Invoke(() =>
            {
                toolStripProgressBar.Value = progressPercentage;
                toolStripProgressBar.ToolTipText = $"{progressPercentage}%";

                this.WriteStatus(currentFileInfo?.FullName);
            });
        }

        private void WriteStatus(String? text)
            => toolStripStatusLabel.Text = text;

        #endregion

        // +---- Format Methods -------------------+

        #region Format Methods

        private static String Format(String format, FileInfo fileInfo, Int32 index)
        {
            StringBuilder stringBuilder = new();

            for (Int32 i = 0; i < format.Length; i++)
            {
                if (format[i] == '%')
                {
                    Int32 optionStart = ++i;

                    while ((i < format.Length) && Char.IsAsciiLetter(format[i]))
                        ++i;

                    String option = format[optionStart..i].ToLowerInvariant();

                    if (_fileInfoFormatOptions.TryGetValue(option, out Func<FileInfo, Object>? f))
                    {
                        Object value = f.Invoke(fileInfo);

                        while (format[i] == '.')
                        {
                            optionStart = ++i;

                            while ((i < format.Length) && Char.IsAsciiLetter(format[i]))
                                ++i;

                            option = format[optionStart..i].ToLowerInvariant();

                            if ((value is DateTime dateTime) && _dateTimeFormatOptions.TryGetValue(option, out Func<DateTime, Object>? g))
                                value = g.Invoke(dateTime);
                        }

                        if (format[i] == ':')
                        {
                            optionStart = ++i;

                            while ((i < format.Length) && Char.IsAsciiLetterOrDigit(format[i]))
                                ++i;

                            stringBuilder.AppendFormat($"{{0:{format[optionStart..i]}}}", value);
                        }
                        else
                        {
                            stringBuilder.Append(value);
                        }
                    }
                    else if (option == "n")
                    {
                        stringBuilder.Append(index);
                    }
                    else
                    {
                        throw new Exception($"Invalid format option: '{option}'");
                    }

                    if (format[i] != '%')
                        throw new Exception("Expected '%' at the end of the format option");
                }
                else
                {
                    stringBuilder.Append(format[i]);
                }
            }

            return stringBuilder.ToString();
        }

        #endregion

        // +---- Main Methods ---------------------+

        #region Main Methods

        private static String BuildDestinationFolderPath(FileOrganizerOptions options, FileInfo fileInfo, Int32 index)
        {
            StringBuilder resultBuilder = new(options.DestinationFolder);

            if (options.HasExtensionsFilter == true)
            {
                IEnumerable<FileExtensionFilter> filters = options.ExtensionFilters.Where(x => x.Extensions.Contains(fileInfo.Extension));

                if (filters.Any() == true)
                {
                    (_, String destinationFolder, Boolean enableSort) = filters.First();

                    resultBuilder.Append($"{Path.DirectorySeparatorChar}{destinationFolder}");

                    if ((options.IncludeSubdirs == true) && (options.MaintainSubdirs == true))
                        resultBuilder.Append($"{Path.DirectorySeparatorChar}{fileInfo.DirectoryName?.Replace(options.SourceFolder, "")}");

                    if ((enableSort == true) && options.SortInSubdirs == true)
                        resultBuilder.Append($"{Path.DirectorySeparatorChar}{MainForm.Format(options.SortFormat, fileInfo, index)}");

                    resultBuilder.Append(Path.DirectorySeparatorChar);

                    return resultBuilder.ToString();
                }
            }

            if ((options.IncludeSubdirs == true) && (options.MaintainSubdirs == true))
                resultBuilder.Append($"{Path.DirectorySeparatorChar}{fileInfo.DirectoryName?.Replace(options.SourceFolder, "")}");

            if (options.SortInSubdirs == true)
                resultBuilder.Append($"{Path.DirectorySeparatorChar}{MainForm.Format(options.SortFormat, fileInfo, index)}");

            resultBuilder.Append(Path.DirectorySeparatorChar);

            return resultBuilder.ToString();
        }

        private void DoWork(FileOrganizerOptions options)
        {
            // Enumerates all files in selected directories
            FileInfo[] fileInfos = new DirectoryInfo(options.SourceFolder).GetFiles(options.SearchPattern, options.SearchOption);

            // Writes in log text box what will do the operation selected
            this.WriteLine($"{(options.MoveFiles ? "Moving" : "Copying")} {fileInfos.Length} file{(fileInfos.Length == 1 ? "" : "s")} from '{options.SourceFolder}' to '{options.DestinationFolder}'...");
            // Leaves an empty line in log text box
            this.WriteLine();

            for (Int32 i = 0; i < fileInfos.Length; i++)
            {
                // The current FileInfo object
                FileInfo fileInfo = fileInfos[i];

                // Breaks execution when stopButton is clicked
                if (this.StopExecution == true)
                    break;

                //
                String destinationFolderPath = MainForm.BuildDestinationFolderPath(options, fileInfo, i);

                if (Directory.Exists(destinationFolderPath) != true)
                {
                    //
                    this.WriteAsyncLine($"  [{i}] Cannot find directory '{destinationFolderPath}'...");
                    //
                    Directory.CreateDirectory(destinationFolderPath);
                    //
                    this.WriteAsyncLine($"  [{i}] Created directory '{destinationFolderPath}'!");
                }

                String fileBaseName;

                if ((options.OverwriteFiles != true) && (options.RenameFiles == true))
                    fileBaseName = MainForm.Format(options.RenameFormat, fileInfo, i);
                else
                    fileBaseName = Path.GetFileNameWithoutExtension(fileInfo.Name);

                if ((options.OverwriteFiles != true) && (options.AddIncrementalSuffixToFiles == true))
                {
                    String tempFileBaseName = fileBaseName;

                    for (Int32 n = 1; File.Exists($"{destinationFolderPath}{tempFileBaseName}{fileInfo.Extension}"); n++)
                        tempFileBaseName = $"{fileBaseName} ({n})";

                    fileBaseName = tempFileBaseName;
                }

                String sourcePath = fileInfo.FullName, destinationPath = $"{destinationFolderPath}{fileBaseName}{fileInfo.Extension}";

                if (options.MoveFiles == true)
                    fileInfo.MoveTo(destinationPath, options.OverwriteFiles);
                else
                    fileInfo.CopyTo(destinationPath, options.OverwriteFiles);

                this.WriteAsyncLine($"  [{i}] File '{sourcePath}' {(options.MoveFiles ? "moved" : "copied")} to '{destinationPath}'...");
                this.SetProgress(i, fileInfos.Length, fileInfo);
            }

            this.WriteAsyncLine();
        }

        #endregion

        /* =---- Event Handler Methods ---------------------------------= */

        /// <summary>
        /// On form loading last session settings are restored.
        /// </summary>
        /// <param name="sender">Sender object of the event.</param>
        /// <param name="e">Event arguments.</param>
        private void OnMainFormLoad(Object sender, EventArgs e)
        {
            FileOrganizerOptions fileOrganizerOptions;

            // If 'settings.json' is found it's loaded, else are set default options
            if (File.Exists("settings.json") == true)
                fileOrganizerOptions = JsonSerializer.Deserialize<FileOrganizerOptions>(File.ReadAllText("settings.json")) ?? FileOrganizerOptions.Default;
            else
                fileOrganizerOptions = FileOrganizerOptions.Default;

            fileOrganizerOptions.Apply(this);
        }
        /// <summary>
        /// On form closing session settings are saved to be restored on loading.
        /// </summary>
        /// <param name="sender">Sender object of the event.</param>
        /// <param name="e">Event arguments.</param>
        private void OnMainFormClosing(Object sender, FormClosingEventArgs e)
        {
            if (this.IsExecuting == true)
            {
                if (MessageBox.Show("The file organizer is currently performing an operation. Do you want to terminate the operation and exit the application?", this.Text, MessageBoxButtons.YesNo) == DialogResult.No)
                    e.Cancel = true;
            }

            File.WriteAllText("settings.json", JsonSerializer.Serialize(FileOrganizerOptions.BuildFrom(this)));
        }

        // +---- OnClick Event Handlers -----------+

        #region OnClick Event Handler Methods

        private void OnSourceFolderSelectButtonClick(Object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                sourceTextBox.Text = folderBrowserDialog.SelectedPath;

            if (String.IsNullOrWhiteSpace(destinationTextBox.Text) == true)
                destinationTextBox.Text = folderBrowserDialog.SelectedPath;
        }

        private void OnDestinationFolderSelectButtonClick(Object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                destinationTextBox.Text = folderBrowserDialog.SelectedPath;
        }

        private async void OnStartButtonClick(Object sender, EventArgs e)
        {
            // Disables options panel
            optionsGroupBox.Enabled = false;
            // Disables start button
            startButton.Enabled = false;
            // Enables stop button
            stopButton.Enabled = true;

            // Resets progress bar value
            toolStripProgressBar.Value = 0;
            // Resets progress bar tool tip text
            toolStripProgressBar.ToolTipText = "0%";
            // Shows progress bar
            toolStripProgressBar.Visible = true;

            // Raise execution flag
            this.IsExecuting = true;
            // Avoid fake stops
            this.StopExecution = false;

            try
            {
                // Checks source folder existance
                if (Directory.Exists(sourceTextBox.Text) != true)
                    throw new DirectoryNotFoundException($"Directory not found: '{sourceTextBox.Text}'");

                // Checks destination folder integrity
                if (String.IsNullOrWhiteSpace(destinationTextBox.Text) != true)
                {
                    // When destination folder doesn't exists, it's created
                    if (Directory.Exists(destinationTextBox.Text) != true)
                        Directory.CreateDirectory(destinationTextBox.Text);
                }
                else
                {
                    // When destination folder is not set, it's by default selected the source folder
                    destinationTextBox.Text = sourceTextBox.Text;
                }

                // Runs main work as a task
                await Task.Run(() => this.DoWork(FileOrganizerOptions.BuildFrom(this)));
            }
            catch (Exception ex)
            {
                // Shows an error MessageBox that notifies the exception
                MainForm.ErrorMessageBox(ex.Message, $"Error: {ex.GetType().Name}");
            }
            finally
            {
                // Enables options panel
                optionsGroupBox.Enabled = true;
                // Enables start button
                startButton.Enabled = true;
                // Disables stop button
                stopButton.Enabled = false;

                // Hides progress bar
                toolStripProgressBar.Visible = false;
                // Sets status text
                toolStripStatusLabel.Text = "Finished";

                // Drop execution flag
                this.IsExecuting = false;
            }
        }

        private void OnStopButtonClick(Object sender, EventArgs e)
            => this.StopExecution = true;

        private void OnResetButtonClick(object sender, EventArgs e)
            => FileOrganizerOptions.Default.Apply(this);

        #endregion

        // Events

        private void OnSourceFolderTextChange(Object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(sourceTextBox.Text) != true)
                startButton.Enabled = true;
            else
                startButton.Enabled = false;
        }

        private void filterCheckBox_CheckedChanged(Object sender, EventArgs e)
            => filterTextBox.Enabled = filterCheckBox.Checked;

        private void extensionCheckBox_CheckedChanged(Object sender, EventArgs e)
            => extensionDataGridView.Enabled = extensionCheckBox.Checked;

        private void overwriteCheckBox_CheckedChanged(Object sender, EventArgs e)
        {
            renameRadioButton.Enabled = !overwriteCheckBox.Checked;
            suffixRadioButton.Enabled = !overwriteCheckBox.Checked;

            renameTextBox.Enabled = !overwriteCheckBox.Checked && renameRadioButton.Checked;
        }

        private void renameRadioButton_CheckedChanged(Object sender, EventArgs e)
            => renameTextBox.Enabled = renameRadioButton.Checked;

        private void sortSubdirsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            sortFormatTextBox.Enabled = sortSubdirsCheckBox.Checked;

            if (sortSubdirsCheckBox.Checked == true)
            {
                extensionDataGridView.Columns.Add(new DataGridViewCheckBoxColumn
                {
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader,
                    Frozen = false,
                    HeaderText = "Sort",
                    Name = "EnableSortColumn",
                    ReadOnly = false,
                    Resizable = DataGridViewTriState.False,
                    ToolTipText = $"When checked it enables '{sortSubdirsCheckBox.Text}' option."
                });
            }
            else
            {
                extensionDataGridView.Columns.Remove("EnableSortColumn");
            }
        }

        private void includeSubdirsCheckBox_CheckedChanged(object sender, EventArgs e)
            => maintainSubdirsCheckBox.Enabled = includeSubdirsCheckBox.Checked;

        /* =------------------------------------------------------------= */
    }
}
