using System;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading;
using System.IO;

namespace DSHTray
{
    class Program : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip menu;
        private ToolStripMenuItem openItem;
        private ToolStripMenuItem exitItem;
        private string appName;
        private string notificationText;
        
        public Program()
        {
            // 从配置文件读取或使用默认值
            LoadConfig();
            
            trayIcon = new NotifyIcon();
            
            // 加载自定义图标
            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.ico");
            if (File.Exists(iconPath))
            {
                trayIcon.Icon = new Icon(iconPath);
            }
            else
            {
                trayIcon.Icon = SystemIcons.Application;
            }
            
            trayIcon.Text = appName;
            
            menu = new ContextMenuStrip();
            openItem = new ToolStripMenuItem("Open " + appName);
            exitItem = new ToolStripMenuItem("Exit");
            
            openItem.Click += Open_Click;
            exitItem.Click += Exit_Click;
            
            menu.Items.Add(openItem);
            menu.Items.Add(exitItem);
            
            menu.Opening += Menu_Opening;
            
            trayIcon.ContextMenuStrip = menu;
            trayIcon.DoubleClick += TrayIcon_DoubleClick;
            trayIcon.Visible = true;
            
            trayIcon.ShowBalloonTip(3000, appName, notificationText, ToolTipIcon.Info);
            
            // 启动时自动打开
            AutoOpen();
        }
        
        private void LoadConfig()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.txt");
            
            if (File.Exists(configPath))
            {
                string[] lines = File.ReadAllLines(configPath);
                appName = lines.Length > 0 ? lines[0] : "DSH";
                notificationText = lines.Length > 1 ? lines[1] : "DSH is ready";
            }
            else
            {
                appName = "DSH";
                notificationText = "DSH is ready";
            }
        }
        
        private void AutoOpen()
        {
            if (!IsPortOpen())
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd",
                    Arguments = "/c dsh web",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                });
                
                Thread.Sleep(4000);
                Process.Start("http://127.0.0.1:3080");
            }
            else
            {
                Process.Start("http://127.0.0.1:3080");
            }
        }
        
        private bool IsPortOpen()
        {
            try
            {
                using (var client = new TcpClient())
                {
                    client.Connect("127.0.0.1", 3080);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        
        private void Menu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool running = IsPortOpen();
            openItem.Enabled = !running;
            exitItem.Enabled = true;
        }
        
        private void Open_Click(object sender, EventArgs e)
        {
            if (!IsPortOpen())
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd",
                    Arguments = "/c dsh web",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                });
                
                Thread.Sleep(4000);
                Process.Start("http://127.0.0.1:3080");
            }
        }
        
        private void TrayIcon_DoubleClick(object sender, EventArgs e)
        {
            if (!IsPortOpen())
            {
                Open_Click(sender, e);
            }
            else
            {
                Process.Start("http://127.0.0.1:3080");
            }
        }
        
        private void Exit_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var proc in Process.GetProcessesByName("node"))
                {
                    proc.Kill();
                }
            }
            catch { }
            
            trayIcon.Visible = false;
            Application.Exit();
        }
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && trayIcon != null)
            {
                trayIcon.Dispose();
            }
            base.Dispose(disposing);
        }
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Program());
        }
    }
}
