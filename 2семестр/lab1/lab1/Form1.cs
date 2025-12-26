using System;
using System.Windows.Forms;

namespace lab1
{
    public interface ICalculator {
        void CostForKg(int cost, int volume);
        void CostForSelf(int cost);
        void CostForMonth(int cost, int volume, int consumption);
    }
    public partial class Form1 : Form
    {
        private Calculator calculator;
        public Form1()
        {
            InitializeComponent();
            calculator = new Calculator();
            calculator.Calculated += UpdateResult;
        }
        private void UpdateResult(string result)
        {
            textBox4.Text = result;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (TryParseInputs(out int cost, out int volume))
            calculator.CostForKg(cost, volume);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (TryParseInputs(out int cost))
                calculator.CostForSelf(cost);
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (TryParseInputs(out int cost, out int volume, out int consumption))
                calculator.CostForMonth(cost, volume, consumption);
        }
        private bool TryParseInputs(out int cost, out int volume, out int consumption)
        {
            cost = volume = consumption = 0;
            try
            {
                if (!int.TryParse(textBox1.Text, out cost) || !int.TryParse(textBox2.Text, out volume)
                    || !int.TryParse(textBox3.Text, out consumption) || cost <= 0 || volume <= 0 || consumption  <= 0)
                    throw new Exception("Введите корректное значение");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
                return false;
            }
        }
        private bool TryParseInputs(out int cost, out int volume)
        {
            cost = volume = 0;
            try
            {
                if (!int.TryParse(textBox1.Text, out cost) || !int.TryParse(textBox2.Text, out volume)
                    || cost <= 0 || volume <= 0)
                    throw new Exception("Введите корректное значение");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
                return false;
            }
        }
        private bool TryParseInputs(out int cost)
        {
            cost = 0;
            try
            {
                if (!int.TryParse(textBox1.Text, out cost) || cost <= 0)
                    throw new Exception("Введите корректное значение");
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
                return false;
            }
        }
        public class Calculator : ICalculator
        {
            public delegate void CalculatorHandler(string result);
            public event CalculatorHandler Calculated;

            private const int fixCost = 5;
            public void CostForKg(int cost, int volume)
            {
                try
                {
                    int costKg = cost / volume;
                    Calculated?.Invoke($"{costKg}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ОШибка при расчёте");
                }
            }
            public void CostForSelf(int cost)
            {
                try
                {
                    int costSelf = cost - fixCost;
                    Calculated?.Invoke($"{costSelf}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ОШибка при расчёте");
                }
            }
            public void CostForMonth(int cost, int volume, int consumption)
            {
                try
                {
                    int costKg = cost / volume;
                    int monthlyCost = consumption * costKg;
                    Calculated?.Invoke($"{monthlyCost}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ОШибка при расчёте");
                }
            }
        }
    }
}
