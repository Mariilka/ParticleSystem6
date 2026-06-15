namespace ParticleSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picDisplay = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tbRadius = new System.Windows.Forms.TrackBar();
            this.tbSpeed = new System.Windows.Forms.TrackBar();
            this.tbCount = new System.Windows.Forms.TrackBar();
            this.lblRadius = new System.Windows.Forms.Label();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picDisplay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRadius)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbCount)).BeginInit();
            this.SuspendLayout();
            // 
            // picDisplay
            // 
            this.picDisplay.BackColor = System.Drawing.Color.Black;
            this.picDisplay.Location = new System.Drawing.Point(12, 12);
            this.picDisplay.Name = "picDisplay";
            this.picDisplay.Size = new System.Drawing.Size(560, 500);
            this.picDisplay.TabIndex = 0;
            this.picDisplay.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 30;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tbRadius
            // 
            this.tbRadius.Location = new System.Drawing.Point(588, 35);
            this.tbRadius.Maximum = 200;
            this.tbRadius.Minimum = 10;
            this.tbRadius.Value = 100;
            this.tbRadius.Scroll += new System.EventHandler(this.tbRadius_Scroll);
            // 
            // tbSpeed
            // 
            this.tbSpeed.Location = new System.Drawing.Point(588, 110);
            this.tbSpeed.Maximum = 15;
            this.tbSpeed.Minimum = 0;
            this.tbSpeed.Value = 4;
            this.tbSpeed.Scroll += new System.EventHandler(this.tbSpeed_Scroll);
            // 
            // tbCount
            // 
            this.tbCount.Location = new System.Drawing.Point(588, 185);
            this.tbCount.Maximum = 20;
            this.tbCount.Minimum = 1;
            this.tbCount.Value = 5;
            this.tbCount.Scroll += new System.EventHandler(this.tbCount_Scroll);
            // 
            // lblRadius
            // 
            this.lblRadius.Text = "Радиус орбиты: 100";
            this.lblRadius.Location = new System.Drawing.Point(588, 15);
            this.lblRadius.Size = new System.Drawing.Size(180, 20);
            // 
            // lblSpeed
            // 
            this.lblSpeed.Text = "Скорость движения: 4";
            this.lblSpeed.Location = new System.Drawing.Point(588, 90);
            this.lblSpeed.Size = new System.Drawing.Size(180, 20);
            // 
            // lblCount
            // 
            this.lblCount.Text = "Частиц за тик: 5";
            this.lblCount.Location = new System.Drawing.Point(588, 165);
            this.lblCount.Size = new System.Drawing.Size(180, 20);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(800, 525);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.lblRadius);
            this.Controls.Add(this.tbCount);
            this.Controls.Add(this.tbSpeed);
            this.Controls.Add(this.tbRadius);
            this.Controls.Add(this.picDisplay);
            this.Name = "Form1";
            this.Text = "Система частиц: Круговой Эмиттер";
            ((System.ComponentModel.ISupportInitialize)(this.picDisplay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRadius)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picDisplay;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TrackBar tbRadius;
        private System.Windows.Forms.TrackBar tbSpeed;
        private System.Windows.Forms.TrackBar tbCount;
        private System.Windows.Forms.Label lblRadius;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblCount;
    }
}