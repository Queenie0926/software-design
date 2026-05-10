namespace TaskManagementSystem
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
            btnAddTask = new Button();
            label2 = new Label();
            label3 = new Label();
            txtTitle = new TextBox();
            txtPriority = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label5 = new Label();
            panel1 = new Panel();
            label4 = new Label();
            panel2 = new Panel();
            treeTask = new TreeView();
            btnShowSubTask = new Button();
            btnSearchTask = new Button();
            btnRemoveTask = new Button();
            label1 = new Label();
            panel3 = new Panel();
            label6 = new Label();
            textBox1 = new TextBox();
            btnAddSubtask = new Button();
            txtSubtask = new Label();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.Purple;
            btnAddTask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTask.ForeColor = SystemColors.ButtonHighlight;
            btnAddTask.Location = new Point(125, 334);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(111, 29);
            btnAddTask.TabIndex = 0;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += ButtonAddTask_Click; 
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.Purple;
            label2.Location = new Point(28, 107);
            label2.Name = "label2";
            label2.Size = new Size(88, 23);
            label2.TabIndex = 2;
            label2.Text = "Task Title: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.Purple;
            label3.Location = new Point(28, 223);
            label3.Name = "label3";
            label3.Size = new Size(114, 23);
            label3.TabIndex = 3;
            label3.Text = "Priority (1-5): ";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(42, 151);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(275, 27);
            txtTitle.TabIndex = 5;
            // 
            // txtPriority
            // 
            txtPriority.Location = new Point(42, 264);
            txtPriority.Name = "txtPriority";
            txtPriority.Size = new Size(275, 27);
            txtPriority.TabIndex = 6;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.Purple;
            flowLayoutPanel1.Controls.Add(label5);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1289, 129);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(3, 0);
            label5.Name = "label5";
            label5.Size = new Size(290, 31);
            label5.TabIndex = 0;
            label5.Text = "Task Management System";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(btnAddTask);
            panel1.Controls.Add(txtPriority);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(23, 205);
            panel1.Name = "panel1";
            panel1.Size = new Size(361, 459);
            panel1.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Purple;
            label4.Location = new Point(17, 24);
            label4.Name = "label4";
            label4.Size = new Size(203, 38);
            label4.TabIndex = 7;
            label4.Text = "Add New Task";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(treeTask);
            panel2.Controls.Add(btnShowSubTask);
            panel2.Controls.Add(btnSearchTask);
            panel2.Controls.Add(btnRemoveTask);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(402, 205);
            panel2.Name = "panel2";
            panel2.Size = new Size(525, 459);
            panel2.TabIndex = 9;
            // 
            // treeTask
            // 
            treeTask.Location = new Point(42, 83);
            treeTask.Name = "treeTask";
            treeTask.Size = new Size(439, 247);
            treeTask.TabIndex = 15;
            treeTask.AfterSelect += TreeView1_AfterSelect;
            // 
            // btnShowSubTask
            // 
            btnShowSubTask.BackColor = Color.Purple;
            btnShowSubTask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowSubTask.ForeColor = SystemColors.ButtonHighlight;
            btnShowSubTask.Location = new Point(196, 415);
            btnShowSubTask.Name = "btnShowSubTask";
            btnShowSubTask.Size = new Size(124, 29);
            btnShowSubTask.TabIndex = 8;
            btnShowSubTask.Text = "Show SubTask";
            btnShowSubTask.UseVisualStyleBackColor = false;
            btnShowSubTask.Click += BtnShowSubTask_Click;
            // 
            // btnSearchTask
            // 
            btnSearchTask.BackColor = Color.Purple;
            btnSearchTask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchTask.ForeColor = SystemColors.ControlLightLight;
            btnSearchTask.Location = new Point(67, 369);
            btnSearchTask.Name = "btnSearchTask";
            btnSearchTask.Size = new Size(173, 29);
            btnSearchTask.TabIndex = 14;
            btnSearchTask.Text = "Search Task by ID";
            btnSearchTask.UseVisualStyleBackColor = false;
            btnSearchTask.Click += BtnSearchTask_Click;
            // 
            // btnRemoveTask
            // 
            btnRemoveTask.BackColor = Color.Purple;
            btnRemoveTask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemoveTask.ForeColor = SystemColors.ControlLightLight;
            btnRemoveTask.Location = new Point(269, 369);
            btnRemoveTask.Name = "btnRemoveTask";
            btnRemoveTask.Size = new Size(173, 29);
            btnRemoveTask.TabIndex = 13;
            btnRemoveTask.Text = "Remove Selected Task";
            btnRemoveTask.UseVisualStyleBackColor = false;
            btnRemoveTask.Click += BtnRemoveTask_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Purple;
            label1.Location = new Point(23, 24);
            label1.Name = "label1";
            label1.Size = new Size(338, 38);
            label1.TabIndex = 10;
            label1.Text = "Task Queue (FIFO Order)";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label6);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(btnAddSubtask);
            panel3.Controls.Add(txtSubtask);
            panel3.Location = new Point(946, 205);
            panel3.Name = "panel3";
            panel3.Size = new Size(319, 459);
            panel3.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Purple;
            label6.Location = new Point(17, 24);
            label6.Name = "label6";
            label6.Size = new Size(133, 38);
            label6.TabIndex = 7;
            label6.Text = "Subtasks";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(28, 151);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(275, 27);
            textBox1.TabIndex = 5;
            // 
            // btnAddSubtask
            // 
            btnAddSubtask.BackColor = Color.Purple;
            btnAddSubtask.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddSubtask.ForeColor = SystemColors.ButtonHighlight;
            btnAddSubtask.Location = new Point(103, 217);
            btnAddSubtask.Name = "btnAddSubtask";
            btnAddSubtask.Size = new Size(111, 29);
            btnAddSubtask.TabIndex = 0;
            btnAddSubtask.Text = "Add Subtask";
            btnAddSubtask.UseVisualStyleBackColor = false;
            btnAddSubtask.Click += BtnAddSubtask_Click;
            // 
            // txtSubtask
            // 
            txtSubtask.AutoSize = true;
            txtSubtask.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            txtSubtask.ForeColor = Color.Purple;
            txtSubtask.Location = new Point(17, 107);
            txtSubtask.Name = "txtSubtask";
            txtSubtask.Size = new Size(116, 23);
            txtSubtask.TabIndex = 2;
            txtSubtask.Text = "Subtask Title: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1289, 735);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Name = "Form1";
            Text = "Task Management System";
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddTask;
        private Label label2;
        private Label label3;
        private TextBox txtTitle;
        private TextBox txtPriority;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private Label label4;
        private Panel panel2;
        private Label label5;
        private Label label1;
        private Panel panel3;
        private Label label6;
        private TextBox textBox1;
        private Button btnAddSubtask;
        private Label txtSubtask;
        private Button btnRemoveTask;
        private Button btnSearchTask;
        private Button btnShowSubTask;
        private TreeView treeTask;
    }
}
