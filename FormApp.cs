using automob.automobDataSetTableAdapters;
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
    public partial class FormApp : Form
    {
        automobDataSet.driversRow driver;
        automobDataSet.carsRow car;
        decimal cost;
        DataRowView dr;
        public FormApp()
        {
            InitializeComponent();
        }

        private void FormApp_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = carsTableAdapter1.GetData();
            comboBox1.DisplayMember = "car_name";
            comboBox1.ValueMember = "car_id";
        }

        private void buttonApp_Click(object sender, EventArgs e)
        {
            if (driver is null || car is null || cost == 0)
            {
                MessageBox.Show("Не выбрана машина. Повторите попытку");
                return;
            }
            transportationsTableAdapter1.InsertQuery((int)comboBox1.SelectedValue, (int)driver.driver_id, cost, dateTimePicker1.Value, 1);
            MessageBox.Show("Успешное добавление");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dr = comboBox1.SelectedItem as DataRowView;
            int id = Convert.ToInt32(dr["car_id"]);
            //int id = (int)comboBox1.SelectedValue;
            //MessageBox.Show(id.ToString());
            car = carsTableAdapter1.GetData().Where(c => c.car_id == (int)id).FirstOrDefault();
            driver = driversTableAdapter1.GetData().Where(d => d.driver_id == car.car_driver).FirstOrDefault();
            labelDriver.Text = driver.driver_name.ToString();
            numericUpDown1.Maximum = car.car_weight_limit;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            cost = (decimal)numericUpDown1.Value * (decimal)1.5;
            labelCost.Text = cost.ToString();
        }
    }
}
