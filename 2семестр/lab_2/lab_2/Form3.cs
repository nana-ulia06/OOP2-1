using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using static lab_2.Form3;
using static lab_2.Search;
using static lab_2.Form5;
using static lab_2.Form6;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;
using System.Windows.Forms.VisualStyles;

namespace lab_2
{
    public partial class Form3 : Form
    {
        public List<Address> Addresses { get; set; }
        public List<Address> addresses1 = new List<Address>();
        //private DataContainer dataContainer = new DataContainer();
        public Form3()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form3_Load);
        }
        private void InitializeMenu()
        {
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem mainMenu = new ToolStripMenuItem("Меню");

            mainMenu.DropDownItems.Add("Поиск по регулярному выражению");
            mainMenu.DropDownItems.Add("Сортировка по алфавиту");
            mainMenu.DropDownItems.Add("Сортировка по длине строки");
            mainMenu.DropDownItems.Add("О программе");


            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
        }
        private void InitializeToolStrip()
        {
            ToolStrip toolStrip = new ToolStrip();
            toolStrip.Dock = DockStyle.Top;

            // Кнопки
            ToolStripButton searchButton = new ToolStripButton("Поиск");
            searchButton.Click += (s, e) => поискToolStripMenuItem_Click_1(s, e);
            toolStrip.Items.Add(searchButton);

            ToolStripButton sortButton = new ToolStripButton("Сортировка");
            sortButton.Click += (s, e) => сортироватьПоToolStripMenuItem_Click_1(s, e);
            toolStrip.Items.Add(sortButton);

            ToolStripButton clearButton = new ToolStripButton("Очистить");
            clearButton.Click += (s, e) => dataGridView1.Rows.Clear();
            toolStrip.Items.Add(clearButton);

            ToolStripButton deleteButton = new ToolStripButton("Удалить");
            deleteButton.Click += (s, e) =>
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    dataGridView1.Rows.Remove(dataGridView1.SelectedRows[0]);
                    UpdateStatus("Запись удалена.");
                }
            };
            toolStrip.Items.Add(deleteButton);

            Controls.Add(toolStrip);
        }
        private void toggleToolStripButton_Click(object sender, EventArgs e)
        {
            ToolStrip toolStrip = Controls.OfType<ToolStrip>().FirstOrDefault();
            if (toolStrip != null)
            {
                toolStrip.Visible = !toolStrip.Visible;
            }
        }
        private void InitializeStatusStrip()
        {
            StatusStrip statusStrip = new StatusStrip();
            statusStrip.Dock = DockStyle.Bottom;

            ToolStripStatusLabel statusLabel = new ToolStripStatusLabel("Готово");
            statusStrip.Items.Add(statusLabel);

            ToolStripStatusLabel dateLabel = new ToolStripStatusLabel();
            dateLabel.Spring = true; // Растягивает метку на всю доступную ширину
            statusStrip.Items.Add(dateLabel);

            Timer timer = new Timer();
            timer.Interval = 1000; // Обновление каждую секунду
            timer.Tick += (s, e) => dateLabel.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();

            Controls.Add(statusStrip);
        }
        private void UpdateStatus(string message)
        {
            StatusStrip statusStrip = Controls.OfType<StatusStrip>().FirstOrDefault();
            if (statusStrip != null)
            {
                ToolStripStatusLabel statusLabel = statusStrip.Items.OfType<ToolStripStatusLabel>().FirstOrDefault();
                if (statusLabel != null)
                {
                    statusLabel.Text = message;
                }
            }
        }
        public class Address
        {
            //[Required(ErrorMessage = "Поле 'Страна' обязательно для заполнения.")]
            //public string Country { get; set; }

            [Required(ErrorMessage = "Поле 'Город' обязательно для заполнения.")]
            public string City { get; set; }

            [Required(ErrorMessage = "Поле 'Район' обязательно для заполнения.")]
            public string District { get; set; }

            [Required(ErrorMessage = "Поле 'Улица' обязательно для заполнения.")]
            [StreetNameValidation(ErrorMessage = "Название улицы содержит недопустимые символы.")]
            public string Street { get; set; }

            [Range(1, 1000, ErrorMessage = "Номер дома должен быть от 1 до 1000.")]
            public int HouseNumber { get; set; }

            [Range(0, 50, ErrorMessage = "Номер корпуса должен быть от 0 до 50.")]
            public int BuildingNumber { get; set; }

            [Range(1, 500, ErrorMessage = "Номер квартиры должен быть от 1 до 500.")]
            public int ApartNumber { get; set; }

            public Address(/*string country,*/ string city, string district, string street, int hN, int bN, int aN)
            {
                //Country = country;
                City = city;
                District = district;
                Street = street;
                HouseNumber = hN;
                BuildingNumber = bN;
                ApartNumber = aN;
            }
            public override string ToString()
            {
                return $" г. {City}, р. {District}, ул. {Street}, д. {HouseNumber}, корп. {BuildingNumber}, кв. {ApartNumber}";
            }
        }
        /*public class DataContainer
        {
            public List<Address> Addresses { get; set; }
            public DataContainer()
            {
                Addresses = new List<Address>();
            }
        }*/
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            Hide();
            form1.ShowDialog();
        }

        /*private void button2_Click(object sender, EventArgs e)
        {
            Address address = new Address
            {
                //Country = textBox1.Text,
                City = textBox2.Text,
                District = textBox3.Text,
                Street = textBox4.Text,
                HouseNumber = int.Parse(textBox5.Text),
                BuildingNumber = (int)numericUpDown1.Value,
                ApartNumber = (int)numericUpDown2.Value,
            };

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(address);

            if (!Validator.TryValidateObject(address, validationContext, validationResults, true))
            {
                foreach (var error in validationResults)
                {
                    MessageBox.Show(error.ErrorMessage, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            dataContainer.Addresses.Add(address);
            dataGridView1.Rows.Add(address.ToString());
            UpdateStatus("Адрес добавлен.");
        }*/

        private void Form3_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Адрес", "Адрес");

            dataGridView1.Columns["Адрес"].Width = 500;
        }
        private void SaveAddressesToXML(List<Address> addresses, string fileName)
        {
            try
            {
                //DataContainer data = new DataContainer { Addresses = addresses };
                List<Address> list = new List<Address>();

                XmlSerializer serializer = new XmlSerializer(typeof(List<Address>));
                using (TextWriter tw = new StreamWriter(fileName, false)) // Перезапись файла
                {
                    //serializer.Serialize(tw, data);
                    serializer.Serialize(tw, list);
                }

                MessageBox.Show("Данные успешно сохранены в XML.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении в XML: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /*private DataContainer DataReader(string fileName)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Файл не найден");
                    return new DataContainer();
                }

                XmlSerializer xmlSerializer = new XmlSerializer(typeof(DataContainer));
                using (TextReader tr = new StreamReader(fileName))
                {
                    return (DataContainer)xmlSerializer.Deserialize(tr);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении хмл");
                return new DataContainer();
            }
        }*/
        private List<Address> DataReader(string fileName)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Файл не найден");
                    return new List<Address>();
                }

                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Address>));
                using (TextReader tr = new StreamReader(fileName))
                {
                    return (List<Address>)xmlSerializer.Deserialize(tr);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении хмл");
                return new List<Address>();
            }
        }
        /*private void button3_Click(object sender, EventArgs e)
        {
            string fileName = "dataContainer.xml";

            //Address newAddress = new Address
            //{
            //    //Country = textBox1.Text,
            //    City = textBox2.Text,
            //    District = textBox3.Text,
            //    Street = textBox4.Text,
            //    HouseNumber = int.Parse(textBox5.Text),
            //    BuildingNumber = (int)numericUpDown1.Value,
            //    ApartNumber = (int)numericUpDown2.Value,
            //};
            Address new1 = new Address(textBox2.Text, textBox3.Text, textBox4.Text, int.Parse(textBox5.Text), (int)numericUpDown1.Value, (int)numericUpDown2.Value);

            List<Address> addresses = new List<Address>();

            if (File.Exists(fileName))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(DataContainer));
                    using (StreamReader sr = new StreamReader(fileName))
                    {
                        DataContainer existData = (DataContainer)serializer.Deserialize(sr);
                        addresses = existData.Addresses ?? new List<Address>();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении XML: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            addresses.Add(new1);
            SaveAddressesToXML(addresses, fileName);
        }*/
        private void button3_Click(object sender, EventArgs e)
        {
            string fileName = "dataContainer.xml";

            //Address newAddress = new Address
            //{
            //    //Country = textBox1.Text,
            //    City = textBox2.Text,
            //    District = textBox3.Text,
            //    Street = textBox4.Text,
            //    HouseNumber = int.Parse(textBox5.Text),
            //    BuildingNumber = (int)numericUpDown1.Value,
            //    ApartNumber = (int)numericUpDown2.Value,
            //};
            Address new1 = new Address(textBox2.Text, textBox3.Text, textBox4.Text, int.Parse(textBox5.Text), (int)numericUpDown1.Value, (int)numericUpDown2.Value);

            List<Address> addresses = new List<Address>();

            if (File.Exists(fileName))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Address>));
                    using (StreamReader sr = new StreamReader(fileName))
                    {
                        List<Address> existData = (List<Address>)serializer.Deserialize(sr);
                        //addresses = existData. ?? new List<Address>();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении XML: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            addresses.Add(new1);
            SaveAddressesToXML(addresses, fileName);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            string fileName = "dataContainer.xml";
            List<Address> readData = DataReader(fileName);

            dataGridView1.Rows.Clear();

            if (readData.Count == 0)
            {
                MessageBox.Show("Файл пуст или данные отсутствуют.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var address in readData)
            {
                dataGridView1.Rows.Add(address.ToString());
            }

            MessageBox.Show("Данные прочитаны", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        /*private void button4_Click(object sender, EventArgs e)
        {
            string fileName = "dataContainer.xml";
            DataContainer readData = DataReader(fileName);

            dataGridView1.Rows.Clear();

            if (readData.Addresses.Count == 0)
            {
                MessageBox.Show("Файл пуст или данные отсутствуют.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var address in readData.Addresses)
            {
                dataGridView1.Rows.Add(address.ToString());
            }

            MessageBox.Show("Данные прочитаны", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }*/
        private void поискToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void сортироватьПоToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        /*private void поискToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Search form4 = new Search(new List<DataContainer> { dataContainer }, this);
            form4.ShowDialog();
        }*/
        private void поискToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Search form4 = new Search(new List<Address> { addresses1 }, this);
            form4.ShowDialog();
        }

        private void оПрограммеToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form5 form5 = new Form5(this);
            this.Hide();
            form5.ShowDialog();
            this.Show();
        }

        /*private void поРегулярнымВыражениямToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Search form4 = new Search(new List<DataContainer> { dataContainer }, this);
            this.Hide();
            form4.ShowDialog();
            this.Show();
        }*/
        private void поРегулярнымВыражениямToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Search form4 = new Search(new List<Address> { addresses1 }, this);
            this.Hide();
            form4.ShowDialog();
            this.Show();
        }

        private void поАлфавитуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6(this);
            this.Hide();
            form6.ShowDialog();
            this.Show();
        }

        private void поДлинеСтрокиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6(this);
            this.Hide();
            form6.ShowDialog();
            this.Show();
        }

        private void сортироватьПоToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form6 form6 = new Form6(this);
            this.Hide();
            form6.ShowDialog();
            this.Show();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }
        public class StreetNameValidationAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    return new ValidationResult("Название улицы не может быть пустым.");
                }

                string streetName = value.ToString();
                if (streetName.Any(c => !char.IsLetterOrDigit(c) && c != ' ' && c != '-'))
                {
                    return new ValidationResult("Название улицы содержит недопустимые символы.");
                }

                return ValidationResult.Success;
            }
        }
    }
}