using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TaskManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly Queue<ProjectTask> taskQueue = new();
        private readonly List<ProjectTask> taskList = new();

        private ProjectTask? selectedTask;

        private int taskIdCounter = 1;

        public Form1()
        {
            InitializeComponent();
        }

        // ADD TASK
        private void ButtonAddTask_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPriority.Text, out int priority))
            {
                MessageBox.Show("Priority must be numeric.");
                return;
            }

            string result = SetPriority(priority);

            if (result != "Priority accepted")
            {
                MessageBox.Show(result);
                return;
            }

            ProjectTask task = new()
            {
                TaskID = taskIdCounter++,
                Title = txtTitle.Text,
                PriorityLevel = priority,
                EstimatedHours = 5
            };

            taskQueue.Enqueue(task);
            taskList.Add(task);

            RefreshQueueDisplay();

            // Add task to TreeView for nested subtasks
            TreeNode node = new(task.Title);
            node.Tag = task;
            treeTask.Nodes.Add(node);

            MessageBox.Show("Task Added Successfully!");
        }

        // REQUIRED LINEAR SEARCH
        public static int CalculateTotalWorkload(
            List<ProjectTask> tasks,
            int id)
        {
            foreach (ProjectTask t in tasks)
            {
                if (t.TaskID == id)
                    return t.CalculateWorkload();
            }

            return -1;
        }

        // REQUIRED RECURSION
        public static int CountAllSubTasks(AbstractTask t)
        {
            if (t.SubTasks == null || t.SubTasks.Count == 0)
                return 0;

            int total = 0;

            foreach (AbstractTask sub in t.SubTasks)
            {
                total += 1 + CountAllSubTasks(sub);
            }

            return total;
        }

        // PRIORITY VALIDATION
        public static string SetPriority(int level)
        {
            if (level >= 1 && level <= 5)
                return "Priority accepted";

            return "Error: Invalid Priority";
        }

        // ADD SUBTASK (supports nested tasks)
        private void BtnAddSubtask_Click(
            object sender,
            EventArgs e)
        {
            if (treeTask.SelectedNode == null)
            {
                MessageBox.Show("Select a task or subtask first.");
                return;
            }

            ProjectTask parent =
               (ProjectTask)treeTask.SelectedNode.Tag;

            ProjectTask sub = new()
            {
                TaskID = taskIdCounter++,
                Title = txtSubtask.Text,
                PriorityLevel = parent.PriorityLevel,
                EstimatedHours = 1
            };

            parent.SubTasks.Add(sub);

            TreeNode child = new(sub.Title);
            child.Tag = sub;

            treeTask.SelectedNode.Nodes.Add(child);
            treeTask.SelectedNode.Expand();

            MessageBox.Show("Subtask Added!");
        }

        // Refresh Queue ListBox
        private void RefreshQueueDisplay()
        {
            treeTask.Nodes.Clear();

            foreach (ProjectTask task in taskQueue)
            {
                TreeNode node = new TreeNode(
                    $"ID:{task.TaskID} | {task.Title} | Priority:{task.PriorityLevel}"
                );

                node.Tag = task; // stores full task object

                treeTask.Nodes.Add(node);
            }
        }

        // Search helper
        private ProjectTask? LinearSearch(int id)
        {
            foreach (ProjectTask t in taskList)
            {
                if (t.TaskID == id)
                    return t;
            }

            return null;
        }

        // Select task from ListBox
        private void LstQueue_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (treeTask.SelectedNode == null)
                return;

            string selected =
               treeTask.SelectedNode.Text;
            int id = int.Parse(
                selected.Split('|')[0]
                .Replace("ID:", "")
                .Trim()
            );

            selectedTask = LinearSearch(id);
        }

        // Search Task Button
        private void BtnSearchTask_Click(
            object sender,
            EventArgs e)
        {
            string input =
             Microsoft.VisualBasic.Interaction.InputBox(
             "Enter Task ID:",
             "Search Task");

            if (input == "")
                return;

            if (!int.TryParse(input, out int id))
                return;

            ProjectTask? found =
                LinearSearch(id);

            if (found != null)
            {
                MessageBox.Show(
                    "Task Found\n\n" +
                    "Title: " + found.Title +
                    "\nPriority: " + found.PriorityLevel +
                    "\nSubtasks: " +
                    CountAllSubTasks(found)
                );
            }
            else
            {
                MessageBox.Show("Task not found.");
            }
        }

        // Remove Task
        private void BtnRemoveTask_Click(
            object sender,
            EventArgs e)
        {
            if (selectedTask == null)
            {
                MessageBox.Show(
                  "Select a task first.");
                return;
            }

            taskList.Remove(selectedTask);

            Queue<ProjectTask> newQueue = new();

            foreach (ProjectTask t in taskQueue)
            {
                if (t.TaskID != selectedTask.TaskID)
                    newQueue.Enqueue(t);
            }

            taskQueue.Clear();

            foreach (ProjectTask t in newQueue)
            {
                taskQueue.Enqueue(t);
            }

            selectedTask = null;

            RefreshQueueDisplay();

            MessageBox.Show(
               "Task Removed Successfully");
        }

        // Show total nested subtasks
        private void BtnShowSubTask_Click(
            object sender,
            EventArgs e)
        {
            if (selectedTask == null)
                return;

            int count =
                CountAllSubTasks(selectedTask);

            MessageBox.Show(
                "Total Subtasks: " + count);
        }

        // TreeView Selection
        private void TreeView1_AfterSelect(
            object sender,
            TreeViewEventArgs e)
        {
            if (e.Node?.Tag is ProjectTask task)
            {
                selectedTask = task;
            }
        }
    }
}