namespace AndalesCalculator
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
            InputField = new TextBox();
            label = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button9 = new Button();
            button8 = new Button();
            button7 = new Button();
            buttonClear = new Button();
            buttonMinus = new Button();
            button0 = new Button();
            buttonPlus = new Button();
            buttonBack = new Button();
            buttonDvd = new Button();
            buttonMult = new Button();
            buttonEqual = new Button();
            buttonDecimal = new Button();
            SuspendLayout();
            // 
            // InputField
            // 
            InputField.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            InputField.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InputField.Location = new Point(12, 49);
            InputField.Name = "InputField";
            InputField.Size = new Size(363, 51);
            InputField.TabIndex = 0;
            InputField.Text = "0";
            InputField.TextAlign = HorizontalAlignment.Right;
            InputField.TextChanged += InputField_TextChanged;
            InputField.KeyPress += InputField_KeyPress;
            // 
            // label
            // 
            label.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label.Location = new Point(12, 12);
            label.Name = "label";
            label.Size = new Size(363, 31);
            label.TabIndex = 1;
            label.Text = "0";
            label.TextAlign = HorizontalAlignment.Right;
            label.TextChanged += label_TextChanged;
            label.KeyPress += label_KeyPress;
            // 
            // button1
            // 
            button1.Location = new Point(12, 115);
            button1.Name = "button1";
            button1.Size = new Size(117, 47);
            button1.TabIndex = 2;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(135, 115);
            button2.Name = "button2";
            button2.Size = new Size(117, 47);
            button2.TabIndex = 3;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button1_Click;
            // 
            // button3
            // 
            button3.Location = new Point(258, 115);
            button3.Name = "button3";
            button3.Size = new Size(117, 47);
            button3.TabIndex = 4;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button1_Click;
            // 
            // button6
            // 
            button6.Location = new Point(258, 168);
            button6.Name = "button6";
            button6.Size = new Size(117, 47);
            button6.TabIndex = 7;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button1_Click;
            // 
            // button5
            // 
            button5.Location = new Point(135, 168);
            button5.Name = "button5";
            button5.Size = new Size(117, 47);
            button5.TabIndex = 6;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button1_Click;
            // 
            // button4
            // 
            button4.Location = new Point(12, 168);
            button4.Name = "button4";
            button4.Size = new Size(117, 47);
            button4.TabIndex = 5;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button1_Click;
            // 
            // button9
            // 
            button9.Location = new Point(258, 221);
            button9.Name = "button9";
            button9.Size = new Size(117, 47);
            button9.TabIndex = 10;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button1_Click;
            // 
            // button8
            // 
            button8.Location = new Point(135, 221);
            button8.Name = "button8";
            button8.Size = new Size(117, 47);
            button8.TabIndex = 9;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button1_Click;
            // 
            // button7
            // 
            button7.Location = new Point(12, 221);
            button7.Name = "button7";
            button7.Size = new Size(117, 47);
            button7.TabIndex = 8;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button1_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(12, 433);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(363, 47);
            buttonClear.TabIndex = 11;
            buttonClear.Text = "CLEAR";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClearAll;
            // 
            // buttonMinus
            // 
            buttonMinus.Location = new Point(258, 327);
            buttonMinus.Name = "buttonMinus";
            buttonMinus.Size = new Size(117, 47);
            buttonMinus.TabIndex = 14;
            buttonMinus.Text = "-";
            buttonMinus.UseVisualStyleBackColor = true;
            buttonMinus.Click += buttonOperands;
            // 
            // button0
            // 
            button0.Location = new Point(135, 274);
            button0.Name = "button0";
            button0.Size = new Size(117, 47);
            button0.TabIndex = 13;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += button1_Click;
            // 
            // buttonPlus
            // 
            buttonPlus.Location = new Point(12, 274);
            buttonPlus.Name = "buttonPlus";
            buttonPlus.Size = new Size(117, 47);
            buttonPlus.TabIndex = 12;
            buttonPlus.Text = "+";
            buttonPlus.UseVisualStyleBackColor = true;
            buttonPlus.Click += buttonOperands;
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(258, 274);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(117, 47);
            buttonBack.TabIndex = 17;
            buttonBack.Text = "<-";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBackSpace;
            // 
            // buttonDvd
            // 
            buttonDvd.Location = new Point(135, 327);
            buttonDvd.Name = "buttonDvd";
            buttonDvd.Size = new Size(117, 47);
            buttonDvd.TabIndex = 16;
            buttonDvd.Text = "/";
            buttonDvd.UseVisualStyleBackColor = true;
            buttonDvd.Click += buttonOperands;
            // 
            // buttonMult
            // 
            buttonMult.Location = new Point(12, 327);
            buttonMult.Name = "buttonMult";
            buttonMult.Size = new Size(117, 47);
            buttonMult.TabIndex = 15;
            buttonMult.Text = "*";
            buttonMult.UseVisualStyleBackColor = true;
            buttonMult.Click += buttonOperands;
            // 
            // buttonEqual
            // 
            buttonEqual.Location = new Point(135, 380);
            buttonEqual.Name = "buttonEqual";
            buttonEqual.Size = new Size(240, 47);
            buttonEqual.TabIndex = 19;
            buttonEqual.Text = "=";
            buttonEqual.UseVisualStyleBackColor = true;
            buttonEqual.Click += buttonEquals;
            // 
            // buttonDecimal
            // 
            buttonDecimal.Location = new Point(12, 380);
            buttonDecimal.Name = "buttonDecimal";
            buttonDecimal.Size = new Size(117, 47);
            buttonDecimal.TabIndex = 18;
            buttonDecimal.Text = ".";
            buttonDecimal.UseVisualStyleBackColor = true;
            buttonDecimal.Click += buttonDecimals;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(387, 492);
            Controls.Add(buttonEqual);
            Controls.Add(buttonDecimal);
            Controls.Add(buttonBack);
            Controls.Add(buttonDvd);
            Controls.Add(buttonMult);
            Controls.Add(buttonMinus);
            Controls.Add(button0);
            Controls.Add(buttonPlus);
            Controls.Add(buttonClear);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label);
            Controls.Add(InputField);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox InputField;
        private TextBox label;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button9;
        private Button button8;
        private Button button7;
        private Button buttonClear;
        private Button buttonMinus;
        private Button button0;
        private Button buttonPlus;
        private Button buttonBack;
        private Button buttonDvd;
        private Button buttonMult;
        private Button buttonEqual;
        private Button buttonDecimal;
    }
}
