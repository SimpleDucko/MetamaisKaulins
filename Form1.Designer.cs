namespace Programma83
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picMetamaisKaulins = new System.Windows.Forms.PictureBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.jumtspnkt = new System.Windows.Forms.Label();
            this.gridapnkt = new System.Windows.Forms.Label();
            this.winnerlabel = new System.Windows.Forms.Label();
            this.restart = new System.Windows.Forms.Button();
            this.notice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picMetamaisKaulins)).BeginInit();
            this.SuspendLayout();
            // 
            // picMetamaisKaulins
            // 
            this.picMetamaisKaulins.Image = global::Programma83.Properties.Resources.dice1;
            this.picMetamaisKaulins.Location = new System.Drawing.Point(144, 131);
            this.picMetamaisKaulins.Name = "picMetamaisKaulins";
            this.picMetamaisKaulins.Size = new System.Drawing.Size(100, 100);
            this.picMetamaisKaulins.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMetamaisKaulins.TabIndex = 0;
            this.picMetamaisKaulins.TabStop = false;
            this.picMetamaisKaulins.Click += new System.EventHandler(this.picMetamaisKaulins_Click);
            // 
            // timer
            // 
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // jumtspnkt
            // 
            this.jumtspnkt.AutoSize = true;
            this.jumtspnkt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.jumtspnkt.Location = new System.Drawing.Point(42, 53);
            this.jumtspnkt.Name = "jumtspnkt";
            this.jumtspnkt.Size = new System.Drawing.Size(122, 20);
            this.jumtspnkt.TabIndex = 2;
            this.jumtspnkt.Text = "Jumta punkti: ";
            // 
            // gridapnkt
            // 
            this.gridapnkt.AutoSize = true;
            this.gridapnkt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridapnkt.Location = new System.Drawing.Point(224, 53);
            this.gridapnkt.Name = "gridapnkt";
            this.gridapnkt.Size = new System.Drawing.Size(126, 20);
            this.gridapnkt.TabIndex = 3;
            this.gridapnkt.Text = "Grīdas punkti: ";
            // 
            // winnerlabel
            // 
            this.winnerlabel.AutoSize = true;
            this.winnerlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.winnerlabel.Location = new System.Drawing.Point(260, 168);
            this.winnerlabel.Name = "winnerlabel";
            this.winnerlabel.Size = new System.Drawing.Size(51, 20);
            this.winnerlabel.TabIndex = 4;
            this.winnerlabel.Text = "uzvar!";
            this.winnerlabel.Visible = false;
            // 
            // restart
            // 
            this.restart.Location = new System.Drawing.Point(156, 254);
            this.restart.Name = "restart";
            this.restart.Size = new System.Drawing.Size(75, 23);
            this.restart.TabIndex = 5;
            this.restart.Text = "Atkal?";
            this.restart.UseVisualStyleBackColor = true;
            this.restart.Visible = false;
            this.restart.Click += new System.EventHandler(this.restart_Click);
            // 
            // notice
            // 
            this.notice.AutoSize = true;
            this.notice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notice.Location = new System.Drawing.Point(87, 91);
            this.notice.Name = "notice";
            this.notice.Size = new System.Drawing.Size(224, 20);
            this.notice.TabIndex = 6;
            this.notice.Text = "Uzklikšini uz kauliņa, lai mestu!";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(395, 305);
            this.Controls.Add(this.notice);
            this.Controls.Add(this.restart);
            this.Controls.Add(this.winnerlabel);
            this.Controls.Add(this.gridapnkt);
            this.Controls.Add(this.jumtspnkt);
            this.Controls.Add(this.picMetamaisKaulins);
            this.Name = "Form1";
            this.Text = "Metamais kauliņš";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picMetamaisKaulins)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picMetamaisKaulins;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Label jumtspnkt;
        private System.Windows.Forms.Label gridapnkt;
        private System.Windows.Forms.Label winnerlabel;
        private System.Windows.Forms.Button restart;
        private System.Windows.Forms.Label notice;
    }
}

