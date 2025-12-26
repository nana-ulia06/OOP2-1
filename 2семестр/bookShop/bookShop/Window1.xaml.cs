using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace bookShop
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        public class Books
        {
            public int bookId { get; set; }
            public string bookTitle { get; set; }
            public string bookAuthor { get; set; }
            public string bookGenre { get; set; }
            public int bookYear { get; set; }
            public string bookImagePath { get; set; }
            public Books(int id, string title, string author, string genre, int year, string imgPath)
            {
                bookId = id;
                bookTitle = title;
                bookAuthor = author;
                bookGenre = genre;
                bookYear = year;
                bookImagePath = imgPath;
            }
            public override string ToString()
            {
                return $"";
            }
        }
    }
}
