using Iva.AutoUpdate;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace AutoUpdate
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            SIMutex.CreateNewMutex("IvaECUDiagApp");
            if (SIMutex.IsOtherInstanceRunning)
            {
                SettingsManager.Default.SaveSetting("BringToFront", 1);
                Process.GetCurrentProcess().Kill();
                return;
            }
            //BlCfg.LicLog("In Main");
            new Thread(() =>
            {
                while (true)
                {
                    Thread.Sleep(1000);
                    var v = SettingsManager.Default.GetSetting("BringToFront", 0);
                    if (v == 1)
                    {
                        SettingsManager.Default.SaveSetting("BringToFront", 0);
                        BeginInvoke(new Action(() =>
                        {
                            TopMost = true;
                            Application.DoEvents();
                            BringToFront();
                            Application.DoEvents();
                            TopMost = false;
                        }));
                    }
                }
            })
            { Name = "BTFMonitor" }.Start();
            InitializeComponent();
        }


        AndrUpdater bl;
        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (new FormTerms().ShowDialog() != DialogResult.OK)
                Application.Exit();
            btnUpd.Enabled = false;
            btnLaunch.Enabled = false;
            timer1.Enabled = true;
        }
        void ShowErr(Exception ex)
        {
            MessageBox.Show(ex.GetType().ToString() + ": " + ex.Message, "Auto Update",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        void ShowErr(string m)
        {
            MessageBox.Show(m, "Auto Update",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        bool CheckUpdate()
        {
            //BlCfg.LicLog("in CheckUpdate");
            switch (AndrUpdater.GetLicStatus())
            {
                case LicStat.ValidWarning:
                case LicStat.ValidLicense:
                    //BlCfg.LicLog("Valid license");
                    break;
                case LicStat.ErrLicense:
                    ShowErr("License error, please contact support with lic.key");
                    return false;
                case LicStat.ExpiredLicense:
                    ShowErr("Expired License, please contact support with lic.key");
                    return false;
                case LicStat.TampLicense:
                    ShowErr("Date Mismatch, please contact support with lic.key");
                    return false;
                case LicStat.NoLicense:
                    ShowErr("No License, please contact support with lic.key");
                    return false;
            }
            bl = new AndrUpdater();
            var r = bl.CheckUpdate(ShowErr);
            if (r == Result.NotReachable)
            {
                ShowErr("Update server not reachable, please check your internet connection");
                return false;
            }

            if (r == Result.Invalid)
            {
                ShowErr("Update server error, please contact support");
                return false;
            }

            lblSrv.Text = "Server Version: " + bl.ServerVersion;
            lblLocal.Text = "Local Version: " + bl.LocalVersion;
            return true;
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            pgBar.Value = 1;
            //BlCfg.LicLog("btnUpd_Click");
            if (CheckUpdate())
            {
                btnUpd.Enabled = false;
                btnLaunch.Enabled = false;
                pgBar.CustomText = "updating please wait...";
                pgBar.Value = 1;
                bl.Start((v) =>
                 {
                     Invoke(new Action(() => { pgBar.Value = v; }));

                 }, (m) =>
                 {
                     return MessageBox.Show(m, "Auto Update",
                         MessageBoxButtons.YesNo,
                         MessageBoxIcon.Question
                         ) == DialogResult.Yes;
                 }, ShowErr, (res) =>
                 {
                     if (res)
                     {
                         MessageBox.Show("Update Completed", "Auto Update",
                             MessageBoxButtons.OK,
                             MessageBoxIcon.Information);
                         Program.UpdateSelf();
                     }
                     Invoke(new Action(() =>
                     {
                         btnUpd.Enabled = true;
                         btnLaunch.Enabled = LaunchEnabled;
                         lblSrv.Text = "Server Version: " + bl.ServerVersion;
                         lblLocal.Text = "Local Version: " + bl.LocalVersion;
                         pgBar.CustomText = "";
                     }));
                 });
            }
        }
        bool LaunchEnabled
        {
            get
            {
                if (bl == null) return false;
                return File.Exists(bl.Cfg.AppExe);
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            pgBar.CustomText = "Connecting to server please wait...";
            timer1.Enabled = false;
            CheckUpdate();
            btnUpd.Enabled = true;
            btnLaunch.Enabled = LaunchEnabled;
            pgBar.CustomText = "";
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Process.GetCurrentProcess().Kill();
        }

        private void btnLaunch_Click(object sender, EventArgs e)
        {
            Process.Start(bl.Cfg.AppExe);
            Close();
        }

        private void firmwareUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }

    class CustomProgressBar : ProgressBar
    {
        //Property to set to decide whether to print a % or Text
        //public ProgressBarDisplayText DisplayStyle { get; set; }

        //Property to hold the custom text
        string _customText;
        public string CustomText
        {
            get { return _customText; }
            set { _customText = value; Refresh(); }
        }

        public CustomProgressBar()
        {
            // Modify the ControlStyles flags
            //http://msdn.microsoft.com/en-us/library/system.windows.forms.controlstyles.aspx
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rect = ClientRectangle;
            Graphics g = e.Graphics;

            ProgressBarRenderer.DrawHorizontalBar(g, rect);
            rect.Inflate(-3, -3);
            if (Value > 0)
            {
                // As we doing this ourselves we need to draw the chunks on the progress bar
                Rectangle clip = new Rectangle(rect.X, rect.Y, (int)Math.Round(((float)Value / Maximum) * rect.Width), rect.Height);
                ProgressBarRenderer.DrawHorizontalChunks(g, clip);
            }

            // Set the Display text (Either a % amount or our custom text
            string text = CustomText;


            using (Font f = new Font(FontFamily.GenericSerif, 10))
            {

                SizeF len = g.MeasureString(text, f);
                // Calculate the location of the text (the middle of progress bar)
                // Point location = new Point(Convert.ToInt32((rect.Width / 2) - (len.Width / 2)), Convert.ToInt32((rect.Height / 2) - (len.Height / 2)));
                Point location = new Point(Convert.ToInt32((Width / 2) - len.Width / 2), Convert.ToInt32((Height / 2) - len.Height / 2));
                // The commented-out code will centre the text into the highlighted area only. This will centre the text regardless of the highlighted area.
                // Draw the custom text
                g.DrawString(text, f, Brushes.Black, location);
            }
        }
    }
}
