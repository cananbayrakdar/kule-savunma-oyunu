namespace Kule_Savunma_Oyunu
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelUst = new Panel();
            lblSkor = new Label();
            lblDalga = new Label();
            lblCan = new Label();
            lblAltin = new Label();
            panelAlt = new Panel();
            btnCanCalan = new Button();
            btnYukselt = new Button();
            btnBuyu = new Button();
            btnTop = new Button();
            btnOk = new Button();
            timerOyun = new System.Windows.Forms.Timer(components);
            timer1 = new System.Windows.Forms.Timer(components);
            panelOyun = new Panel();
            panelBaslangic = new Panel();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            btnBasla = new Button();
            notifyIcon1 = new NotifyIcon(components);
            panelUst.SuspendLayout();
            panelAlt.SuspendLayout();
            panelOyun.SuspendLayout();
            panelBaslangic.SuspendLayout();
            SuspendLayout();
            // 
            // panelUst
            // 
            panelUst.AutoScrollMargin = new Size(0, 60);
            panelUst.BackColor = SystemColors.ActiveCaption;
            panelUst.Controls.Add(lblSkor);
            panelUst.Controls.Add(lblDalga);
            panelUst.Controls.Add(lblCan);
            panelUst.Controls.Add(lblAltin);
            panelUst.Dock = DockStyle.Top;
            panelUst.ForeColor = Color.DarkBlue;
            panelUst.Location = new Point(0, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(891, 60);
            panelUst.TabIndex = 0;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSkor.Location = new Point(794, 20);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(63, 22);
            lblSkor.TabIndex = 3;
            lblSkor.Text = "Skor:0";
            // 
            // lblDalga
            // 
            lblDalga.AutoSize = true;
            lblDalga.BackColor = SystemColors.ActiveCaption;
            lblDalga.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDalga.Location = new Point(568, 20);
            lblDalga.Name = "lblDalga";
            lblDalga.Size = new Size(77, 22);
            lblDalga.TabIndex = 2;
            lblDalga.Text = " Dalga:1";
            // 
            // lblCan
            // 
            lblCan.AutoSize = true;
            lblCan.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCan.Location = new Point(370, 20);
            lblCan.Name = "lblCan";
            lblCan.Size = new Size(89, 22);
            lblCan.TabIndex = 1;
            lblCan.Text = "❤️Can:20";
            // 
            // lblAltin
            // 
            lblAltin.AutoSize = true;
            lblAltin.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAltin.Location = new Point(173, 20);
            lblAltin.Name = "lblAltin";
            lblAltin.Size = new Size(111, 22);
            lblAltin.TabIndex = 0;
            lblAltin.Text = "\U0001fa99 Altın:300";
            // 
            // panelAlt
            // 
            panelAlt.BackColor = SystemColors.ActiveCaption;
            panelAlt.Controls.Add(btnCanCalan);
            panelAlt.Controls.Add(btnYukselt);
            panelAlt.Controls.Add(btnBuyu);
            panelAlt.Controls.Add(btnTop);
            panelAlt.Controls.Add(btnOk);
            panelAlt.Dock = DockStyle.Bottom;
            panelAlt.Location = new Point(0, 538);
            panelAlt.Name = "panelAlt";
            panelAlt.Size = new Size(891, 100);
            panelAlt.TabIndex = 1;
            // 
            // btnCanCalan
            // 
            btnCanCalan.Anchor = AnchorStyles.Left;
            btnCanCalan.BackColor = SystemColors.GradientInactiveCaption;
            btnCanCalan.Location = new Point(579, 24);
            btnCanCalan.Name = "btnCanCalan";
            btnCanCalan.Size = new Size(147, 60);
            btnCanCalan.TabIndex = 4;
            btnCanCalan.Text = "❤️‍\U0001fa79CanÇalan(220)";
            btnCanCalan.UseVisualStyleBackColor = false;
            btnCanCalan.Click += btnCanCalan_Click;
            // 
            // btnYukselt
            // 
            btnYukselt.Anchor = AnchorStyles.Left;
            btnYukselt.AutoSize = true;
            btnYukselt.BackColor = SystemColors.Highlight;
            btnYukselt.ForeColor = SystemColors.ButtonFace;
            btnYukselt.Location = new Point(750, 24);
            btnYukselt.Name = "btnYukselt";
            btnYukselt.Size = new Size(120, 60);
            btnYukselt.TabIndex = 3;
            btnYukselt.Text = "🔝 Yükselt(50)";
            btnYukselt.UseVisualStyleBackColor = false;
            btnYukselt.Click += btnYukselt_Click;
            // 
            // btnBuyu
            // 
            btnBuyu.Anchor = AnchorStyles.Left;
            btnBuyu.BackColor = SystemColors.GradientInactiveCaption;
            btnBuyu.Location = new Point(410, 23);
            btnBuyu.Name = "btnBuyu";
            btnBuyu.Size = new Size(147, 60);
            btnBuyu.TabIndex = 2;
            btnBuyu.Text = "🔷 Büyü(200)";
            btnBuyu.UseVisualStyleBackColor = false;
            btnBuyu.Click += btnBuyu_Click;
            // 
            // btnTop
            // 
            btnTop.Anchor = AnchorStyles.Left;
            btnTop.BackColor = SystemColors.GradientInactiveCaption;
            btnTop.Font = new Font("Segoe UI", 10F);
            btnTop.Location = new Point(230, 23);
            btnTop.Name = "btnTop";
            btnTop.Size = new Size(147, 60);
            btnTop.TabIndex = 1;
            btnTop.Text = "💣 Top(250)";
            btnTop.UseVisualStyleBackColor = false;
            btnTop.Click += btnTop_Click;
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Left;
            btnOk.AutoSize = true;
            btnOk.BackColor = SystemColors.GradientInactiveCaption;
            btnOk.Font = new Font("Segoe UI", 10F);
            btnOk.Location = new Point(41, 21);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(147, 60);
            btnOk.TabIndex = 0;
            btnOk.Text = "🏹 Ok(100)";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // timerOyun
            // 
            timerOyun.Enabled = true;
            timerOyun.Interval = 50;
            timerOyun.Tick += timerOyun_Tick;
            // 
            // panelOyun
            // 
            panelOyun.AutoScroll = true;
            panelOyun.BackColor = SystemColors.ButtonFace;
            panelOyun.BackgroundImage = Properties.Resources.arkaplan;
            panelOyun.Controls.Add(panelBaslangic);
            panelOyun.Dock = DockStyle.Fill;
            panelOyun.Location = new Point(0, 60);
            panelOyun.Name = "panelOyun";
            panelOyun.Size = new Size(891, 478);
            panelOyun.TabIndex = 0;
            panelOyun.Paint += panelOyun_Paint;
            panelOyun.MouseClick += panelOyun_MouseClick;
            // 
            // panelBaslangic
            // 
            panelBaslangic.BackColor = SystemColors.GradientActiveCaption;
            panelBaslangic.BackgroundImage = Properties.Resources.arkaplan;
            panelBaslangic.Controls.Add(label2);
            panelBaslangic.Controls.Add(label1);
            panelBaslangic.Controls.Add(label3);
            panelBaslangic.Controls.Add(btnBasla);
            panelBaslangic.Dock = DockStyle.Fill;
            panelBaslangic.Location = new Point(0, 0);
            panelBaslangic.Name = "panelBaslangic";
            panelBaslangic.Size = new Size(891, 478);
            panelBaslangic.TabIndex = 0;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.Firebrick;
            label2.Location = new Point(621, 293);
            label2.Name = "label2";
            label2.Size = new Size(189, 20);
            label2.TabIndex = 3;
            label2.Text = "Hazırsan savunma başlasın!";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(409, 46);
            label1.Name = "label1";
            label1.Size = new Size(448, 120);
            label1.TabIndex = 2;
            label1.Text = "NASIL OYNANIR? \n\n🔹 Düşmanlar yolu takip ederek yardım noktasına ulaşmaya çalışır\n🔹 Kule yerleştirerek onları durdur\n🔹 Altın kazan, kuleleri yükselt\n🔹 Canın biterse oyun sona erer";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(41, 15);
            label3.Name = "label3";
            label3.Size = new Size(248, 460);
            label3.TabIndex = 1;
            label3.Text = resources.GetString("label3.Text");
            // 
            // btnBasla
            // 
            btnBasla.Anchor = AnchorStyles.Left;
            btnBasla.BackColor = Color.DarkRed;
            btnBasla.ForeColor = SystemColors.ButtonFace;
            btnBasla.Location = new Point(631, 333);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(153, 75);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "Oyuna Başla";
            btnBasla.UseVisualStyleBackColor = false;
            btnBasla.Click += btnBasla_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(891, 638);
            Controls.Add(panelOyun);
            Controls.Add(panelAlt);
            Controls.Add(panelUst);
            Name = "Form1";
            Text = "Kule Savunma Oyunu";
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
            panelAlt.ResumeLayout(false);
            panelAlt.PerformLayout();
            panelOyun.ResumeLayout(false);
            panelBaslangic.ResumeLayout(false);
            panelBaslangic.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUst;
        private Label lblSkor;
        private Label lblDalga;
        private Label lblCan;
        private Label lblAltin;
        private Panel panelAlt;
        private Button btnBuyu;
        private Button btnTop;
        private Button btnOk;
        private System.Windows.Forms.Timer timerOyun;
        private System.Windows.Forms.Timer timer1;
        private Button btnYukselt;
        private Panel panelOyun;
        private NotifyIcon notifyIcon1;
        private Button btnCanCalan;
        private Panel panelBaslangic;
        private Button btnBasla;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
