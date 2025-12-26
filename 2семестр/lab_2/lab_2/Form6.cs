using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using static lab_2.Form3;

namespace lab_2
{
    public partial class Form6 : Form
    {
        private List<DataContainer> dataContainers;
        private Form3 parentForm;

        public Form6( Form3 parent)
        {
            InitializeComponent();
            parentForm = parent;
            this.FormClosed += Form6_FormClosed;
        }

        private void Form6_FormClosed(object sender, FormClosedEventArgs e)
        {
            parentForm.Show();
        }

        private void buttonABC_Click(object sender, EventArgs e)
        {
            if (!dataContainers.Any())
            {
                MessageBox.Show("Нет данных для сортировки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var container in dataContainers)
            {
                // Сортировка по улице в алфавитном порядке
                container.Addresses = container.Addresses
                    .OrderBy(a => a?.Street ?? string.Empty) // Сортируем по улице
                    .ToList();
            }
        }

        private void buttonLength_Click(object sender, EventArgs e)
        {
            if (!dataContainers.Any())
            {
                MessageBox.Show("Нет данных для сортировки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var container in dataContainers)
            {
                // Сортировка по длине строки
                container.Addresses = container.Addresses
                    .OrderBy(a => a?.ToString()?.Length ?? 0)
                    .ToList();
            }
        }

        private void button3_Click(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            SaveDataToXml();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadDataFromXml();
        }
        private void LoadDataFromXml()
        {
            const string filename = "dataContainer.xml";

            if (!File.Exists(filename))
            {
                MessageBox.Show("Файл данных не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<DataContainer>));
                using (TextReader fs = new StreamReader(filename))
                {
                    try
                    {
                        var deserialized = serializer.Deserialize(fs);
                        if (deserialized is List<DataContainer> loadedData)
                        {
                            dataContainers = loadedData;
                            MessageBox.Show("Данные успешно загружены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Формат файла некорректен.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dataContainers = new List<DataContainer>();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при чтении данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dataContainers = new List<DataContainer>();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataContainers = new List<DataContainer>();
            }
        }
        private void SaveDataToXml()
        {
            const string filename = "dataContainer.xml";

            if (dataContainers == null || dataContainers.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<DataContainer>));
                using (TextWriter fs = new StreamWriter(filename))
                {
                    serializer.Serialize(fs, dataContainers);
                }
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
