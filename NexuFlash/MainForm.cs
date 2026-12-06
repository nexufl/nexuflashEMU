using System.Diagnostics;
using System.Drawing;
using System.Text.Json;

namespace NexuFlash;

public sealed class MainForm : Form
{
    private readonly Label status = new();
    private readonly CheckBox useOpenGl = new();
    private readonly string settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NexuFlash", "settings.json");

    private string? runtimePath;

    public MainForm()
    {
        Text = "NexuFlash";
        MinimumSize = new Size(640, 400);
        Size = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(16, 19, 28);
        ForeColor = Color.FromArgb(240, 244, 255);
        Font = new Font("Segoe UI", 10);
        AllowDrop = true;
        DragEnter += (_, e) =>
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                e.Effect = DragDropEffects.Copy;
        };
        DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files &&
                files.Length > 0 && Path.GetExtension(files[0]).Equals(".swf", StringComparison.OrdinalIgnoreCase))
                LaunchSwf(files[0]);
        };

        LoadSettings();

        var title = new Label {
            Text = "NEXUFLASH", AutoSize = true, Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = Color.White, Location = new Point(28, 24)
        };
        Controls.Add(title);

        var subtitle = new Label {
            Text = "Native Windows Flash launcher", AutoSize = true,
            ForeColor = Color.FromArgb(160, 174, 200), Location = new Point(31, 69)
        };
        Controls.Add(subtitle);

        var open = MakeButton("OPEN SWF", 30, 130, 170);
        open.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog {
                Title = "Open a Flash game or animation",
                Filter = "Flash files (*.swf)|*.swf|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                LaunchSwf(dialog.FileName);
        };
        Controls.Add(open);

        var chooseRuntime = MakeButton("SELECT RUFFLE.EXE", 215, 130, 190);
        chooseRuntime.Click += (_, _) => SelectRuntime();
        Controls.Add(chooseRuntime);

        var launch = MakeButton("OPEN RUFFLE", 420, 130, 170);
        launch.Click += (_, _) => LaunchRuffle(null);
        Controls.Add(launch);

        useOpenGl.Text = "Use OpenGL compatibility mode (recommended for older GPUs)";
        useOpenGl.AutoSize = true;
        useOpenGl.Location = new Point(33, 190);
        useOpenGl.Checked = true;
        useOpenGl.ForeColor = Color.FromArgb(210, 220, 240);
        useOpenGl.CheckedChanged += (_, _) => SaveSettings();
        Controls.Add(useOpenGl);

        var drop = new Label {
            Text = "DROP A .SWF FILE HERE",
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle,
            ForeColor = Color.FromArgb(145, 164, 196),
            BackColor = Color.FromArgb(24, 30, 44),
            Location = new Point(30, 240),
            Size = new Size(745, 125),
            Font = new Font("Segoe UI", 15, FontStyle.Bold)
        };
        Controls.Add(drop);

        status.Text = runtimePath is null
            ? "First step: select the official Ruffle desktop executable."
            : "Ready. Choose a SWF file or drag one into this window.";
        status.AutoSize = false;
        status.Location = new Point(32, 390);
        status.Size = new Size(740, 48);
        status.ForeColor = Color.FromArgb(184, 197, 220);
        Controls.Add(status);

        var footer = new Label {
            Text = "NexuFlash is an independent launcher. Flash emulation is provided by Ruffle.",
            AutoSize = true, ForeColor = Color.FromArgb(112, 128, 155),
            Location = new Point(32, 455), Font = new Font("Segoe UI", 8.5f)
        };
        Controls.Add(footer);
    }

    private Button MakeButton(string text, int x, int y, int width)
    {
        var b = new Button {
            Text = text, Location = new Point(x, y), Size = new Size(width, 42),
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(43, 55, 79),
            ForeColor = Color.White, Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderColor = Color.FromArgb(75, 91, 122);
        return b;
    }

    private void LaunchSwf(string path) => LaunchRuffle(path);

    private void LaunchRuffle(string? swfPath)
    {
        if (string.IsNullOrWhiteSpace(runtimePath) || !File.Exists(runtimePath))
        {
            SelectRuntime();
            if (string.IsNullOrWhiteSpace(runtimePath) || !File.Exists(runtimePath))
                return;
        }

        try
        {
            var start = new ProcessStartInfo {
                FileName = runtimePath,
                WorkingDirectory = Path.GetDirectoryName(runtimePath)!,
                UseShellExecute = false
            };
            if (useOpenGl.Checked)
                start.ArgumentList.Add("-g");
            if (useOpenGl.Checked)
                start.ArgumentList.Add("gl");
            if (!string.IsNullOrWhiteSpace(swfPath))
                start.ArgumentList.Add(swfPath);

            Process.Start(start);
            status.Text = string.IsNullOrWhiteSpace(swfPath)
                ? "Ruffle launched."
                : $"Opened: {Path.GetFileName(swfPath)}";
        }
        catch (Exception ex)
        {
            status.Text = "Could not start Ruffle: " + ex.Message;
        }
    }

    private void SelectRuntime()
    {
        using var dialog = new OpenFileDialog {
            Title = "Select the official Ruffle desktop executable",
            Filter = "Windows applications (ruffle.exe)|ruffle.exe|Applications (*.exe)|*.exe"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            runtimePath = dialog.FileName;
            SaveSettings();
            status.Text = "Ruffle selected. You can now open SWF files.";
        }
    }

    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(settingsPath)) return;
            var data = JsonSerializer.Deserialize<Settings>(File.ReadAllText(settingsPath));
            runtimePath = data?.RuntimePath;
            // Keep OpenGL enabled by default for this older-GPU target.
        }
        catch { }
    }

    private void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
            File.WriteAllText(settingsPath, JsonSerializer.Serialize(new Settings {
                RuntimePath = runtimePath
            }));
        }
        catch { }
    }

    private sealed class Settings
    {
        public string? RuntimePath { get; set; }
    }
}
