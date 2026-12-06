using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.AddRange(new string[] { "Сервер", "Рабочая станция", "Ноутбук" });
            comboBox2.Items.AddRange(new string[] { "Intel", "AMD" });
            comboBox3.Items.AddRange(new string[] {"32-bit", "64-bit"});
            comboBox4.Items.AddRange(new string[] {"L1", "L2", "L3"});
            comboBox5.Items.AddRange(new string[] {"NVIDIA", "AMD"});


        }

        private void button1_Click(object sender, EventArgs e)
        {
            CalculateCost();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox24_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox25_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox20_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown7_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown9_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown8_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox28_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox30_TextChanged(object sender, EventArgs e)
        {

        }

        private void SaveData()
        {

            if (!CheckValue())
            {
                return;
            }
            var data = new JObject
            {
                ["ComputerType"] = comboBox1.Text,
                ["Processor"] = new JObject
                {
                    ["Manufactures"] = comboBox2.Text,
                    ["Series"] = numericUpDown1.Value,
                    ["Model"] = textBox8.Text,
                    ["CoreCount"] = numericUpDown2.Value,
                    ["Frequency"] = numericUpDown3.Value,
                    ["MaxFrequency"] = numericUpDown4.Value,
                    ["ArchitectureBitWidth"] = comboBox3.Text,
                    ["CacheSize"] = comboBox4.Text
                },
                ["GraphicsCard"] = new JObject
                {
                    ["Manufactures"] = comboBox5.Text,
                    ["Series"] = numericUpDown5.Value,
                    ["Model"] = textBox20.Text,
                    ["Frequency"] = numericUpDown6.Value,
                    ["MemorySize"] = numericUpDown7.Value
                },
                ["RAM"] = new JObject
                {
                    ["Size"] = numericUpDown9.Value,
                    ["Type"] = textBox31.Text
                },
                ["HardDrive"] = new JObject
                {
                    ["Size"] = numericUpDown8.Value,
                    ["Type"] = textBox28.Text
                },
                ["PurchaseDate"] = dateTimePicker2.Value.ToString("yyyy-MM-dd")
            };

            File.WriteAllText("data.json", data.ToString());
            MessageBox.Show("Данные успешно сохранены");
            ClearFields();
            textBox30.Text = "Данные успешно сохранены";
            
        }
        private void LoadData()
        {
            try
            {
                var data = JObject.Parse(File.ReadAllText("data.json"));

                comboBox1.Text = data["ComputerType"].ToString();
                comboBox2.Text = data["Processor"]["Manufactures"].ToString();
                numericUpDown1.Value = Convert.ToDecimal(data["Processor"]["Series"]);
                textBox8.Text = data["Processor"]["Model"].ToString();
                numericUpDown2.Value = Convert.ToDecimal(data["Processor"]["CoreCount"]);
                numericUpDown3.Value = Convert.ToDecimal(data["Processor"]["Frequency"]);
                numericUpDown4.Value = Convert.ToDecimal(data["Processor"]["MaxFrequency"]);
                comboBox3.Text = data["Processor"]["ArchitectureBitWidth"].ToString();
                comboBox4.Text = data["Processor"]["CacheSize"].ToString();
                comboBox5.Text = data["GraphicsCard"]["Manufactures"].ToString();
                numericUpDown5.Value = Convert.ToDecimal(data["GraphicsCard"]["Series"]);
                textBox20.Text = data["GraphicsCard"]["Model"].ToString();
                numericUpDown6.Value = Convert.ToDecimal(data["GraphicsCard"]["Frequency"]);
                numericUpDown7.Value = Convert.ToDecimal(data["GraphicsCard"]["MemorySize"]);
                numericUpDown9.Value = Convert.ToDecimal(data["RAM"]["Size"]);
                textBox31.Text = data["RAM"]["Type"].ToString();
                numericUpDown8.Value = Convert.ToDecimal(data["HardDrive"]["Size"]);
                textBox28.Text = data["HardDrive"]["Type"].ToString();
                dateTimePicker2.Value = DateTime.Parse(data["PurchaseDate"].ToString());

                MessageBox.Show("Данные успешно загружены");
                textBox30.Text = "Данные успешно загружены";

            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Файл не найден");
                textBox30.Text = "Файл не найден";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        public double sum = 0;
        private void CalculateCost()
        {

           

            if (!CheckValue())
            {
                return;
            }
            double cost = 0;
            cost += (double)numericUpDown3.Value * 50; // Примерная стоимость по частоте процессора
            cost += (double)numericUpDown6.Value * 30; // Примерная стоимость по частоте видеокарты
            cost += (double)numericUpDown9.Value * 20; // Примерная стоимость по размеру ОЗУ
            cost += (double)numericUpDown8.Value * 10; // Примерная стоимость по размеру жесткого диска

            sum += cost;
            MessageBox.Show($"Примерная стоимость компьютера: ${cost:F2}");
            textBox30.Text = $"Примерная стоимость компьютера: ${cost:F2}";

            double totalCost = sum; // numberOfComputers - переменная, содержащая количество компьютеров в лаборатории
            MessageBox.Show($"Примерная стоимость всей лаборатории: ${totalCost:F2}");
            textBox30.Text = $"Примерная стоимость всей лаборатории: ${totalCost:F2}";
        }

        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            numericUpDown1.Value = numericUpDown1.Minimum;
            textBox8.Clear();
            numericUpDown2.Value = numericUpDown2.Minimum;
            numericUpDown3.Value = numericUpDown3.Minimum;
            numericUpDown4.Value = numericUpDown4.Minimum;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;
            numericUpDown5.Value = numericUpDown5.Minimum;
            textBox20.Clear();
            numericUpDown6.Value = numericUpDown6.Minimum;
            numericUpDown7.Value = numericUpDown7.Minimum;
            numericUpDown9.Value = numericUpDown9.Minimum;
            textBox31.Clear();
            numericUpDown8.Value = numericUpDown8.Minimum;
            textBox28.Clear();
            dateTimePicker2.Value = DateTime.Now;
            checkBox1.Checked = false;

            textBox30.Clear(); 
        }

        private bool CheckValue()
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Пожалуйста, выберите тип компьютера");
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Пожалуйста, выберите производителя процессора");
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox3.Text))
            {
                MessageBox.Show("Пожалуйста, выберите разрядность архитектуры");
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox4.Text))
            {
                MessageBox.Show("Пожалуйста, выберите размер кэша");
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox5.Text))
            {
                MessageBox.Show("Пожалуйста, выберите производителя видеокарты");
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox5.Text))
            {
                MessageBox.Show("Пожалуйста, выберите производителя видеокарты");
                return false;
            }

            if(numericUpDown2.Value <= 0)
            {
                MessageBox.Show("Количество ядер процессора должно быть больше 0");
                return false;
            }

            if (numericUpDown3.Value < 1 && numericUpDown3.Value > 4)
            {
                MessageBox.Show("Частота у процессора должна быть не меньше 1 и не больше 4");
                return false;
            }

            if (numericUpDown3.Value < 1 && numericUpDown3.Value > 4)
            {
                MessageBox.Show("Частота у процессора должна быть не меньше 1 и не больше 4");
                return false;
            }

            if (numericUpDown4.Value < 1 && numericUpDown4.Value > 4)
            {
                MessageBox.Show("Максимальная частота у процессора должна быть не меньше 1 и не больше 4");
                return false;
            }

            if (numericUpDown4.Value < numericUpDown3.Value)
            {
                MessageBox.Show("Максимальная частота у процессора не может быть меньше обычной частоты");
                return false;
            }

            if (numericUpDown6.Value < 1 && numericUpDown6.Value > 4)
            {
                MessageBox.Show("Частота у видеокарты должна быть не меньше 1 и не больше 4");
                return false;
            }

            if (numericUpDown8.Value < 4 && numericUpDown8.Value > 16)
            {
                MessageBox.Show("Память у видеокарты должна быть не меньше 4 и не больше 16");
                return false;
            }

            if (numericUpDown7.Value < 30 && numericUpDown7.Value > 99999)
            {
                MessageBox.Show("Размер диска должен быть не меньше 30 и не больше 99999");
                return false;
            }

            if(dateTimePicker2.Value > DateTime.Now)
            {
                MessageBox.Show("Время не может быть в будущем");
                return false;
            }

            if(!checkBox1.Checked)
            {
                MessageBox.Show("Вы не согласились с политикой компании");
                return false;
            }
           return true;
        }
    }
}
