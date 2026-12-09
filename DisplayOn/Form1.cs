using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DisplayOn
{
    public partial class frmMain : Form
    {
        private readonly Stopwatch _elapsedStopwatch = new();
        private readonly System.Windows.Forms.Timer _elapsedTimer = new() { Interval = 1000 };

        private const uint EsSystemRequired = 0x00000001;
        private const uint EsDisplayRequired = 0x00000002;
        private const uint EsContinuous = 0x80000000;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint executionState);

        public frmMain()
        {
            InitializeComponent();
            _elapsedTimer.Tick += ElapsedTimer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _elapsedStopwatch.Start();
            _elapsedTimer.Start();

            if (SetThreadExecutionState(EsContinuous | EsSystemRequired | EsDisplayRequired) == 0)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
        }

        private void ElapsedTimer_Tick(object? sender, EventArgs e)
        {
            TimeSpan elapsed = _elapsedStopwatch.Elapsed;
            lblTime.Text = $"Elapsed: {(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _elapsedTimer.Stop();
            _elapsedStopwatch.Stop();
            _elapsedTimer.Dispose();

            if (SetThreadExecutionState(EsContinuous) == 0)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            base.OnFormClosed(e);
        }
    }
}
