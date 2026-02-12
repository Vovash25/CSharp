using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomLibrary;

namespace bgTimer_
{
    public partial class Form1 : Form
    {
        private CustomTimer _customTimer;
        private CustomBackgroundWorker _backgroundWorker;

        public Form1()
        {
            InitializeComponent();
            _customTimer = new CustomTimer(1000);
            _customTimer.OnTick += TimerTick;
            _backgroundWorker = new CustomBackgroundWorker();
            _backgroundWorker.DoWork += BackgroundWorker_DoWork;
            _backgroundWorker.ProgressChanged += BackgroundWorker_ProgressChanged;
            _backgroundWorker.RunWorkerCompleted += BackgroundWorker_RunWorkerCompleted;
        }

        private void TimerTick()
        {
            MessageBox.Show("Tick!");
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            _customTimer.Start();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            _customTimer.Stop();
        }

        private void startBackgroundWorkButton_Click(object sender, EventArgs e)
        {
            progressBar.Value = 0; 
            _backgroundWorker.RunWorkerAsync();
        }

        private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            for (int i = 0; i <= 100; i++)
            {
                System.Threading.Thread.Sleep(50);
                _backgroundWorker.ReportProgress(i);
            }
        }

        private void BackgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
        }

        private void BackgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            MessageBox.Show("Background work completed!");
        }

        private void MultiplyMatrices()
        {

        }
    }
}
