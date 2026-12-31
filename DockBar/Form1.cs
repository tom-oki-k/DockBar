using System.Data;

namespace DockBar
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer _timer = new();
        private int _count = 0; //動作確認

        public Form1()
        {
            InitializeComponent();
            _timer.Interval = 1000;
            _timer.Tick += (s, e) => UpdateStatus();
            _timer.Start();
            UpdateStatus();
        }

        private void UpdateStatus(){
            _count++;
            labCpu.Text = $"CPU: {_count}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            base.OnFormClosing(e);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
