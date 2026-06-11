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
    public partial class FormAuto : Form
    {
        public FormAuto()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text.Length == 0)
            {
                MessageBox.Show("Не введено название. Повторите попытку.");
                return;
            }

            carsTableAdapter1.Insert(textBoxName.Text, (int)comboBox1.SelectedValue, (int)numericUpDownWeight.Value);
            MessageBox.Show("Успешное добавление");
        }

        private void FormAuto_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource=driversTableAdapter1.GetData();
            comboBox1.DisplayMember = "driver_name";
            comboBox1.ValueMember = "driver_id";
        }
    }
}
