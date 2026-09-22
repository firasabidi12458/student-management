using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace StudentManagement.Desktop
{
    public class MainForm : Form
    {
        private WebView2 _webView = null!;
        private Process? _webProcess;
        private const string BaseUrl = "http://127.0.0.1:5000";

        public MainForm()
        {
            Text = "Student Management System";
            WindowState = FormWindowState.Maximized;
            try { Icon = new System.Drawing.Icon(System.IO.Path.Combine(AppContext.BaseDirectory, "appicon.ico")); } catch { }
            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            _webView = new WebView2 { Dock = DockStyle.Fill };
            Controls.Add(_webView);

            try
            {
                await _webView.EnsureCoreWebView2Async();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The WebView2 runtime is required.\nInstall it from: https://go.microsoft.com/fwlink/p/?LinkId=2124703\n\n" + ex.Message,
                    "Missing component", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            if (!StartWebApp())
            {
                MessageBox.Show("Failed to start the application server (webapp folder missing).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            if (await WaitForServerAsync(20000))
            {
                _webView.CoreWebView2.Navigate(BaseUrl);
            }
            else
            {
                MessageBox.Show("The application server did not start in time.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private bool StartWebApp()
        {
            // The published web app must live in a "webapp" subfolder next to this exe.
            var webFolder = Path.Combine(AppContext.BaseDirectory, "webapp");
            var exePath = Path.Combine(webFolder, "Student Management Student.exe");
            var dllPath = Path.Combine(webFolder, "Student Management Student.dll");

            ProcessStartInfo psi;
            if (File.Exists(exePath))
            {
                psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = "--urls=" + BaseUrl,
                    WorkingDirectory = webFolder
                };
            }
            else if (File.Exists(dllPath))
            {
                psi = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "\"" + dllPath + "\" --urls=" + BaseUrl,
                    WorkingDirectory = webFolder
                };
            }
            else
            {
                return false;
            }

            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.Environment["SMS_SELF_HOSTED"] = "1";

            _webProcess = Process.Start(psi);
            return _webProcess != null;
        }

        private async Task<bool> WaitForServerAsync(int timeoutMs)
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            while (DateTime.UtcNow < deadline)
            {
                try
                {
                    var resp = await client.GetAsync(BaseUrl);
                    if (resp.IsSuccessStatusCode ||
                        resp.StatusCode == System.Net.HttpStatusCode.Redirect ||
                        resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return true;
                }
                catch { }
                await Task.Delay(500);
            }
            return false;
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                if (_webProcess != null && !_webProcess.HasExited)
                {
                    _webProcess.Kill();
                    _webProcess.WaitForExit(3000);
                }
            }
            catch { }
            try { _webProcess?.Dispose(); } catch { }
        }
    }
}
