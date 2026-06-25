namespace Лаба2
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            zedGraphControl1 = new ZedGraph.ZedGraphControl();
            zedGraphControl2 = new ZedGraph.ZedGraphControl();
            label6 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(192, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(169, 46);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(176, 79);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(635, 46);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(587, 12);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(174, 20);
            label1.TabIndex = 5;
            label1.Text = "Количество эл. массива";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 49);
            label2.Name = "label2";
            label2.Size = new Size(151, 20);
            label2.TabIndex = 6;
            label2.Text = "Количество потоков";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 81);
            label3.Name = "label3";
            label3.Size = new Size(158, 20);
            label3.TabIndex = 7;
            label3.Text = "Параметр сложности";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(351, 15);
            label4.Name = "label4";
            label4.Size = new Size(230, 20);
            label4.TabIndex = 8;
            label4.Text = "Шаг изменения кол-ва потоков";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(351, 49);
            label5.Name = "label5";
            label5.Size = new Size(278, 20);
            label5.TabIndex = 9;
            label5.Text = "Шаг изменения параметра сложности";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.FlatAppearance.BorderColor = SystemColors.ActiveCaption;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(478, 81);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 10;
            button1.Text = "Начать";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // zedGraphControl1
            // 
            zedGraphControl1.Location = new Point(12, 135);
            zedGraphControl1.Margin = new Padding(4, 5, 4, 5);
            zedGraphControl1.Name = "zedGraphControl1";
            zedGraphControl1.ScrollGrace = 0D;
            zedGraphControl1.ScrollMaxX = 0D;
            zedGraphControl1.ScrollMaxY = 0D;
            zedGraphControl1.ScrollMaxY2 = 0D;
            zedGraphControl1.ScrollMinX = 0D;
            zedGraphControl1.ScrollMinY = 0D;
            zedGraphControl1.ScrollMinY2 = 0D;
            zedGraphControl1.Size = new Size(569, 488);
            zedGraphControl1.TabIndex = 11;
            zedGraphControl1.UseExtendedPrintDialog = true;
            // 
            // zedGraphControl2
            // 
            zedGraphControl2.Location = new Point(589, 135);
            zedGraphControl2.Margin = new Padding(4, 5, 4, 5);
            zedGraphControl2.Name = "zedGraphControl2";
            zedGraphControl2.ScrollGrace = 0D;
            zedGraphControl2.ScrollMaxX = 0D;
            zedGraphControl2.ScrollMaxY = 0D;
            zedGraphControl2.ScrollMaxY2 = 0D;
            zedGraphControl2.ScrollMinX = 0D;
            zedGraphControl2.ScrollMinY = 0D;
            zedGraphControl2.ScrollMinY2 = 0D;
            zedGraphControl2.Size = new Size(565, 488);
            zedGraphControl2.TabIndex = 12;
            zedGraphControl2.UseExtendedPrintDialog = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1028, 90);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 13;
            label6.Text = "label6";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1167, 637);
            Controls.Add(label6);
            Controls.Add(zedGraphControl2);
            Controls.Add(zedGraphControl1);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Многопоточность";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private ZedGraph.ZedGraphControl zedGraphControl1;
        private ZedGraph.ZedGraphControl zedGraphControl2;
        private Label label6;
    }
}