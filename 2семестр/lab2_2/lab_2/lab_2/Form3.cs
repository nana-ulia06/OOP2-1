using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace lab_2
{
    public partial class Form3 : Form
    {
        private DataContainer dataContainer = new DataContainer();
        public Form3()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form3_Load);
            menuStrip1.Visible = false;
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
        public class Address
        {
            [Required(ErrorMessage = "Поле 'Страна' обязательно для заполнения.")]
            public string Country { get; set; }
            [Required(ErrorMessage = "Поле 'Город' обязательно для заполнения.")]
            public string City { get; set; }
            [Required(ErrorMessage = "Поле 'Район' обязательно для заполнения.")]
            public string District { get; set; }
            [Required(ErrorMessage = "Поле 'Улица' обязательно для заполнения.")]
            public string Street { get; set; }
            [PersonalValidAttribute(ErrorMessage = "Поле 'Номер дома' обязательно для заполнения.")]
            public int HouseNumber { get; set; }
            [Required(ErrorMessage = "Поле 'Номер корпуса' обязательно для заполнения.")]
            public int BuildingNumber { get; set; }
            [Required(ErrorMessage = "Поле 'Номер квартиры' обязательно для заполнения.")]
            public int ApartNumber { get; set; }
            public Address() { }
            public Address(string country, string city, string district, string street,
                int houseNum, int buildNum, int apartNum)
            {
                Country = country;
                City = city;
                District = district;
                Street = street;
                HouseNumber = houseNum;
                BuildingNumber = buildNum;
                ApartNumber = apartNum;
            }
            public override string ToString()
            {
                return $"{Country}, г. {City}, р. {District}, ул. {Street}, д. {HouseNumber}, корп. {BuildingNumber}, кв. {ApartNumber}";
            }
        }
        public class Developer
        {
            [Required(ErrorMessage = "Поле 'Название компании застройщика' обязательно для заполнения.")]
            public string Name { get; set; }
            [Required(ErrorMessage = "Поле 'Тип компании застройщика' обязательно для заполнения.")]
            public string Type { get; set; }
            [Required(ErrorMessage = "Поле 'Юридический адрес компании застройщика' обязательно для заполнения.")]
            public string LawyerAddress { get; set; }
            public Developer() { }
            public Developer(string name, string type, string lawyerAddress)
            {
                Name = name;
                Type = type;
                LawyerAddress = lawyerAddress;
            }
            public override string ToString()
            {
                return $"{Type} *{Name}*, Адрес: {LawyerAddress}";
            }
        }
        public class PersonalValidAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                if (value is int intValue && intValue <= 0) { return new ValidationResult(ErrorMessage); }
                return ValidationResult.Success;
            }
        }
        public class DataContainer
        {
            public List<Address> Addresses { get; set; } = new List<Address>();
            public List<Developer> Developers { get; set; } = new List<Developer>();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            Hide();
            form1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string country = textBox1.Text;
            string city = textBox2.Text;
            string district = textBox3.Text;
            string street = textBox4.Text;
            int houseNum = int.Parse(textBox5.Text);
            int buildNum = (int)numericUpDown1.Value;
            int aprtNum = (int)numericUpDown2.Value;

            Address address = new Address(country, city, district, street,
                houseNum, buildNum, aprtNum);

            string devName = textBox6.Text;

            string devType = string.Empty;
            if (radioButton1.Checked)
                devType = "ООО";
            if (radioButton2.Checked)
                devType = "ОАО";
            if (radioButton3.Checked)
                devType = "ИП";

            string lawAddress = textBox7.Text;

            Developer developer = new Developer(devName, devType, lawAddress);

            dataGridView1.Rows.Add(address.ToString(), developer.ToString());

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text))
            {
                MessageBox.Show("Заполните все поля адреса и застройщика!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox5.Text, out int houseNumber))
            {
                MessageBox.Show("Введите корректный номер дома!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numericUpDown1.Value == null || numericUpDown2.Value == null)
            {
                MessageBox.Show("Введите необходимые значения корпуса и номера квартиры!");
            }
            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked)
            {
                MessageBox.Show("Введите необходимый тип компании застройщика!");
            }

            dataContainer.Addresses.Add(address);
            dataContainer.Developers.Add(developer);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Адрес", "Адрес");
            dataGridView1.Columns.Add("Застройщик", "Застройщик");

            dataGridView1.Columns["Адрес"].Width = 500;
            dataGridView1.Columns["Застройщик"].Width = 300;

            UpdateDateTime();
        }
        private void SaveAddressAndDevelopersToXML(List<Address> addresses, List<Developer> developers, string fileName)
        {
            try
            {
                DataContainer data = new DataContainer { Addresses = addresses, Developers = developers };

                XmlSerializer serializer = new XmlSerializer(typeof(DataContainer));
                using (TextWriter tw = new StreamWriter(fileName, false)) // Перезапись файла без очистки
                {
                    serializer.Serialize(tw, data);
                }

                MessageBox.Show("Данные сохранены в XML");
            }
            catch (Exception ex)
            {
                MessageBox.Show("При сохранении в XML произошла ошибка: " + ex.Message);
            }
        }
        private DataContainer DataReader(string fileName)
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
        }
        private void button3_Click(object sender, EventArgs e)
        {
            string fileName = "dataContainer.xml";

            Address newAddress = new Address
            {
                Country = textBox1.Text,
                City = textBox2.Text,
                District = textBox3.Text,
                Street = textBox4.Text,
                HouseNumber = int.Parse(textBox5.Text),
                BuildingNumber = (int)numericUpDown1.Value,
                ApartNumber = (int)numericUpDown2.Value,
            };

            string devType = string.Empty;
            if (radioButton1.Checked)
                devType = "ООО";
            if (radioButton2.Checked)
                devType = "ОАО";
            if (radioButton3.Checked)
                devType = "ИП";

            Developer newDeveloper = new Developer
            {
                Name = textBox6.Text,
                Type = devType,
                LawyerAddress = textBox7.Text
            };

            List<Address> addresses = new List<Address>();
            List<Developer> developers = new List<Developer>();

            if (File.Exists(fileName))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(DataContainer));
                    using (StreamReader sr = new StreamReader(fileName))
                    {
                        DataContainer existData = (DataContainer)serializer.Deserialize(sr);
                        addresses = existData.Addresses ?? new List<Address>();
                        developers = existData.Developers ?? new List<Developer>();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении XML");
                }
            }

            addresses.Add(newAddress);
            developers.Add(newDeveloper);

            SaveAddressAndDevelopersToXML(addresses, developers, fileName);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string fileName = "dataContainer.xml";
            DataContainer readData = DataReader(fileName);

            dataGridView1.Rows.Clear();

            if (readData.Addresses.Count == 0 && readData.Developers.Count == 0)
            {
                MessageBox.Show("Файл пуст или данные отсутствуют.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.Rows.Clear();

            for (int i = 0; i < readData.Addresses.Count; i++)
            {
                string addressStr = readData.Addresses[i].ToString();
                string developerStr = i < readData.Developers.Count ? readData.Developers[i].ToString() : "";

                dataGridView1.Rows.Add(addressStr, developerStr);
            }

            MessageBox.Show("Данные прочитаны");
        }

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
            menuStrip1.Hide();
        }

        private void поискToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Search form4 = new Search(new List<DataContainer> { dataContainer }, this);
            form4.ShowDialog();
        }

        private void оПрограммеToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form5 form5 = new Form5(this);
            this.Hide();
            form5.ShowDialog();
            this.Show();
        }

        private void поРегулярнымВыражениямToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Search form4 = new Search(new List<DataContainer> { dataContainer }, this);
            this.Hide();
            form4.ShowDialog();
            this.Show();
        }

        private void поАлфавитуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SortByABC();
        }

        private void поДлинеСтрокиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SortByLength();
        }

        private void сортироватьПоToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            
        }
        // Метод для загрузки данных из XML
        private List<DataContainer> LoadDataFromFile(string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                    MessageBox.Show("Файл не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return new List<DataContainer>();
                }

                XmlSerializer serializer = new XmlSerializer(typeof(List<DataContainer>));
                using (StreamReader reader = new StreamReader(filename))
                {
                    return (List<DataContainer>)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<DataContainer>();
            }
        }
        private void UpdateDataGridView(List<Address> addresses, List<Developer> devs)
        {
            dataGridView1.Rows.Clear();

            for (int i=0;i<addresses.Count;i++)
            {
                string addressStr = addresses[i].ToString();
                string developerStr = i < devs.Count ? devs[i].ToString() : "";

                dataGridView1.Rows.Add(addressStr, developerStr);
            }
        }
        private void SortByABC()
        {
            var sortedAddress = dataContainer.Addresses.OrderBy(a => a.ToString()).ToList();
            var sortedDevelopers = dataContainer.Developers.OrderBy(a => a.ToString()).ToList();

            UpdateDataGridView(sortedAddress, sortedDevelopers);
            MessageBox.Show("Сортировка по алфавиту завершена.");
        }
        private void SortByLength()
        {
            var sortedAddress = dataContainer.Addresses.OrderBy(a => a.Country.ToString().Length).ToList();
            var sortedDevelopers = dataContainer.Developers.OrderBy(d => d.Name.ToString().Length).ToList();

            UpdateDataGridView(sortedAddress, sortedDevelopers);
            MessageBox.Show("Сортировка по длине слов в названии страны и застройщика завершена.");
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            numericUpDown1.Value = numericUpDown1.Minimum;
            numericUpDown2.Value = numericUpDown2.Minimum;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach(DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.Remove(row);
                }
                MessageBox.Show("Строка удалена.");
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void UpdateDateTime()
        {
            toolStripStatusLabel1.Text += " | " + DateTime.Now.ToString("G");
        }
        private void UpdateStatus(string message)
        {
            toolStripStatusLabel1.Text = message;
        }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
            UpdateStatus("Объект добавлен. Текущее количество: " + dataContainer.Addresses.Count);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            menuStrip1.Visible = !menuStrip1.Visible;
        }
    }
}