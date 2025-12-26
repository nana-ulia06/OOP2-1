using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;

namespace lab_8
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public MainWindow()
        {
            InitializeComponent();

            //EnsureDatabaseInitialized();
            RefreshBooks();
            DataContext = this;
        }
        public class Book
        {
            [Column("book_id")]
            public int BookId { get; set; }
            [Column("book_title")]
            public string BookTitle { get; set; }
            [Column("book_author")]
            public string BookAuthor { get; set; }
            [Column("book_genre")]
            public string BookGenre { get; set; }
            [Column("book_year")]
            public int BookYear { get; set; }
            [Column("book_image_path")]
            public string BookImagePath { get; set; }
            public Book() { }
        }
        public ObservableCollection<Book> Books { get; set; } = new ObservableCollection<Book>(); // для автоматического обновления

        private string connectionString => ConfigurationManager.ConnectionStrings["LibraryConnection"].ConnectionString;
        public void AddBook(Book book) //crud
        {
            using var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["LibraryConnection"].ConnectionString);
            conn.Open();
            using var tran = conn.BeginTransaction(); //транзакция для работы с бд
            try
            {
                var cmd = new SqlCommand("INSERT INTO Books (book_id, book_title, book_author, book_genre, book_year, book_image_path) " +
                                         "VALUES (@id, @title, @author, @genre, @year, @path)", conn, tran);
                cmd.Parameters.AddWithValue("@id", book.BookId);
                cmd.Parameters.AddWithValue("@title", book.BookTitle);
                cmd.Parameters.AddWithValue("@author", book.BookAuthor);
                cmd.Parameters.AddWithValue("@genre", book.BookGenre);
                cmd.Parameters.AddWithValue("@year", book.BookYear);
                cmd.Parameters.AddWithValue("@path", book.BookImagePath);
                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        public void UpdateBook(Book book)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                var cmd = new SqlCommand("UPDATE Books SET book_title = @title, book_author = @author, " +
                                         "book_genre = @genre, book_year = @year, book_image_path = @path WHERE book_id = @id", conn, tran);
                cmd.Parameters.AddWithValue("@id", book.BookId);
                cmd.Parameters.AddWithValue("@title", book.BookTitle);
                cmd.Parameters.AddWithValue("@author", book.BookAuthor);
                cmd.Parameters.AddWithValue("@genre", book.BookGenre);
                cmd.Parameters.AddWithValue("@year", book.BookYear);
                cmd.Parameters.AddWithValue("@path", book.BookImagePath);
                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        public void DeleteBook(int bookId)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                var cmd = new SqlCommand("DELETE FROM Books WHERE book_id = @id", conn, tran);
                cmd.Parameters.AddWithValue("@id", bookId);
                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        public List<Book> GetAllBooks()
        {
            var books = new List<Book>();
            using var conn = new SqlConnection(connectionString);
            var cmd = new SqlCommand("SELECT * FROM Books", conn);
            conn.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                books.Add(new Book
                {
                    BookId = (int)reader["book_id"],
                    BookTitle = reader["book_title"].ToString(),
                    BookAuthor = reader["book_author"].ToString(),
                    BookGenre = reader["book_genre"].ToString(),
                    BookYear = Convert.ToInt32(reader["book_year"]),
                    BookImagePath = reader["book_image_path"].ToString()
                });
            }
            return books;
        }
        public List<Book> GetBooksByAuthor(string author) //procedure
        {
            var books = new List<Book>();
            using var conn = new SqlConnection(connectionString);
            var cmd = new SqlCommand("GetBooksByAuthor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AuthorName", author);
            conn.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                books.Add(new Book
                {
                    BookId = (int)reader["book_id"],
                    BookTitle = reader["book_title"].ToString(),
                    BookAuthor = reader["book_author"].ToString(),
                    BookGenre = reader["book_genre"].ToString(),
                    BookYear = Convert.ToInt32(reader["book_year"]),
                    BookImagePath = reader["book_image_path"].ToString()
                });
            }
            return books;
        }
        public bool DatabaseExists(string dbName) //database connection
        {
            using var conn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;");
            conn.Open();
            var cmd = new SqlCommand($"SELECT db_id(N'{dbName}')", conn);
            return cmd.ExecuteScalar() != DBNull.Value;
        }
        private void EnsureDatabaseInitialized()
        {
            if (!DatabaseExists("LIBRARY_DB"))
            {
                string script = File.ReadAllText("CreateLibrary.sql");
                using var conn = new SqlConnection("Data Source=DUZHIK;Initial Catalog=master;TrustServerCertificate=True;Integrated Security=True;");
                conn.Open();
                var commands = script.Split(new[] { "GO", "go", "Go" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var commandText in commands)
                {
                    if (!string.IsNullOrWhiteSpace(commandText))
                    {
                        using var cmd = new SqlCommand(commandText, conn);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        private void ExecuteTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                action(conn, tran);
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        private Book _selectedBook;
        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged(nameof(SelectedBook));
            }
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(YearTextBox.Text, out int year))
            {
                var newBook = new Book
                {
                    BookTitle = TitleTextBox.Text,
                    BookAuthor = AuthorTextBox.Text,
                    BookGenre = GenreTextBox.Text,
                    BookYear = year,
                    BookImagePath = ImagePathTextBox.Text
                };

                AddBook(newBook);
                RefreshBooks();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Введите корректный год.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedBook != null)
            {
                DeleteBook(SelectedBook.BookId);
                RefreshBooks();
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления.");
            }
        }
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedBook != null && int.TryParse(YearTextBox.Text, out int year))
            {
                SelectedBook.BookTitle = TitleTextBox.Text;
                SelectedBook.BookAuthor = AuthorTextBox.Text;
                SelectedBook.BookGenre = GenreTextBox.Text;
                SelectedBook.BookYear = year;
                SelectedBook.BookImagePath = ImagePathTextBox.Text;

                UpdateBook(SelectedBook);
                RefreshBooks();
            }
            else
            {
                MessageBox.Show("Выберите книгу и проверьте корректность полей.");
            }
        }
        private void ClearFields()
        {
            TitleTextBox.Text = "";
            AuthorTextBox.Text = "";
            GenreTextBox.Text = "";
            YearTextBox.Text = "";
            ImagePathTextBox.Text = "";
        }
        private void RefreshBooks()
        {
            Books.Clear();
            foreach (var book in GetAllBooks())
                Books.Add(book);
        }
    }
}