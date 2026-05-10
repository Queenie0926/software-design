namespace Exam3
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
            panel1 = new Panel();
            txtAuthorName = new TextBox();
            label1 = new Label();
            btnGetBooks = new Button();
            txtAuthorId = new TextBox();
            label3 = new Label();
            panel2 = new Panel();
            cmbEligibleBooks = new ComboBox();
            label2 = new Label();
            txtLogs = new TextBox();
            btnCheckout = new Button();
            label4 = new Label();
            btnLoadEligible = new Button();
            panel3 = new Panel();
            label7 = new Label();
            label6 = new Label();
            lblFeeResult = new Label();
            btnCalculateFee = new Button();
            numDaysLate = new NumericUpDown();
            cmbMemberType = new ComboBox();
            label5 = new Label();
            lstAuthorBooks = new ListBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysLate).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(lstAuthorBooks);
            panel1.Controls.Add(txtAuthorName);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnGetBooks);
            panel1.Controls.Add(txtAuthorId);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(26, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(534, 632);
            panel1.TabIndex = 0;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(186, 240);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(257, 27);
            txtAuthorName.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Simplified Arabic Fixed", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 0);
            label1.Name = "label1";
            label1.Size = new Size(192, 27);
            label1.TabIndex = 0;
            label1.Text = "Books By Author";
            // 
            // btnGetBooks
            // 
            btnGetBooks.BackColor = SystemColors.GradientActiveCaption;
            btnGetBooks.Font = new Font("Simplified Arabic Fixed", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGetBooks.Location = new Point(235, 147);
            btnGetBooks.Name = "btnGetBooks";
            btnGetBooks.Size = new Size(161, 63);
            btnGetBooks.TabIndex = 2;
            btnGetBooks.Text = "Get Books";
            btnGetBooks.UseVisualStyleBackColor = false;
            btnGetBooks.Click += btnGetBooks_Click;
            // 
            // txtAuthorId
            // 
            txtAuthorId.Location = new Point(186, 97);
            txtAuthorId.Name = "txtAuthorId";
            txtAuthorId.Size = new Size(257, 27);
            txtAuthorId.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Simplified Arabic Fixed", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(50, 99);
            label3.Name = "label3";
            label3.Size = new Size(130, 24);
            label3.TabIndex = 0;
            label3.Text = "Author ID:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(cmbEligibleBooks);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtLogs);
            panel2.Controls.Add(btnCheckout);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(btnLoadEligible);
            panel2.Location = new Point(566, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(547, 410);
            panel2.TabIndex = 1;
            // 
            // cmbEligibleBooks
            // 
            cmbEligibleBooks.Anchor = AnchorStyles.None;
            cmbEligibleBooks.FormattingEnabled = true;
            cmbEligibleBooks.Location = new Point(135, 138);
            cmbEligibleBooks.Margin = new Padding(3, 4, 3, 4);
            cmbEligibleBooks.Name = "cmbEligibleBooks";
            cmbEligibleBooks.Size = new Size(254, 28);
            cmbEligibleBooks.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Simplified Arabic Fixed", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 0);
            label2.Name = "label2";
            label2.Size = new Size(108, 27);
            label2.TabIndex = 2;
            label2.Text = "Checkout";
            // 
            // txtLogs
            // 
            txtLogs.Anchor = AnchorStyles.None;
            txtLogs.Location = new Point(80, 240);
            txtLogs.Margin = new Padding(3, 4, 3, 4);
            txtLogs.Multiline = true;
            txtLogs.Name = "txtLogs";
            txtLogs.ReadOnly = true;
            txtLogs.Size = new Size(392, 152);
            txtLogs.TabIndex = 11;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = SystemColors.GradientActiveCaption;
            btnCheckout.Font = new Font("Simplified Arabic Fixed", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckout.Location = new Point(176, 185);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(168, 37);
            btnCheckout.TabIndex = 6;
            btnCheckout.Text = "Checkout Book";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Simplified Arabic Fixed", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(171, 106);
            label4.Name = "label4";
            label4.Size = new Size(190, 24);
            label4.TabIndex = 5;
            label4.Text = "Eligible Books:";
            // 
            // btnLoadEligible
            // 
            btnLoadEligible.BackColor = SystemColors.GradientActiveCaption;
            btnLoadEligible.Font = new Font("Simplified Arabic Fixed", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadEligible.Location = new Point(154, 58);
            btnLoadEligible.Name = "btnLoadEligible";
            btnLoadEligible.Size = new Size(215, 36);
            btnLoadEligible.TabIndex = 5;
            btnLoadEligible.Text = "Load Eligible Books";
            btnLoadEligible.UseVisualStyleBackColor = false;
            btnLoadEligible.Click += btnLoadEligible_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(lblFeeResult);
            panel3.Controls.Add(btnCalculateFee);
            panel3.Controls.Add(numDaysLate);
            panel3.Controls.Add(cmbMemberType);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(566, 459);
            panel3.Name = "panel3";
            panel3.Size = new Size(547, 200);
            panel3.TabIndex = 3;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Font = new Font("Simplified Arabic Fixed", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(370, 44);
            label7.Name = "label7";
            label7.Size = new Size(120, 23);
            label7.TabIndex = 10;
            label7.Text = "Days Late:";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("Simplified Arabic Fixed", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(55, 44);
            label6.Name = "label6";
            label6.Size = new Size(142, 23);
            label6.TabIndex = 9;
            label6.Text = "Member Type:";
            // 
            // lblFeeResult
            // 
            lblFeeResult.Anchor = AnchorStyles.None;
            lblFeeResult.AutoSize = true;
            lblFeeResult.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeeResult.Location = new Point(411, 135);
            lblFeeResult.Name = "lblFeeResult";
            lblFeeResult.Size = new Size(61, 28);
            lblFeeResult.TabIndex = 8;
            lblFeeResult.Text = "$0.00";
            // 
            // btnCalculateFee
            // 
            btnCalculateFee.Anchor = AnchorStyles.None;
            btnCalculateFee.BackColor = SystemColors.GradientActiveCaption;
            btnCalculateFee.Font = new Font("Simplified Arabic Fixed", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculateFee.Location = new Point(171, 135);
            btnCalculateFee.Margin = new Padding(3, 4, 3, 4);
            btnCalculateFee.Name = "btnCalculateFee";
            btnCalculateFee.Size = new Size(157, 36);
            btnCalculateFee.TabIndex = 7;
            btnCalculateFee.Text = "Calculate Fee";
            btnCalculateFee.UseVisualStyleBackColor = false;
            btnCalculateFee.Click += btnCalculateFee_Click;
            // 
            // numDaysLate
            // 
            numDaysLate.Anchor = AnchorStyles.None;
            numDaysLate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numDaysLate.Location = new Point(370, 71);
            numDaysLate.Margin = new Padding(3, 4, 3, 4);
            numDaysLate.Name = "numDaysLate";
            numDaysLate.Size = new Size(120, 29);
            numDaysLate.TabIndex = 6;
            numDaysLate.TextAlign = HorizontalAlignment.Center;
            // 
            // cmbMemberType
            // 
            cmbMemberType.Anchor = AnchorStyles.None;
            cmbMemberType.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbMemberType.FormattingEnabled = true;
            cmbMemberType.Items.AddRange(new object[] { "Student", "Faculty" });
            cmbMemberType.Location = new Point(55, 71);
            cmbMemberType.Margin = new Padding(3, 4, 3, 4);
            cmbMemberType.Name = "cmbMemberType";
            cmbMemberType.Size = new Size(266, 29);
            cmbMemberType.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Simplified Arabic Fixed", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(20, 0);
            label5.Name = "label5";
            label5.Size = new Size(120, 27);
            label5.TabIndex = 4;
            label5.Text = "Late Fees";
            // 
            // lstAuthorBooks
            // 
            lstAuthorBooks.Anchor = AnchorStyles.None;
            lstAuthorBooks.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstAuthorBooks.FormattingEnabled = true;
            lstAuthorBooks.Location = new Point(50, 318);
            lstAuthorBooks.Margin = new Padding(3, 4, 3, 4);
            lstAuthorBooks.Name = "lstAuthorBooks";
            lstAuthorBooks.Size = new Size(435, 277);
            lstAuthorBooks.TabIndex = 5;
            lstAuthorBooks.SelectedIndexChanged += lstAuthorBooks_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1125, 691);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysLate).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label3;
        private Label label1;
        private Label label2;
        private TextBox txtAuthorName;
        private Button btnGetBooks;
        private TextBox txtAuthorId;
        private Button btnLoadEligible;
        private Label label4;
        private Button btnCheckout;
        private ComboBox cmbEligibleBooks;
        private TextBox txtLogs;
        private Panel panel3;
        private Label label5;
        private Label label7;
        private Label label6;
        private Label lblFeeResult;
        private Button btnCalculateFee;
        private NumericUpDown numDaysLate;
        private ComboBox cmbMemberType;
        private ListBox lstAuthorBooks;
    }
}
