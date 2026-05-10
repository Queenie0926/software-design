

using EFCoreInfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;

namespace EFCoreApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load_1(object sender, EventArgs e)
        {
            //CRUD - Read (List)
            GetCategories();
        }

        private void GetCategories()
        {
            using var dbcontext = new AppDbContext();
            dataGridView1.DataSource = dbcontext.Categories.ToList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using var dbcontext = new AppDbContext();

            if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                dataGridView1.DataSource = dbcontext.Categories.ToList();
                return;
            }
            dataGridView1.DataSource = dbcontext.Categories.Where(c => c.Name.ToLower().Contains(txtSearch.Text.ToLower().Trim())).ToList();
        }

        //Crud - Create

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dbcontext = new AppDbContext();
            var category = new Category();
            category.Name = txtName.Text.Trim();
            category.Description = txtDes.Text.Trim();

            dbcontext.Categories.Add(category);
            dbcontext.SaveChanges();

            MessageBox.Show("Category added successfully.");
            GetCategories();

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using var dbcontext = new AppDbContext();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using var dbcontext = new AppDbContext();
            if (string.IsNullOrEmpty(txtId.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid category ID.");
                return;
            }

            Guid categoryId = Guid.Parse(txtId.Text.Trim());
            var category = dbcontext.Categories.Find(categoryId);


            dbcontext.Categories.Remove(new Category { Id = categoryId });
            dbcontext.SaveChanges();

            MessageBox.Show("Category deleted successfully.");
            GetCategories();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
