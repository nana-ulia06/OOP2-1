using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using static lab_2.Form3;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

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
            listBox1.Items.Clear();
            string query = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введите поисковый запрос.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string regexPattern = Regex.Escape(query).Replace(@"\*", ".*").Replace(@"\?", ".");

            bool isRegex = query.Contains("*") || query.Contains("?") || query.Contains("|");

            try
            {
                List<string> results = new List<string>();

                if (isRegex)
                {
                    Regex regex = new Regex(regexPattern, RegexOptions.IgnoreCase);
                    results = dataContainers.SelectMany(d => d.Addresses)
                        .Where(a => regex.IsMatch(a.ToString()))
                        .Select(a => "Адрес: " + a.ToString())
                        .ToList();

                    results.AddRange(dataContainers.SelectMany(d => d.Developers)
                        .Where(dev => regex.IsMatch(dev.ToString()))
                        .Select(dev => "Застройщик: " + dev.ToString()));
                }
                
                else
                {
                    results.AddRange(dataContainers.SelectMany(d => d.Addresses)
                        .Where(a => a.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        .Select(a => "Адрес: " + a.ToString()));

                    results.AddRange(dataContainers.SelectMany(d => d.Developers)
                        .Where(dev => dev.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        .Select(dev => "Застройщик: " + dev.ToString()));
                }

                if (results.Any())
                {
                    listBox1.Items.AddRange(results.ToArray());
                }
                else
                {
                    listBox1.Items.Add("Нет совпадений");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка в формате регулярного выражения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            parentForm.Show(); // Показываем Form3 после закрытия Form5
        }
        private void SaveSearchValueToXml(List<Address> addresses, List<Developer> developers, string filename)
        {
            try
            {
                List<Address> existingAddresses = new List<Address>();
                List<Developer> existingDevelopers = new List<Developer>();

                if(File.Exists(filename))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(DataContainer));
                    using (StreamReader sr = new StreamReader(filename, false))
                    {
                        DataContainer existData = (DataContainer)serializer.Deserialize(sr);
                        existingAddresses = existData.Addresses ?? new List<Address>();
                        existingDevelopers = existData.Developers ?? new List<Developer>();
                    }
                }

                existingAddresses.AddRange(addresses);
                existingDevelopers.AddRange(developers);

                DataContainer dC = new DataContainer { Addresses= addresses, Developers= developers};

                XmlSerializer xmlSerializer = new XmlSerializer(typeof(DataContainer));
                using (TextWriter tw = new StreamWriter(filename, false))
                {
                    xmlSerializer.Serialize(tw, dC);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("При сохранении в XML произошла ошибка: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            string filename = "searchData.xml";

            List<Address> searchAddresses = new List<Address>();
            List<Developer> searchDevelopers = new List<Developer>();

            foreach (var item in listBox1.Items)
            {
                string result = item.ToString();

                if (result.StartsWith("Адрес: "))
                {
                    string addressString = result.Substring(7).Trim(); // Убираем "Адрес: "
                    var adr = dataContainers.SelectMany(d => d.Addresses)
                                            .FirstOrDefault(a => a.ToString() == addressString);
                    if (adr != null)
                    {
                        searchAddresses.Add(adr);
                    }
                }

                else if (result.StartsWith("Застройщик: "))
                {
                    string developerString = result.Substring(12).Trim(); // Убираем "Застройщик: "
                    var dvlpr = dataContainers.SelectMany(d => d.Developers)
                                               .FirstOrDefault(v => v.ToString() == developerString);
                    if (dvlpr != null)
                    {
                        searchDevelopers.Add(dvlpr);
                    }
                }

                if (searchAddresses.Count == 0 && searchDevelopers.Count == 0)
                {
                    MessageBox.Show("Нет данных для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveSearchValueToXml(searchAddresses, searchDevelopers, filename);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
