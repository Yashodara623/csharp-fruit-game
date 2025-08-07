namespace fruitGame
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
            lblCatch = new Label();
            lblMiss = new Label();
            picO = new PictureBox();
            basket = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            picS = new PictureBox();
            picA = new PictureBox();
            picM = new PictureBox();
            label2 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label4 = new Label();
            btnclose = new Button();
            label1 = new Label();
            label3 = new Label();
            label5 = new Label();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)picO).BeginInit();
            ((System.ComponentModel.ISupportInitialize)basket).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picM).BeginInit();
            SuspendLayout();
            // 
            // lblCatch
            // 
            lblCatch.AutoSize = true;
            lblCatch.BackColor = Color.LimeGreen;
            lblCatch.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblCatch.ForeColor = Color.Black;
            lblCatch.Location = new Point(887, 113);
            lblCatch.Name = "lblCatch";
            lblCatch.Size = new Size(75, 23);
            lblCatch.TabIndex = 0;
            lblCatch.Text = "Caught: ";
            // 
            // lblMiss
            // 
            lblMiss.AutoSize = true;
            lblMiss.BackColor = Color.LimeGreen;
            lblMiss.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblMiss.Location = new Point(888, 152);
            lblMiss.Name = "lblMiss";
            lblMiss.Size = new Size(72, 23);
            lblMiss.TabIndex = 1;
            lblMiss.Text = "Missed: ";
            // 
            // picO
            // 
            picO.Image = Properties.Resources.orange;
            picO.Location = new Point(146, 113);
            picO.Name = "picO";
            picO.Size = new Size(70, 60);
            picO.SizeMode = PictureBoxSizeMode.StretchImage;
            picO.TabIndex = 2;
            picO.TabStop = false;
            picO.Tag = "fruits";
            // 
            // basket
            // 
            basket.Image = Properties.Resources.emptybasket;
            basket.Location = new Point(460, 272);
            basket.Name = "basket";
            basket.Size = new Size(199, 121);
            basket.SizeMode = PictureBoxSizeMode.StretchImage;
            basket.TabIndex = 3;
            basket.TabStop = false;
            // 
            // gameTimer
            // 
            gameTimer.Enabled = true;
            gameTimer.Interval = 30;
            gameTimer.Tick += gameTick;
            // 
            // picS
            // 
            picS.Image = Properties.Resources.strawberry;
            picS.Location = new Point(394, 103);
            picS.Name = "picS";
            picS.Size = new Size(58, 70);
            picS.SizeMode = PictureBoxSizeMode.StretchImage;
            picS.TabIndex = 4;
            picS.TabStop = false;
            picS.Tag = "fruits";
            // 
            // picA
            // 
            picA.Image = Properties.Resources.avacado;
            picA.Location = new Point(556, 113);
            picA.Name = "picA";
            picA.Size = new Size(67, 70);
            picA.SizeMode = PictureBoxSizeMode.StretchImage;
            picA.TabIndex = 5;
            picA.TabStop = false;
            picA.Tag = "fruits";
            // 
            // picM
            // 
            picM.Image = Properties.Resources.mango;
            picM.Location = new Point(680, 113);
            picM.Name = "picM";
            picM.Size = new Size(67, 70);
            picM.SizeMode = PictureBoxSizeMode.StretchImage;
            picM.TabIndex = 6;
            picM.TabStop = false;
            picM.Tag = "fruits";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Left;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 8;
            // 
            // label6
            // 
            label6.BackColor = Color.Black;
            label6.Dock = DockStyle.Top;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(1130, 10);
            label6.TabIndex = 13;
            // 
            // label7
            // 
            label7.BackColor = Color.Black;
            label7.Dock = DockStyle.Right;
            label7.Location = new Point(1116, 10);
            label7.Name = "label7";
            label7.Size = new Size(14, 668);
            label7.TabIndex = 16;
            // 
            // label8
            // 
            label8.BackColor = Color.Black;
            label8.Dock = DockStyle.Bottom;
            label8.Location = new Point(0, 663);
            label8.Name = "label8";
            label8.Size = new Size(1116, 15);
            label8.TabIndex = 20;
            // 
            // label4
            // 
            label4.BackColor = Color.Black;
            label4.Dock = DockStyle.Left;
            label4.Location = new Point(0, 10);
            label4.Name = "label4";
            label4.Size = new Size(14, 653);
            label4.TabIndex = 21;
            // 
            // btnclose
            // 
            btnclose.BackColor = Color.YellowGreen;
            btnclose.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnclose.ForeColor = Color.Black;
            btnclose.Location = new Point(1055, 22);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(55, 40);
            btnclose.TabIndex = 23;
            btnclose.Text = "X";
            btnclose.UseVisualStyleBackColor = false;
            btnclose.Click += button1_Click_1;
            // 
            // label1
            // 
            label1.BackColor = Color.ForestGreen;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(14, 10);
            label1.Name = "label1";
            label1.Size = new Size(1102, 72);
            label1.TabIndex = 22;
            label1.Text = "...Fruit Game...";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = Color.ForestGreen;
            label3.Dock = DockStyle.Bottom;
            label3.Location = new Point(14, 638);
            label3.Name = "label3";
            label3.Size = new Size(1102, 25);
            label3.TabIndex = 24;
            // 
            // label5
            // 
            label5.BackColor = Color.ForestGreen;
            label5.Dock = DockStyle.Left;
            label5.Location = new Point(14, 82);
            label5.Name = "label5";
            label5.Size = new Size(26, 556);
            label5.TabIndex = 25;
            // 
            // label9
            // 
            label9.BackColor = Color.ForestGreen;
            label9.Dock = DockStyle.Right;
            label9.Location = new Point(1090, 82);
            label9.Name = "label9";
            label9.Size = new Size(26, 556);
            label9.TabIndex = 26;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleGreen;
            BackgroundImage = Properties.Resources.bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1130, 678);
            Controls.Add(label9);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(btnclose);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(lblMiss);
            Controls.Add(lblCatch);
            Controls.Add(basket);
            Controls.Add(picO);
            Controls.Add(picM);
            Controls.Add(picA);
            Controls.Add(picS);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fruit Game";
            MouseMove += basketMove;
            ((System.ComponentModel.ISupportInitialize)picO).EndInit();
            ((System.ComponentModel.ISupportInitialize)basket).EndInit();
            ((System.ComponentModel.ISupportInitialize)picS).EndInit();
            ((System.ComponentModel.ISupportInitialize)picA).EndInit();
            ((System.ComponentModel.ISupportInitialize)picM).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCatch;
        private Label lblMiss;
        private PictureBox picO;
        private PictureBox basket;
        private System.Windows.Forms.Timer gameTimer;
        private PictureBox picS;
        private PictureBox picA;
        private PictureBox picM;
        private Label label2;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label4;
        private Button btnclose;
        private Label label1;
        private Label label3;
        private Label label5;
        private Label label9;
    }
}