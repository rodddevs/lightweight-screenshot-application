using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ScreenshotApp
{
    public class MainForm : Form
    {
        // Import Windows API functions to register a global hotkey
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 1;
        // Hex code for the ` (backtick/tilde) key
        private const int VK_BACKTICK = 0xC0; 

        private string saveDirectory;
        private Label lblDir;

        public MainForm()
        {
            // Set up the Window UI
            this.Text = "Lightweight Screenshot App";
            this.Size = new Size(420, 200);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Default save location: <Desktop>\ScreenshotApp
            saveDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ScreenshotApp");

            // If this folder doesn't exist on your computer yet, the app will create it automatically
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }

            Label lblInfo = new Label();
            lblInfo.Text = "Global Hotkey Active: Press the ` key to take a screenshot.";
            lblInfo.Location = new Point(15, 15);
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font(this.Font, FontStyle.Bold);

            lblDir = new Label();
            lblDir.Text = "Saving to: " + saveDirectory;
            lblDir.Location = new Point(15, 45);
            lblDir.AutoSize = true;
            lblDir.MaximumSize = new Size(370, 0);

            // Button to change directory
            Button btnChange = new Button();
            btnChange.Text = "Change Save Directory";
            btnChange.Location = new Point(15, 90);
            btnChange.Size = new Size(150, 40);
            btnChange.Click += new EventHandler(BtnChange_Click);

            // 2. Button to take a screenshot directly from the app
            Button btnCapture = new Button();
            btnCapture.Text = "Take Full Screen Screenshot";
            btnCapture.Location = new Point(185, 90);
            btnCapture.Size = new Size(200, 40);
            btnCapture.BackColor = Color.LightGreen; // Make it stand out slightly
            btnCapture.Click += new EventHandler(BtnCapture_Click);

            this.Controls.Add(lblInfo);
            this.Controls.Add(lblDir);
            this.Controls.Add(btnChange);
            this.Controls.Add(btnCapture);

            // 1. Register ` (backtick) as a global hotkey when the app opens
            RegisterHotKey(this.Handle, HOTKEY_ID, 0, VK_BACKTICK);
        }

        private void BtnChange_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.SelectedPath = saveDirectory;
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    saveDirectory = fbd.SelectedPath;
                    lblDir.Text = "Saving to: " + saveDirectory;
                }
            }
        }

        private void BtnCapture_Click(object sender, EventArgs e)
        {
            // Hide the app temporarily so it doesn't block your screen
            this.Hide();
            
            // Wait a quarter of a second to ensure the window has fully vanished
            System.Threading.Thread.Sleep(250);
            Application.DoEvents(); 

            // Take the screenshot
            TakeScreenshot();

            // Bring the app back up
            this.Show();
        }

        // Listen for the global hotkey press
        protected override void WndProc(ref Message m)
        {
            // WM_HOTKEY = 0x0312
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == HOTKEY_ID)
            {
                TakeScreenshot();
            }
            base.WndProc(ref m);
        }

        private void TakeScreenshot()
        {
            try
            {
                // 3. Capture the entire virtual screen (Full Screen)
                Rectangle bounds = SystemInformation.VirtualScreen;
                using (Bitmap bmp = new Bitmap(bounds.Width, bounds.Height))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
                    }

                    // Copy to clipboard
                    Clipboard.SetImage(bmp);

                    // Save file to the chosen directory
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    string fileName = "Screenshot_" + timestamp + ".png";
                    string path = Path.Combine(saveDirectory, fileName);
                    
                    bmp.Save(path, ImageFormat.Png);

                    // Briefly change the window title to give visual feedback
                    this.Text = "Screenshot Saved!";
                    Timer t = new Timer();
                    t.Interval = 1500; // 1.5 seconds
                    t.Tick += new EventHandler(Timer_Tick);
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error taking screenshot: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.Text = "Lightweight Screenshot App";
            Timer t = (Timer)sender;
            t.Stop();
            t.Dispose();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Unregister the hotkey when the app closes
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            base.OnFormClosing(e);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}