using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static lab_2.Form3;

namespace lab_2
{
    public partial class Form5 : Form
    {
        private Form3 parentForm;
        public Form5(Form3 parent)
        {
            InitializeComponent();
            parentForm = parent;

            this.FormClosed += Form5_FormClosed;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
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
        private void Form5_FormClosed(object sender, FormClosedEventArgs e)
        {
            parentForm.Show(); // Показываем Form3 после закрытия Form5
        }
    }
}
