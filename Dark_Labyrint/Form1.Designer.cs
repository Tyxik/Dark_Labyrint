namespace Dark_Labyrint
{
    partial class FormGame
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlGame = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlUI = new System.Windows.Forms.Panel();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.prgLives = new System.Windows.Forms.ProgressBar();
            this.prgBattery = new System.Windows.Forms.ProgressBar();
            this.lblBattery = new System.Windows.Forms.Label();
            this.lblLives = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.Results = new System.Windows.Forms.Button();
            this.trbLightRadius = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.tmrGame = new System.Windows.Forms.Timer(this.components);
            this.pnlGame.SuspendLayout();
            this.pnlUI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trbLightRadius)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlGame
            // 
            this.pnlGame.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlGame.Controls.Add(this.panel1);
            this.pnlGame.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlGame.Location = new System.Drawing.Point(0, 0);
            this.pnlGame.Name = "pnlGame";
            this.pnlGame.Size = new System.Drawing.Size(850, 608);
            this.pnlGame.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.Location = new System.Drawing.Point(856, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(218, 639);
            this.panel1.TabIndex = 1;
            // 
            // pnlUI
            // 
            this.pnlUI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlUI.Controls.Add(this.label1);
            this.pnlUI.Controls.Add(this.trbLightRadius);
            this.pnlUI.Controls.Add(this.Results);
            this.pnlUI.Controls.Add(this.btnRestart);
            this.pnlUI.Controls.Add(this.btnPause);
            this.pnlUI.Controls.Add(this.btnStart);
            this.pnlUI.Controls.Add(this.prgLives);
            this.pnlUI.Controls.Add(this.prgBattery);
            this.pnlUI.Controls.Add(this.lblBattery);
            this.pnlUI.Controls.Add(this.lblLives);
            this.pnlUI.Controls.Add(this.lblScore);
            this.pnlUI.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlUI.Location = new System.Drawing.Point(856, 0);
            this.pnlUI.Name = "pnlUI";
            this.pnlUI.Size = new System.Drawing.Size(209, 608);
            this.pnlUI.TabIndex = 1;
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new System.Drawing.Point(13, 201);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(78, 38);
            this.btnRestart.TabIndex = 7;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(116, 148);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(81, 37);
            this.btnPause.TabIndex = 6;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(13, 148);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(77, 37);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            // 
            // prgLives
            // 
            this.prgLives.Location = new System.Drawing.Point(106, 47);
            this.prgLives.Maximum = 3;
            this.prgLives.Name = "prgLives";
            this.prgLives.Size = new System.Drawing.Size(100, 23);
            this.prgLives.TabIndex = 4;
            this.prgLives.Value = 3;
            // 
            // prgBattery
            // 
            this.prgBattery.Location = new System.Drawing.Point(106, 88);
            this.prgBattery.Name = "prgBattery";
            this.prgBattery.Size = new System.Drawing.Size(100, 23);
            this.prgBattery.TabIndex = 3;
            this.prgBattery.Value = 100;
            // 
            // lblBattery
            // 
            this.lblBattery.AutoSize = true;
            this.lblBattery.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblBattery.Location = new System.Drawing.Point(0, 88);
            this.lblBattery.Name = "lblBattery";
            this.lblBattery.Size = new System.Drawing.Size(107, 20);
            this.lblBattery.TabIndex = 2;
            this.lblBattery.Text = "Battery: 100";
            this.lblBattery.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblLives
            // 
            this.lblLives.AutoSize = true;
            this.lblLives.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLives.Location = new System.Drawing.Point(3, 46);
            this.lblLives.Name = "lblLives";
            this.lblLives.Size = new System.Drawing.Size(87, 24);
            this.lblLives.TabIndex = 1;
            this.lblLives.Text = "Lives:  3";
            this.lblLives.Click += new System.EventHandler(this.lblLives_Click);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblScore.Location = new System.Drawing.Point(3, 9);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(88, 24);
            this.lblScore.TabIndex = 0;
            this.lblScore.Text = "Score: 0";
            this.lblScore.Click += new System.EventHandler(this.lblScore_Click);
            // 
            // Results
            // 
            this.Results.Location = new System.Drawing.Point(116, 201);
            this.Results.Name = "Results";
            this.Results.Size = new System.Drawing.Size(81, 37);
            this.Results.TabIndex = 8;
            this.Results.Text = "Results";
            this.Results.UseVisualStyleBackColor = true;
            // 
            // trbLightRadius
            // 
            this.trbLightRadius.Location = new System.Drawing.Point(28, 296);
            this.trbLightRadius.Maximum = 250;
            this.trbLightRadius.Minimum = 50;
            this.trbLightRadius.Name = "trbLightRadius";
            this.trbLightRadius.Size = new System.Drawing.Size(152, 45);
            this.trbLightRadius.TabIndex = 9;
            this.trbLightRadius.TickFrequency = 25;
            this.trbLightRadius.Value = 150;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(52, 261);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "Light radius";
            // 
            // tmrGame
            // 
            this.tmrGame.Interval = 30;
            // 
            // FormGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1065, 608);
            this.Controls.Add(this.pnlUI);
            this.Controls.Add(this.pnlGame);
            this.KeyPreview = true;
            this.Name = "FormGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dark Labyrinth";
            this.Load += new System.EventHandler(this.FormGame_Load);
            this.pnlGame.ResumeLayout(false);
            this.pnlUI.ResumeLayout(false);
            this.pnlUI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trbLightRadius)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlGame;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlUI;
        private System.Windows.Forms.Label lblBattery;
        private System.Windows.Forms.Label lblLives;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.ProgressBar prgBattery;
        private System.Windows.Forms.ProgressBar prgLives;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button Results;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar trbLightRadius;
        private System.Windows.Forms.Timer tmrGame;
    }
}

