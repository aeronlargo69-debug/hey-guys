using System;
using System.Windows.Forms;

namespace calcu
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Length");
            comboBox1.Items.Add("Weight");
            comboBox1.Items.Add("Volume");
            comboBox1.Items.Add("Temperature");
            comboBox1.SelectedIndex = 2; 

            comboBox2.Items.Clear();
            comboBox2.Items.Add("Milliliter");
            comboBox2.Items.Add("Liter");
            comboBox2.Items.Add("Gallon");
            comboBox2.SelectedIndex = 0;

            comboBox3.Items.Clear();
            comboBox3.Items.Add("Milliliter");
            comboBox3.Items.Add("Liter");
            comboBox3.Items.Add("Gallon");
            comboBox3.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


            string category = comboBox1.SelectedItem?.ToString();
            if (category == null) return;

            if (category == "Length")
            {
                Form5 f = new Form5(); // your length form
                f.Show();
                this.Hide();
            }
            else if (category == "Weight")
            {
                Form6 f = new Form6();
                f.Show();
                this.Hide();
            }
            else if (category == "Volume")
            {
                // Already in Form7 → do nothing
            }
            else if (category == "Temperature")
            {
                Form8 f = new Form8();
                f.Show();
                this.Hide();
            }
        }

        private void BT000_Click(object sender, EventArgs e) { textBox1.Text += "0"; DoConvert(); }
        private void BT111_Click(object sender, EventArgs e) { textBox1.Text += "1"; DoConvert(); }
        private void BT222_Click(object sender, EventArgs e) { textBox1.Text += "2"; DoConvert(); }
        private void BT333_Click(object sender, EventArgs e) { textBox1.Text += "3"; DoConvert(); }
        private void BT444_Click(object sender, EventArgs e) { textBox1.Text += "4"; DoConvert(); }
        private void BT555_Click(object sender, EventArgs e) { textBox1.Text += "5"; DoConvert(); }
        private void BT666_Click(object sender, EventArgs e) { textBox1.Text += "6"; DoConvert(); }
        private void BT777_Click(object sender, EventArgs e) { textBox1.Text += "7"; DoConvert(); }
        private void BT888_Click(object sender, EventArgs e) { textBox1.Text += "8"; DoConvert(); }
        private void BT999_Click(object sender, EventArgs e) { textBox1.Text += "9"; DoConvert(); }

        private void DoConvert()
        {
            if (!double.TryParse(textBox1.Text, out double value)) return;

           
            double ml = comboBox2.SelectedItem.ToString() switch
            {
                "Milliliter" => value,
                "Liter" => value * 1000,
                "Gallon" => value * 3785.41,
                _ => 0
            };

           
            double result = comboBox3.SelectedItem.ToString() switch
            {
                "Milliliter" => ml,
                "Liter" => ml / 1000,
                "Gallon" => ml / 3785.41,
                _ => 0
            };

            textBox2.Text = Math.Round(result, 4).ToString();
        }
    }
}