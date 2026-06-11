using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace automob
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "automobDataSet.cars". При необходимости она может быть перемещена или удалена.
            this.carsTableAdapter.Fill(this.automobDataSet.cars);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "automobDataSet.drivers". При необходимости она может быть перемещена или удалена.
            this.driversTableAdapter.Fill(this.automobDataSet.drivers);

        }

        private void buttonAddAuto_Click(object sender, EventArgs e)
        {
            FormAuto form=new FormAuto();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void buttonAddDriver_Click(object sender, EventArgs e)
        {
            FormDriver form = new FormDriver();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void buttonApp_Click(object sender, EventArgs e)
        {
            FormApp form = new FormApp();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormRepair form = new FormRepair();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }
    }
}
