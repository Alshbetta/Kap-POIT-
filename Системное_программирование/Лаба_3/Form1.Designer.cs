namespace Лаба_3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            philos1 = new ListBox();
            philos2 = new ListBox();
            philos3 = new ListBox();
            philos4 = new ListBox();
            philos5 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.ImageLocation = "";
            pictureBox1.Location = new Point(274, 47);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(276, 277);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // philos1
            // 
            philos1.BorderStyle = BorderStyle.FixedSingle;
            philos1.FormattingEnabled = true;
            philos1.ItemHeight = 20;
            philos1.Location = new Point(221, 153);
            philos1.Name = "philos1";
            philos1.Size = new Size(44, 42);
            philos1.TabIndex = 7;
            // 
            // philos2
            // 
            philos2.FormattingEnabled = true;
            philos2.ItemHeight = 20;
            philos2.Location = new Point(385, 12);
            philos2.Name = "philos2";
            philos2.Size = new Size(44, 44);
            philos2.TabIndex = 8;
            // 
            // philos3
            // 
            philos3.FormattingEnabled = true;
            philos3.ItemHeight = 20;
            philos3.Location = new Point(531, 151);
            philos3.Name = "philos3";
            philos3.Size = new Size(44, 44);
            philos3.TabIndex = 9;
            // 
            // philos4
            // 
            philos4.FormattingEnabled = true;
            philos4.ItemHeight = 20;
            philos4.Location = new Point(492, 294);
            philos4.Name = "philos4";
            philos4.Size = new Size(44, 44);
            philos4.TabIndex = 10;
            // 
            // philos5
            // 
            philos5.FormattingEnabled = true;
            philos5.ItemHeight = 20;
            philos5.Location = new Point(283, 294);
            philos5.Name = "philos5";
            philos5.Size = new Size(44, 44);
            philos5.TabIndex = 11;
            // 
            // button1
            // 
            button1.Location = new Point(30, 59);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 13;
            button1.Text = "Start";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(30, 151);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 14;
            button2.Text = "Stop";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(philos5);
            Controls.Add(philos4);
            Controls.Add(philos3);
            Controls.Add(philos2);
            Controls.Add(philos1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox Philosopher1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private ListBox philos1;
        private ListBox philos2;
        private ListBox philos3;
        private ListBox philos4;
        private ListBox philos5;
        private Button button1;
        private Button button2;
    }
}