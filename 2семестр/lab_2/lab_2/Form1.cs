using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static lab_2.Form3;
namespace lab_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            checkBox1.CheckedChanged += CheckBox_CheckedChanged;
            checkBox2.CheckedChanged += CheckBox_CheckedChanged;
            checkBox3.CheckedChanged += CheckBox_CheckedChanged;
            checkBox4.CheckedChanged += CheckBox_CheckedChanged;
            checkBox5.CheckedChanged += CheckBox_CheckedChanged;

            comboBox1.Items.AddRange(new string[] { "Кирпич", "Блок", "Дерево", "Листовой металл" });
            comboBox1.Text = "Материал...";

            trackBar1.Minimum = 1;
            trackBar1.Maximum = 10;
            trackBar1.TickFrequency = 1;
            trackBar1.SmallChange = 1;
            trackBar1.LargeChange = 1;
            trackBar1.Value = 1;
        }
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            
        }
        public class Apartment
        {
            public float MetricArea { get; set; }
            public int RoomCount { get; set; }
            public int YearOfBuilding { get; set; }
            public string Material { get; set; }
            public int Floor { get; set; }
            public bool HasKitchen { get; set; }
            public bool HasBathroom { get; set; }
            public bool HasToilet { get; set; }
            public bool HasUnderRoom { get; set; }
            public bool HasBalcony { get; set; }
            public Address ApartAddress { get; set; }

            public const int costForMetr = 4000;
            public Apartment(float metricArea, int roomCount, int yearOfBuilding,
                string material, int floor, bool hasKitchen, bool hasBathroom,
                bool hasToilet, bool hasUnderRoom, bool hasBalcony,
                Address apartAddress)
            {
                MetricArea = metricArea;
                RoomCount = roomCount;
                YearOfBuilding = yearOfBuilding;
                Material = material;
                Floor = floor;
                HasKitchen = hasKitchen;
                HasBathroom = hasBathroom;
                HasToilet = hasToilet;
                HasUnderRoom = hasUnderRoom;
                HasBalcony = hasBalcony;
                ApartAddress = apartAddress;
            }
            private int GetMaterialEquivalent(string material) // получаем коэфф для каждого материала
            {
                switch (material)
                {
                    case "Кирпич": return 1;
                    case "Блок": return 2;
                    case "Дерево": return 1;
                    case "Листовой металл": return 3;
                    default: return 1;
                }
            }
            private double GetFloorEquivalent(int floor)
            {
                if (floor == 1) return 0.9;
                if (floor >= 2 && floor <= 5) return 1.1;
                if (floor >= 6 && floor <= 9) return 1.0;
                if (floor == 10) return 0.8;
                return 1.0;
            }
            private Dictionary<string, int> RoomPrices = new Dictionary<string, int>
            {
                { "Кухня", 5000 },
                { "Балкон", 5500 },
                { "Ванная", 7000 },
                { "Туалет", 3000 },
                { "Подвал", 5000 }
            };
            public int ApartmentCost()
            {
                int basePrice = (int)(MetricArea * costForMetr);
                int materialEquivalent = GetMaterialEquivalent(Material);
                int roomCost = 0;
                if (HasKitchen) roomCost += RoomPrices["Кухня"];
                if (HasBalcony) roomCost += RoomPrices["Балкон"];
                if (HasBathroom) roomCost += RoomPrices["Ванная"];
                if (HasToilet) roomCost += RoomPrices["Туалет"];
                if (HasUnderRoom) roomCost += RoomPrices["Подвал"];

                double floorEquivalent = GetFloorEquivalent(Floor);

                int price = (int)((basePrice * materialEquivalent + roomCost) * floorEquivalent);

                return price;
            }
            public override string ToString()
            {
                return $"Квартира: {MetricArea} м², {RoomCount} комн., {Material}, этаж {Floor}, " +
                       $"Стоимость: {ApartmentCost()} руб.";
            }
        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            Hide();
            form3.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedMaterial = comboBox1.SelectedItem.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Валидация ввода
            if (!float.TryParse(textBox1.Text, out float metricArea) || metricArea <= 0)
            {
                MessageBox.Show("Введите корректный метраж!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(textBox2.Text, out int roomCount) || roomCount < 0)
            {
                MessageBox.Show("Введите корректное количество комнат!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool hasKitchen = checkBox1.Checked;
            bool hasBalcony = checkBox2.Checked;
            bool hasBathroom = checkBox3.Checked;
            bool hasToilet = checkBox4.Checked;
            bool hasUnderRoom = checkBox5.Checked;

            // Учитываем количество выбранных комнат
            roomCount += Convert.ToInt32(hasKitchen) + Convert.ToInt32(hasBalcony) +
                         Convert.ToInt32(hasBathroom) + Convert.ToInt32(hasToilet) +
                         Convert.ToInt32(hasUnderRoom);

            // Проверка выбора материала
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите материал!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int floor = trackBar1.Value;
            if (floor == 0)
            {
                MessageBox.Show("Выберите этаж!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Создаем объект квартиры для расчета
            Apartment apt = new Apartment(
                metricArea: metricArea,
                roomCount: roomCount,
                yearOfBuilding: 2000,
                material: comboBox1.SelectedItem.ToString(),
                floor: floor,
                hasKitchen: hasKitchen,
                hasBathroom: hasBathroom,
                hasToilet: hasToilet,
                hasUnderRoom: hasUnderRoom,
                hasBalcony: hasBalcony,
                apartAddress: new Address( "Минск", "Ленинский", "Ул. Белорусская", 21, 1, 713)
            );

            // Обновляем метку с ценой
            textBox3.Text = $"{apt.ApartmentCost()} руб.";
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void поискToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}