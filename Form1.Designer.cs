
namespace Reproductor_de_Musica
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.start_btn = new System.Windows.Forms.PictureBox();
            this.song_progressBar = new System.Windows.Forms.ProgressBar();
            this.songStartLabel = new System.Windows.Forms.Label();
            this.endSongLabel = new System.Windows.Forms.Label();
            this.openFile_btn = new System.Windows.Forms.Button();
            this.playingSongLabel = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.start_btn)).BeginInit();
            this.SuspendLayout();
            // 
            // start_btn
            // 
            this.start_btn.Image = global::Reproductor_de_Musica.Properties.Resources.play_btn;
            this.start_btn.Location = new System.Drawing.Point(150, 167);
            this.start_btn.Name = "start_btn";
            this.start_btn.Size = new System.Drawing.Size(44, 45);
            this.start_btn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.start_btn.TabIndex = 0;
            this.start_btn.TabStop = false;
            this.start_btn.Click += new System.EventHandler(this.start_btn_Click);
            // 
            // song_progressBar
            // 
            this.song_progressBar.Location = new System.Drawing.Point(12, 132);
            this.song_progressBar.Name = "song_progressBar";
            this.song_progressBar.Size = new System.Drawing.Size(327, 29);
            this.song_progressBar.TabIndex = 2;
            // 
            // songStartLabel
            // 
            this.songStartLabel.AutoSize = true;
            this.songStartLabel.Location = new System.Drawing.Point(12, 109);
            this.songStartLabel.Name = "songStartLabel";
            this.songStartLabel.Size = new System.Drawing.Size(0, 20);
            this.songStartLabel.TabIndex = 4;
            // 
            // endSongLabel
            // 
            this.endSongLabel.AutoSize = true;
            this.endSongLabel.Location = new System.Drawing.Point(289, 109);
            this.endSongLabel.Name = "endSongLabel";
            this.endSongLabel.Size = new System.Drawing.Size(0, 20);
            this.endSongLabel.TabIndex = 5;
            // 
            // openFile_btn
            // 
            this.openFile_btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.openFile_btn.Location = new System.Drawing.Point(13, 13);
            this.openFile_btn.Name = "openFile_btn";
            this.openFile_btn.Size = new System.Drawing.Size(103, 29);
            this.openFile_btn.TabIndex = 7;
            this.openFile_btn.Text = "Abrir archivo";
            this.openFile_btn.UseVisualStyleBackColor = true;
            this.openFile_btn.Click += new System.EventHandler(this.openFile_btn_Click);
            // 
            // playingSongLabel
            // 
            this.playingSongLabel.Location = new System.Drawing.Point(13, 56);
            this.playingSongLabel.Name = "playingSongLabel";
            this.playingSongLabel.Size = new System.Drawing.Size(308, 26);
            this.playingSongLabel.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 226);
            this.Controls.Add(this.playingSongLabel);
            this.Controls.Add(this.openFile_btn);
            this.Controls.Add(this.endSongLabel);
            this.Controls.Add(this.songStartLabel);
            this.Controls.Add(this.song_progressBar);
            this.Controls.Add(this.start_btn);
            this.Name = "Form1";
            this.Text = "VLC pero re trucho";
            ((System.ComponentModel.ISupportInitialize)(this.start_btn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox start_btn;
        private System.Windows.Forms.ProgressBar song_progressBar;
        private System.Windows.Forms.Label songStartLabel;
        private System.Windows.Forms.Label endSongLabel;
        private System.Windows.Forms.Button openFile_btn;
        private System.Windows.Forms.Label playingSongLabel;
        private System.Windows.Forms.Timer timer1;
    }
}

