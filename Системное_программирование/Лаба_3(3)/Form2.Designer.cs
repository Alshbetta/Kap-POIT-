namespace Лаба_3_3_
{
    partial class Form2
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
            symbolBox = new TextBox();
            buttonEnter2 = new Button();
            label3 = new Label();
            buttonEnter = new Button();
            labelPr2State = new Label();
            labelPr1State = new Label();
            labelProcess2 = new Label();
            labelProcess1 = new Label();
            numSquare = new Label();
            label2 = new Label();
            buttonStart = new Button();
            label1 = new Label();
            numberText = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // symbolBox
            // 
            symbolBox.Location = new Point(542, 88);
            symbolBox.Name = "symbolBox";
            symbolBox.Size = new Size(67, 27);
            symbolBox.TabIndex = 25;
            // 
            // buttonEnter2
            // 
            buttonEnter2.Location = new Point(627, 86);
            buttonEnter2.Name = "buttonEnter2";
            buttonEnter2.Size = new Size(94, 29);
            buttonEnter2.TabIndex = 24;
            buttonEnter2.Text = "Enter";
            buttonEnter2.UseVisualStyleBackColor = true;
            buttonEnter2.Click += buttonEnter2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(393, 87);
            label3.Name = "label3";
            label3.Size = new Size(143, 25);
            label3.TabIndex = 23;
            label3.Text = "Введите символ";
            // 
            // buttonEnter
            // 
            buttonEnter.Location = new Point(671, 38);
            buttonEnter.Name = "buttonEnter";
            buttonEnter.Size = new Size(94, 29);
            buttonEnter.TabIndex = 22;
            buttonEnter.Text = "Enter";
            buttonEnter.UseVisualStyleBackColor = true;
            buttonEnter.Click += buttonEnter_Click;
            // 
            // labelPr2State
            // 
            labelPr2State.AutoSize = true;
            labelPr2State.Location = new Point(164, 176);
            labelPr2State.Name = "labelPr2State";
            labelPr2State.Size = new Size(0, 20);
            labelPr2State.TabIndex = 21;
            // 
            // labelPr1State
            // 
            labelPr1State.AutoSize = true;
            labelPr1State.Location = new Point(164, 132);
            labelPr1State.Name = "labelPr1State";
            labelPr1State.Size = new Size(0, 20);
            labelPr1State.TabIndex = 20;
            // 
            // labelProcess2
            // 
            labelProcess2.AutoSize = true;
            labelProcess2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            labelProcess2.Location = new Point(12, 206);
            labelProcess2.Name = "labelProcess2";
            labelProcess2.Size = new Size(118, 25);
            labelProcess2.TabIndex = 19;
            labelProcess2.Text = "Процесс №2";
            // 
            // labelProcess1
            // 
            labelProcess1.AutoSize = true;
            labelProcess1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            labelProcess1.Location = new Point(12, 171);
            labelProcess1.Name = "labelProcess1";
            labelProcess1.Size = new Size(118, 25);
            labelProcess1.TabIndex = 18;
            labelProcess1.Text = "Процесс №1";
            // 
            // numSquare
            // 
            numSquare.AutoSize = true;
            numSquare.BackColor = SystemColors.ActiveCaption;
            numSquare.Location = new Point(265, 87);
            numSquare.Name = "numSquare";
            numSquare.Size = new Size(50, 20);
            numSquare.TabIndex = 17;
            numSquare.Text = "label3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(12, 82);
            label2.Name = "label2";
            label2.Size = new Size(231, 25);
            label2.TabIndex = 16;
            label2.Text = "Квадрат введённого числа";
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(12, 31);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(94, 29);
            buttonStart.TabIndex = 15;
            buttonStart.Text = "Начать";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(393, 37);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 14;
            label1.Text = "Введите число";
            // 
            // numberText
            // 
            numberText.Location = new Point(529, 39);
            numberText.Name = "numberText";
            numberText.Size = new Size(125, 27);
            numberText.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(425, 132);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 28;
            label5.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(396, 20);
            label4.TabIndex = 27;
            label4.Text = "Символ, ASCII-код которого больше введённого на два";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(164, 144);
            label6.Name = "label6";
            label6.Size = new Size(0, 20);
            label6.TabIndex = 26;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label6);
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
            Name = "Form2";
            Text = "Алгоритм Петерсона";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox symbolBox;
        private Button buttonEnter2;
        private Label label3;
        private Button buttonEnter;
        private Label labelPr2State;
        private Label labelPr1State;
        private Label labelProcess2;
        private Label labelProcess1;
        private Label numSquare;
        private Label label2;
        private Button buttonStart;
        private Label label1;
        private TextBox numberText;
        private Label label5;
        private Label label4;
        private Label label6;
    }
}