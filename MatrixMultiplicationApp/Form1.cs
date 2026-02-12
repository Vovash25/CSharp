using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatrixMultiplicationApp
{
    public partial class Form1 : Form
    {
        private BackgroundWorker bgWorker;
        private int[,] matrixA, matrixB, resultMatrix;
        private int size;

        public Form1()
        {
            InitializeComponent();
            InitializeBackgroundWorker(); // Dodaj inicjalizację BackgroundWorker
        }

        private void InitializeBackgroundWorker()
        {
            bgWorker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = false
            };
            bgWorker.DoWork += BgWorker_DoWork;
            bgWorker.ProgressChanged += BgWorker_ProgressChanged;
            bgWorker.RunWorkerCompleted += BgWorker_RunWorkerCompleted;
        }
        private void sizeTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void startButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(sizeTextBox.Text, out size) && size > 0 && size <= 500)
            {
                InitializeMatrices();
                progressBar.Value = 0;
                progressLabel.Text = "0%";
                bgWorker.RunWorkerAsync();
            }
            else
            {
                MessageBox.Show("Podaj prawidłowy rozmiar macierzy (1 - 500)!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void InitializeMatrices()
        {
            Random random = new Random();
            matrixA = new int[size, size];
            matrixB = new int[size, size];
            resultMatrix = new int[size, size];

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    matrixA[i, j] = random.Next(1, 10);
                    matrixB[i, j] = random.Next(1, 10);
                }
            }
        }
        private void BgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    resultMatrix[i, j] = 0;
                    for (int k = 0; k < size; k++)
                    {
                        resultMatrix[i, j] += matrixA[i, k] * matrixB[k, j];
                    }
                }
                int progress = (int)((i + 1) / (float)size * 100);
                bgWorker.ReportProgress(progress);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            sizeTextBox.Text = "100"; 
            progressLabel.Text = "0%";
        }

        private void progressLabel_Click(object sender, EventArgs e)
        {

        }

        private void BgWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
            progressLabel.Text = $"{e.ProgressPercentage}%";
        }

        private void BgWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            MessageBox.Show("Mnożenie macierzy zakończone!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
