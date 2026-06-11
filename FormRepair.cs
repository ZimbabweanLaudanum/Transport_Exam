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
    public partial class FormRepair : Form
    {
        automobDataSet.carsRow car;
        DataRowView dr;
        decimal cost;
        public FormRepair()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (car is null || cost == 0 )
            {
                MessageBox.Show("Не выбрана машина. Повторите попытку");
                return;
            }
            repairsTableAdapter1.InsertQuery((int)comboBox1.SelectedValue, cost, dateTimePicker1.Value);
            MessageBox.Show("Успешное добавление");
        }

        private void FormRepair_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = carsTableAdapter1.GetData();
            comboBox1.DisplayMember = "car_name";
            comboBox1.ValueMember = "car_id";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dr = comboBox1.SelectedItem as DataRowView;
            int id = Convert.ToInt32(dr["car_id"]);
            car = carsTableAdapter1.GetData().Where(c => c.car_id == (int)id).FirstOrDefault();
            cost = (decimal)car.car_weight_limit * (decimal)1.3;
            labelCost.Text = cost.ToString();
        }
    }
}
