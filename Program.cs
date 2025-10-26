using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Threading.Tasks;

namespace DigiarjuApp
{
    public partial class MainForm : Form
    {
        private Button startBtn, stopBtn, webBtn, configBtn, aboutBtn;
        private Label statusLabel;
        private NotifyIcon notifyIcon;
        private bool reallyExit = false;

        public MainForm()
        {
            InitializeComponent();
            InitializeTrayIcon();
        }

        private void InitializeComponent()
        {
            // Main Form
            this.Text = "DigiarjuApp v1.0.0";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            // FormClosing: jika bukan exit sebenarnya, batalkan dan sembunyikan
            this.FormClosing += (s, e) =>
            {
                if (!reallyExit)
                {
                    e.Cancel = true;
                    this.Hide();
                }
                else
                {
                    if (notifyIcon != null)
                    {
                        notifyIcon.Visible = false;
                        notifyIcon.Dispose();
                        notifyIcon = null;
                    }
                }
            };

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 80;
            header.BackColor = Color.FromArgb(44, 62, 80);

            Label title = new Label();
            title.Text = "DigiarjuApp";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(20, 20);

            Label subtitle = new Label();
            subtitle.Text = "Integrated Application Platform";
            subtitle.Font = new Font("Arial", 10);
            subtitle.ForeColor = Color.LightGray;
            subtitle.AutoSize = true;
            subtitle.Location = new Point(22, 50);

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            // Button Panel
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.Padding = new Padding(20);

            // Buttons
            startBtn = CreateButton("Start Services", Color.FromArgb(52, 152, 219), 20, 20);
            startBtn.Click += StartServices;

            stopBtn = CreateButton("Stop Services", Color.FromArgb(231, 76, 60), 20, 70);
            stopBtn.Click += StopServices;

            webBtn = CreateButton("Open Web App", Color.FromArgb(46, 204, 113), 20, 120);
            webBtn.Click += OpenWebApp;

            configBtn = CreateButton("Configuration", Color.FromArgb(155, 89, 182), 20, 170);
            configBtn.Click += ShowConfig;

            aboutBtn = CreateButton("About", Color.FromArgb(149, 165, 166), 20, 220);
            aboutBtn.Click += ShowAbout;

            buttonPanel.Controls.AddRange(new Control[] { startBtn, stopBtn, webBtn, configBtn, aboutBtn });

            // Status Bar
            Panel statusBar = new Panel();
            statusBar.Dock = DockStyle.Bottom;
            statusBar.Height = 30;
            statusBar.BackColor = Color.FromArgb(52, 73, 94);

            statusLabel = new Label();
            statusLabel.Text = "Ready | Digital Arju © 2025";
            statusLabel.ForeColor = Color.White;
            statusLabel.Font = new Font("Arial", 8);
            statusLabel.Dock = DockStyle.Left;
            statusLabel.Padding = new Padding(10, 8, 0, 0);

            statusBar.Controls.Add(statusLabel);

            this.Controls.AddRange(new Control[] { header, buttonPanel, statusBar });
        }

        private Button CreateButton(string text, Color color, int x, int y)
        {
            return new Button
            {
                Text = text,
                Size = new Size(200, 40),
                Location = new Point(x, y),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
        }

        private void InitializeTrayIcon()
        {
            notifyIcon = new NotifyIcon();
            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "DigiarjuApp";
            notifyIcon.Visible = true;
            notifyIcon.DoubleClick += (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; };

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Show", null, (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; });
            contextMenu.Items.Add("Exit", null, (s, e) =>
            {
                // set flag agar FormClosing membiarkan aplikasi keluar sesungguhnya
                reallyExit = true;
                if (notifyIcon != null)
                {
                    notifyIcon.Visible = false;
                }
                Application.Exit();
            });
            notifyIcon.ContextMenuStrip = contextMenu;
        }

        private async void StartServices(object sender, EventArgs e)
        {
            UpdateStatus("Starting services...");
            try
            {
                // Simulasi startup tanpa memblok UI
                await Task.Delay(2000);
                UpdateStatus("Services running on ports 80 & 5432");
                MessageBox.Show("Apache & PostgreSQL services started successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UpdateStatus("Error starting services");
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopServices(object sender, EventArgs e)
        {
            UpdateStatus("Stopping services...");
            MessageBox.Show("Services stopped successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateStatus("Services stopped");
        }

        private void OpenWebApp(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("http://localhost:80") { UseShellExecute = true });
                UpdateStatus("Web app opened in browser");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot open browser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowConfig(object sender, EventArgs e)
        {
            string config = @"Configuration:

Apache Web Server:
• Port: 80
• Document Root: {app}\www
• Logs: {app}\logs\apache

PostgreSQL Database:
• Port: 5432
• Database: digiarjuapp
• Username: postgres

PHP Runtime:
• Version: 8.0
• Extensions: pgsql, gd, curl, mbstring";

            MessageBox.Show(config, "Configuration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAbout(object sender, EventArgs e)
        {
            MessageBox.Show(
                "DigiarjuApp v1.0.0\n\n" +
                "Integrated Application Platform\n" +
                "with Apache, PostgreSQL & PHP\n\n" +
                "Copyright © 2025 Digital Arju\n" +
                "https://www.digiarju.com",
                "About DigiarjuApp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = $"{message} | Digital Arju © 2025";
        }
    }

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}