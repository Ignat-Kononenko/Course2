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
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using static WindowsFormsApp1.Form1;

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
        private static List<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);

            return results;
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

            JArray allData;
            if (File.Exists("data.json"))
            {
                var existingData = File.ReadAllText("data.json");
                allData = existingData.Trim().StartsWith("[") ? JArray.Parse(existingData) : new JArray();
            }
            else
            {
                allData = new JArray();
            }
            allData.Add(data);

           
            File.WriteAllText("data.json", allData.ToString());

          /*  File.WriteAllText("data.json", data.ToString());*/
            MessageBox.Show("Данные успешно сохранены");
            ClearFields();
            textBox30.Text = "Данные успешно сохранены";
            UpdateStatus("Данные сохранены");

        }
        
        public int recordIndex = 0;
        private void LoadData()
        {
            try
            {
                if (!File.Exists("data.json"))
                {
                    MessageBox.Show("Файл данных отсутствует");
                    textBox30.Text = "Файл данных отсутствует";
                    return;
                }
                var allData = JArray.Parse(File.ReadAllText("data.json"));
                if (allData.Count == 0)
                {
                    MessageBox.Show("В файле data.json нет данных.");
                    textBox30.Text = "В файле data.json нет данных.";
                    return;
                }

               
                if (recordIndex < 0 || recordIndex >= allData.Count)
                {
                    MessageBox.Show("Неверный индекс записи");
                    return;
                }
             
                var data = (JObject)allData[recordIndex];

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
                UpdateStatus("Данные загружены");

            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Файл не найден");
                textBox30.Text = "Файл не найден";
                UpdateStatus("Ошибка загрузки данных");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var computer = new Computer
            {
                ComputerType = comboBox1.Text,
                PurchaseDate = dateTimePicker2.Value
            };

            if (!ValidateComputerData(computer))
            {
                return;
            }

            SaveData();
        }

        private bool ValidateComputerData(Computer computer)
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(computer, null, null);

            if (!Validator.TryValidateObject(computer, context, validationResults, true))
            {
                foreach (var error in validationResults)
                {
                    MessageBox.Show(error.ErrorMessage, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return false;
            }

            return true;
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

        private void button4_Click(object sender, EventArgs e)
        {
            if (!File.Exists("data.json"))
            {
                MessageBox.Show("Файл данных отсутствует.");
                return;
            }

            try
            {
              
                var allData = JArray.Parse(File.ReadAllText("data.json"));

              
                ResultsForm resultsForm = new ResultsForm(allData);
                resultsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
       
            if (!File.Exists("data.json"))
            {
                MessageBox.Show("Файл данных отсутствует.");
                return;
            }

            string jsonContent = File.ReadAllText("data.json");
            JArray allData = JArray.Parse(jsonContent);

            SortForm sortForm = new SortForm(allData);
            sortForm.ShowDialog();
        }
       

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Сохранить можно только, когда отсортируете или введете значения");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Версия 1.0, Кононенко И.П.");
        }

        public class ComputerInput
        {
            [Required(ErrorMessage = "Пожалуйста, выберите тип компьютера.")]
            public string ComputerType { get; set; }

            [Required(ErrorMessage = "Пожалуйста, выберите производителя процессора.")]
            public string ProcessorManufacturer { get; set; }

            [Required(ErrorMessage = "Пожалуйста, выберите разрядность архитектуры.")]
            public string Architecture { get; set; }

            [Required(ErrorMessage = "Пожалуйста, выберите размер кэша.")]
            public string CacheSize { get; set; }

            [Required(ErrorMessage = "Пожалуйста, выберите производителя видеокарты.")]
            public string GraphicsCardManufacturer { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "Количество ядер процессора должно быть больше 0.")]
            public int CoreCount { get; set; }

            [Range(1, 4, ErrorMessage = "Частота у процессора должна быть в диапазоне от 1 до 4.")]
            public decimal ProcessorFrequency { get; set; }

            [Range(1, 4, ErrorMessage = "Максимальная частота у процессора должна быть в диапазоне от 1 до 4.")]
            public decimal MaxProcessorFrequency { get; set; }

            [Range(1, 4, ErrorMessage = "Частота у видеокарты должна быть в диапазоне от 1 до 4.")]
            public decimal GraphicsCardFrequency { get; set; }

            [Range(4, 16, ErrorMessage = "Память видеокарты должна быть в диапазоне от 4 до 16.")]
            public int GraphicsMemory { get; set; }

            [Range(30, 99999, ErrorMessage = "Размер диска должен быть в диапазоне от 30 до 99999.")]
            public int DiskSize { get; set; }

            [Required(ErrorMessage = "Дата не может быть пустой.")]
            [DataType(DataType.Date, ErrorMessage = "Неверный формат даты.")]
            [CustomValidation(typeof(ComputerInput), nameof(ValidateDate))]
            public DateTime PurchaseDate { get; set; }

            public bool AgreedWithPolicy { get; set; }

            public static ValidationResult ValidateDate(DateTime date, ValidationContext context)
            {
                if (date > DateTime.Now)
                {
                    return new ValidationResult("Дата не может быть в будущем.");
                }
                return ValidationResult.Success;
            }
        }

        public class RecentDateAttribute : ValidationAttribute
        {
            private readonly int _maxYearsAgo;

            public RecentDateAttribute(int maxYearsAgo)
            {
                _maxYearsAgo = maxYearsAgo;
            }

            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                if (value == null)
                {
                    return new ValidationResult("Дата не может быть пустой.");
                }

                if (value is DateTime dateValue)
                {
                    var today = DateTime.Now;
                    var minDate = today.AddYears(-_maxYearsAgo);

                    if (dateValue > today)
                    {
                        return new ValidationResult("Дата не может быть в будущем.");
                    }

                    if (dateValue < minDate)
                    {
                        return new ValidationResult($"Дата должна быть не ранее, чем {_maxYearsAgo} лет назад.");
                    }

                    return ValidationResult.Success;
                }

                return new ValidationResult("Некорректный формат даты.");
            }
        }

        public class Computer
        {
            [Required(ErrorMessage = "Дата приобретения обязательна.")]
            [RecentDate(10, ErrorMessage = "Дата приобретения должна быть в пределах последних 10 лет.")]
            public DateTime PurchaseDate { get; set; }

            [Required(ErrorMessage = "Тип компьютера обязателен.")]
            public string ComputerType { get; set; }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            bool isVisible = checkBox2.Checked;

            
            foreach (Control control in this.Controls)
            {
               
                if (control is Button &&
                    (control == button8 || control == button9 || control == button10 ||
                     control == button11 || control == button12 || control == button13))
                {
                    control.Visible = isVisible;
                }
                
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (!File.Exists("data.json"))
            {
                MessageBox.Show("Файл данных отсутствует.");
                return;
            }

            try
            {
                
                var allData = JArray.Parse(File.ReadAllText("data.json"));

                
                ResultsForm resultsForm = new ResultsForm(allData);
                resultsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!File.Exists("data.json"))
            {
                MessageBox.Show("Файл данных отсутствует.");
                return;
            }

            string jsonContent = File.ReadAllText("data.json");
            JArray allData = JArray.Parse(jsonContent);
        
            SortForm sortForm = new SortForm(allData);
            sortForm.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            DeleteCurrentRecord();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            recordIndex++;

            if (!File.Exists("data.json"))
            {
                MessageBox.Show("Файл данных отсутствует");
                return;
            }

            var allData = JArray.Parse(File.ReadAllText("data.json"));

            if (recordIndex >= allData.Count)
            {
                MessageBox.Show("Это последняя запись.");
                recordIndex = allData.Count - 1; 
                return;
            }

            LoadData();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            recordIndex--;

            if (recordIndex < 0)
            {
                MessageBox.Show("Это первая запись.");
                recordIndex = 0; 
                return;
            }

            LoadData();
        }

        private void DeleteCurrentRecord()
        {
            try
            {
                if (!File.Exists("data.json"))
                {
                    MessageBox.Show("Файл данных отсутствует.");
                    textBox30.Text = "Файл данных отсутствует.";
                    return;
                }

                
                var allData = JArray.Parse(File.ReadAllText("data.json"));

                if (allData.Count == 0)
                {
                    MessageBox.Show("Нет данных для удаления.");
                    textBox30.Text = "Нет данных для удаления.";
                    return;
                }

                
                if (recordIndex < 0 || recordIndex >= allData.Count)
                {
                    MessageBox.Show("Неверный индекс записи.");
                    textBox30.Text = "Неверный индекс записи.";
                    return;
                }

               
                allData.RemoveAt(recordIndex);

                File.WriteAllText("data.json", allData.ToString(Newtonsoft.Json.Formatting.Indented));

                MessageBox.Show($"Запись на позиции {recordIndex + 1} успешно удалена.");
                textBox30.Text = $"Запись на позиции {recordIndex + 1} успешно удалена.";


                if (allData.Count == 0)
                {
                    recordIndex = 0; 
                    ClearFields(); 
                }
                else if (recordIndex >= allData.Count)
                {
                    recordIndex = allData.Count - 1;
                }

                LoadData();
                UpdateStatus("Запись удалена");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                textBox30.Text = $"Ошибка при удалении: {ex.Message}";
                UpdateStatus("Ошибка удаления записи");
            }
        }
        private void UpdateStatus(string actionMessage)
        {
         
            int objectCount = 0;

            if (File.Exists("data.json"))
            {
                var allData = JArray.Parse(File.ReadAllText("data.json"));
                objectCount = allData.Count;
            }

          
            string statusMessage = $"Объектов: {objectCount} | Действие: {actionMessage} | Дата и время: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

           
            textBox32.AppendText(statusMessage + Environment.NewLine);
        }

        private void textBox32_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            checkBox2.Visible = checkBox3.Checked;
            bool isVisible = checkBox3.Checked;
            if (!checkBox2.Visible)
            {
                foreach (Control control in this.Controls)
                {

                    if (control is Button &&
                        (control == button8 || control == button9 || control == button10 ||
                         control == button11 || control == button12 || control == button13))
                    {
                        control.Visible = isVisible;
                    }

                }
            }
            else if(checkBox2.Visible && checkBox2.Checked)
            {
                checkBox2_CheckedChanged(checkBox2, EventArgs.Empty);
            }
        }
    }
    

}
