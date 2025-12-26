using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;
using static lab_2.Form3;

namespace lab_2
{
    public partial class Search : Form
    {
        private List<DataContainer> dataContainers;
        private Form3 parentForm;

        public Search(List<DataContainer> dataForm3, Form3 parent)
        {
            InitializeComponent();
            this.dataContainers = dataForm3 ?? new List<DataContainer>();
            parentForm = parent;
            this.FormClosed += Form4_FormClosed;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // Инициализация формы (если нужно)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Program.MainForm == null || Program.MainForm.IsDisposed)
            {
                Program.MainForm = new Form3();
                Program.MainForm.Show();
            }
            else
            {
                Program.MainForm.Focus();
            }
            Hide();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear(); // Очистка списка перед новым поиском
            string query = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введите поисковый запрос.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isRegex = query.Contains("*") || query.Contains("?") || query.Contains("|");

            try
            {
                List<string> results = new List<string>();

                if (isRegex)
                {
                    // Попытка скомпилировать регулярное выражение
                    try
                    {
                        Regex regex = new Regex(query, RegexOptions.IgnoreCase);
                        results = dataContainers
                            .SelectMany(d => d.Addresses) // Выбираем все адреса
                            .Where(a => regex.IsMatch(a.ToString())) // Фильтруем по регулярному выражению
                            .Select(a => "Адрес: " + a.ToString()) // Преобразуем в строку
                            .ToList();
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show("Некорректное регулярное выражение: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    // Обычный поиск по подстроке
                    results = dataContainers
                        .SelectMany(d => d.Addresses) // Выбираем все адреса
                        .Where(a => a.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) // Фильтруем по подстроке
                        .Select(a => "Адрес: " + a.ToString()) // Преобразуем в строку
                        .ToList();
                }

                if (results.Any())
                {
                    listBox1.Items.AddRange(results.ToArray()); // Добавляем результаты в ListBox
                }
                else
                {
                    listBox1.Items.Add("Нет совпадений"); // Если результатов нет
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Обработка выбора элемента в ListBox (если нужно)
        }

        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            parentForm.Show(); // Показываем Form3 после закрытия Search
        }

        private void SaveSearchValueToXml(List<Address> addresses, string filename)
        {
            try
            {
                DataContainer dC = new DataContainer { Addresses = addresses };

                XmlSerializer xmlSerializer = new XmlSerializer(typeof(DataContainer));
                using (TextWriter tw = new StreamWriter(filename, false))
                {
                    xmlSerializer.Serialize(tw, dC);
                }

                MessageBox.Show("Результаты поиска сохранены в XML.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("При сохранении в XML произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string filename = "searchData.xml";

            List<Address> searchAddresses = new List<Address>();

            // Собираем адреса из результатов поиска
            foreach (var item in listBox1.Items)
            {
                string result = item.ToString();

                if (result.StartsWith("Адрес: "))
                {
                    string addressString = result.Substring(7).Trim(); // Убираем "Адрес: "
                    var adr = dataContainers
                        .SelectMany(d => d.Addresses)
                        .FirstOrDefault(a => a.ToString() == addressString);

                    if (adr != null)
                    {
                        searchAddresses.Add(adr);
                    }
                }
            }

            if (searchAddresses.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveSearchValueToXml(searchAddresses, filename);
        }
    }
}