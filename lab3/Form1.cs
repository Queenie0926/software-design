namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }

            public virtual string GetInfo()
            {
                return $"{Title} by {Author}";
            }
        }

        public class Magazine : Book
        {
            public int IssueNumber { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - Issue {IssueNumber}";
            }
        }

        public class Ebook : Book
        {
            public double FileSize { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - File Size: {FileSize} MB";
            }
        }
        public class Textbook : Book
        {
            public string Subject { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - Subject: {Subject}";
            }
        }

        public class AudioBook : Book
        {
            public double Duration { get; set; }
            public string Narrator { get; set; }

            public override string GetInfo()
            {
                return $"{Title} - Narrated by {Narrator}, Duration: {Duration} hrs";
            }
        }

        // POLYMORPHIC FUNCTION
        public void DisplayBooks(Book[] books)
        {
            listBox1.Items.Clear();

            foreach (Book book in books)
            {
                listBox1.Items.Add(book.GetInfo());
            }
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            Book book1 = new Book
            {
                Title = "C# Fundamentals",
                Author = "Mark Lee"
            };

            Book book2 = new Magazine
            {
                Title = "Tech Weekly",
                Author = "John Doe",
                IssueNumber = 45
            };

            Book book3 = new Ebook
            {
                Title = "Learning Java",
                Author = "Anna Smith",
                FileSize = 5.6
            };

            Book book4 = new Textbook
            {
                Title = "Physics 101",
                Author = "Albert Brown",
                Subject = "Physics"
            };

            Book book5 = new AudioBook
            {
                Title = "The Great Adventure",
                Author = "Sarah Miles",
                Narrator = "James Reed",
                Duration = 8.5
            };

            Book[] books = { book1, book2, book3, book4, book5 };

            DisplayBooks(books);
        }
    }
}