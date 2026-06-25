namespace Лаба_3_3_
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
            numberText = new TextBox();
            label1 = new Label();
            buttonStart = new Button();
            label2 = new Label();
            numSquare = new Label();
            labelProcess1 = new Label();
            labelProcess2 = new Label();
            labelPr1State = new Label();
            labelPr2State = new Label();
            buttonEnter = new Button();
            label3 = new Label();
            buttonEnter2 = new Button();
            symbolBox = new TextBox();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // numberText
            // 
            numberText.Location = new Point(529, 53);
            numberText.Name = "numberText";
            numberText.Size = new Size(125, 27);
            numberText.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(393, 51);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 1;
            label1.Text = "Введите число";
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(12, 45);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(94, 29);
            buttonStart.TabIndex = 2;
            buttonStart.Text = "Начать";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(12, 96);
            label2.Name = "label2";
            label2.Size = new Size(231, 25);
            label2.TabIndex = 3;
            label2.Text = "Квадрат введённого числа";
            // 
            // numSquare
            // 
            numSquare.AutoSize = true;
            numSquare.BackColor = SystemColors.ActiveCaption;
            numSquare.Location = new Point(265, 101);
            numSquare.Name = "numSquare";
            numSquare.Size = new Size(50, 20);
            numSquare.TabIndex = 4;
            numSquare.Text = "label3";
            // 
            // labelProcess1
            // 
            labelProcess1.AutoSize = true;
            labelProcess1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            labelProcess1.Location = new Point(12, 164);
            labelProcess1.Name = "labelProcess1";
            labelProcess1.Size = new Size(118, 25);
            labelProcess1.TabIndex = 5;
            labelProcess1.Text = "Процесс №1";
            // 
            // labelProcess2
            // 
            labelProcess2.AutoSize = true;
            labelProcess2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            labelProcess2.Location = new Point(12, 209);
            labelProcess2.Name = "labelProcess2";
            labelProcess2.Size = new Size(118, 25);
            labelProcess2.TabIndex = 6;
            labelProcess2.Text = "Процесс №2";
            // 
            // labelPr1State
            // 
            labelPr1State.AutoSize = true;
            labelPr1State.Location = new Point(164, 146);
            labelPr1State.Name = "labelPr1State";
            labelPr1State.Size = new Size(0, 20);
            labelPr1State.TabIndex = 7;
            // 
            // labelPr2State
            // 
            labelPr2State.AutoSize = true;
            labelPr2State.Location = new Point(164, 190);
            labelPr2State.Name = "labelPr2State";
            labelPr2State.Size = new Size(0, 20);
            labelPr2State.TabIndex = 8;
            // 
            // buttonEnter
            // 
            buttonEnter.Location = new Point(671, 52);
            buttonEnter.Name = "buttonEnter";
            buttonEnter.Size = new Size(94, 29);
            buttonEnter.TabIndex = 9;
            buttonEnter.Text = "Enter";
            buttonEnter.UseVisualStyleBackColor = true;
            buttonEnter.Click += buttonEnter_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(393, 101);
            label3.Name = "label3";
            label3.Size = new Size(143, 25);
            label3.TabIndex = 10;
            label3.Text = "Введите символ";
            // 
            // buttonEnter2
            // 
            buttonEnter2.Location = new Point(637, 101);
            buttonEnter2.Name = "buttonEnter2";
            buttonEnter2.Size = new Size(94, 29);
            buttonEnter2.TabIndex = 11;
            buttonEnter2.Text = "Enter";
            buttonEnter2.UseVisualStyleBackColor = true;
            buttonEnter2.Click += buttonEnter2_Click;
            // 
            // symbolBox
            // 
            symbolBox.Location = new Point(542, 102);
            symbolBox.Name = "symbolBox";
            symbolBox.Size = new Size(67, 27);
            symbolBox.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 134);
            label4.Name = "label4";
            label4.Size = new Size(396, 20);
            label4.TabIndex = 13;
            label4.Text = "Символ, ASCII-код которого больше введённого на два";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(425, 134);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 14;
            label5.Text = "label5";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(symbolBox);
            Controls.Add(buttonEnter2);
            Controls.Add(label3);
            Controls.Add(buttonEnter);
            Controls.Add(labelPr2State);
            Controls.Add(labelPr1State);
            Controls.Add(labelProcess2);
            Controls.Add(labelProcess1);
            Controls.Add(numSquare);
            Controls.Add(label2);
            Controls.Add(buttonStart);
            Controls.Add(label1);
            Controls.Add(numberText);
            Name = "Form1";
            Text = "Алгоритм строгого чередования";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox numberText;
        private Label label1;
        private Button buttonStart;
        private Label label2;
        private Label numSquare;
        private Label labelProcess1;
        private Label labelProcess2;
        private Label labelPr1State;
        private Label labelPr2State;
        private Button buttonEnter;
        private Label label3;
        private Button buttonEnter2;
        private TextBox symbolBox;
        private Label label4;
        private Label label5;
    }
}