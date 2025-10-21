using System;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;

namespace Reproductor_de_Musica
{
    public partial class Form1 : Form
    {
        private IWavePlayer player;
        private AudioFileReader audioFile;
        private Timer timer;
        private bool isPlaying = false;

        public Form1()
        {
            InitializeComponent();

            timer = new Timer { Interval = 500 };
            timer.Tick += Timer_Tick;

            player = new WaveOutEvent();
        }

        private void openFile_btn_Click(object sender, EventArgs e)
        {
            OpenFileDialog selectSongDialog = new OpenFileDialog()
            {
                Filter = "Audio Files|*.mp3;*.wav;*.ogg;*.flac;*.aac;*.wma",
                Title = "Seleccione un archivo de audio",
                Multiselect = false
            };

            if (selectSongDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFile = selectSongDialog.FileName;
                player?.Stop();
                audioFile?.Dispose();
                audioFile = new AudioFileReader(selectedFile);
                player.Init(audioFile);
                endSongLabel.Text = audioFile.TotalTime.ToString(@"mm\:ss");
                song_progressBar.Maximum = (int)audioFile.TotalTime.TotalMilliseconds;
                song_progressBar.Value = 0;
                songStartLabel.Text = "00:00";
                isPlaying = false;
                start_btn.Image = Properties.Resources.play_btn;
                playingSongLabel.Text = $"Reproduciendo {Path.GetFileNameWithoutExtension(selectedFile)}";
            }
        }

        private void start_btn_Click(object sender, EventArgs e)
        {
            if (audioFile == null)
                return;

            if (!isPlaying)
            {
                player.Play();
                timer.Start();
                isPlaying = true;
                start_btn.Image = Properties.Resources.pause_btn;
            }
            else
            {
                player.Pause();
                timer.Stop();
                isPlaying = false;
                start_btn.Image = Properties.Resources.play_btn;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                TimeSpan currentTime = audioFile.CurrentTime;
                songStartLabel.Text = currentTime.ToString(@"mm\:ss");
                int valor = (int)currentTime.TotalMilliseconds;
                if (valor <= song_progressBar.Maximum)
                {
                    song_progressBar.Value = valor;
                }
            }
        }

        
    }
}
