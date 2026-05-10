namespace lab2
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
            textBox1 = new TextBox();
            btnCalculateFactorial = new Button();
            lblResult = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblSumResult = new Label();
            btnCalculateSum = new Button();
            txtArrayInput = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblPowerResult = new Label();
            btnCalculatePower = new Button();
            txtBase = new TextBox();
            label8 = new Label();
            label9 = new Label();
            lblFibonacciResult = new Label();
            btnCalculateFibonacci = new Button();
            txtFibonacciInput = new TextBox();
            label10 = new Label();
            txtExponent = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(192, 212);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 0;
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(123, 322);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(163, 29);
            btnCalculateFactorial.TabIndex = 1;
            btnCalculateFactorial.Text = "Calculate ";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(178, 284);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(50, 20);
            lblResult.TabIndex = 2;
            lblResult.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(82, 219);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 3;
            label1.Text = "Input Number:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(56, 99);
            label2.Name = "label2";
            label2.Size = new Size(304, 25);
            label2.TabIndex = 4;
            label2.Text = "Recursive Factorial Implementation";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(457, 219);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 8;
            label3.Text = "Input Array: ";
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(551, 284);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(50, 20);
            lblSumResult.TabIndex = 7;
            lblSumResult.Text = "label1";
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(498, 322);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(163, 29);
            btnCalculateSum.TabIndex = 6;
            btnCalculateSum.Text = "Calculate ";
            btnCalculateSum.UseVisualStyleBackColor = true;
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(567, 212);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(125, 27);
            txtArrayInput.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(457, 99);
            label4.Name = "label4";
            label4.Size = new Size(260, 25);
            label4.TabIndex = 9;
            label4.Text = "Sum of Array Using Recursion";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(1225, 99);
            label5.Name = "label5";
            label5.Size = new Size(245, 25);
            label5.TabIndex = 19;
            label5.Text = "Recursive Power Calculation";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1225, 219);
            label6.Name = "label6";
            label6.Size = new Size(85, 20);
            label6.TabIndex = 18;
            label6.Text = "Input Base: ";
            // 
            // lblPowerResult
            // 
            lblPowerResult.AutoSize = true;
            lblPowerResult.Location = new Point(1320, 284);
            lblPowerResult.Name = "lblPowerResult";
            lblPowerResult.Size = new Size(50, 20);
            lblPowerResult.TabIndex = 17;
            lblPowerResult.Text = "label1";
            // 
            // btnCalculatePower
            // 
            btnCalculatePower.Location = new Point(1266, 322);
            btnCalculatePower.Name = "btnCalculatePower";
            btnCalculatePower.Size = new Size(163, 29);
            btnCalculatePower.TabIndex = 16;
            btnCalculatePower.Text = "Calculate ";
            btnCalculatePower.UseVisualStyleBackColor = true;
            // 
            // txtBase
            // 
            txtBase.Location = new Point(1345, 212);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(125, 27);
            txtBase.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(824, 99);
            label8.Name = "label8";
            label8.Size = new Size(173, 25);
            label8.TabIndex = 14;
            label8.Text = "Recursive Fibonacci";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(850, 219);
            label9.Name = "label9";
            label9.Size = new Size(104, 20);
            label9.TabIndex = 13;
            label9.Text = "Input Number:";
            // 
            // lblFibonacciResult
            // 
            lblFibonacciResult.AutoSize = true;
            lblFibonacciResult.Location = new Point(947, 284);
            lblFibonacciResult.Name = "lblFibonacciResult";
            lblFibonacciResult.Size = new Size(50, 20);
            lblFibonacciResult.TabIndex = 12;
            lblFibonacciResult.Text = "label1";
            // 
            // btnCalculateFibonacci
            // 
            btnCalculateFibonacci.Location = new Point(891, 322);
            btnCalculateFibonacci.Name = "btnCalculateFibonacci";
            btnCalculateFibonacci.Size = new Size(163, 29);
            btnCalculateFibonacci.TabIndex = 11;
            btnCalculateFibonacci.Text = "Calculate ";
            btnCalculateFibonacci.UseVisualStyleBackColor = true;
            // 
            // txtFibonacciInput
            // 
            txtFibonacciInput.Location = new Point(960, 212);
            txtFibonacciInput.Name = "txtFibonacciInput";
            txtFibonacciInput.Size = new Size(125, 27);
            txtFibonacciInput.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1225, 252);
            label10.Name = "label10";
            label10.Size = new Size(116, 20);
            label10.TabIndex = 21;
            label10.Text = "Input Exponent: ";
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(1345, 245);
            txtExponent.Name = "txtExponent";
            txtExponent.Size = new Size(125, 27);
            txtExponent.TabIndex = 20;
            txtExponent.TextChanged += txtExponent_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1544, 778);
            Controls.Add(label10);
            Controls.Add(txtExponent);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(lblPowerResult);
            Controls.Add(btnCalculatePower);
            Controls.Add(txtBase);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(lblFibonacciResult);
            Controls.Add(btnCalculateFibonacci);
            Controls.Add(txtFibonacciInput);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblSumResult);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtArrayInput);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResult);
            Controls.Add(btnCalculateFactorial);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnCalculateFactorial;
        private Label lblResult;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblSumResult;
        private Button btnCalculateSum;
        private TextBox txtArrayInput;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblPowerResult;
        private Button btnCalculatePower;
        private TextBox txtBase;
        private Label label8;
        private Label label9;
        private Label lblFibonacciResult;
        private Button btnCalculateFibonacci;
        private TextBox txtFibonacciInput;
        private Label label10;
        private TextBox txtExponent;
    }
}
