using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class SortForm : Form
    {
        private JArray allData; // Данные из JSON

        public SortForm(JArray data)
        {
            InitializeComponent();
            allData = data;

            // Настраиваем ComboBox для выбора критериев сортировки
            comboBox1.Items.AddRange(new string[] { "ComputerType", "Processor.Model", "RAM.Type", "PurchaseDate" });
            comboBox2.Items.AddRange(new string[] { "ComputerType", "Processor.Model", "RAM.Type", "PurchaseDate" });

            // Устанавливаем значения по умолчанию
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {       
            string sortField1 = comboBox1.SelectedItem?.ToString();
            string sortField2 = comboBox2.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(sortField1))
            {
                MessageBox.Show("Выберите первый критерий сортировки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
         
            PerformSort(sortField1, sortField2);
        }

        private List<JObject> PerformSort(string sortField1, string sortField2)
        {
            try
            {
                
                var sortedData = allData.Cast<JObject>().ToList();

                
                sortedData = sortedData
                    .OrderBy(item => item.SelectToken(sortField1)?.ToString())
                    .ThenBy(item => !string.IsNullOrEmpty(sortField2) ? item.SelectToken(sortField2)?.ToString() : null)
                    .ToList();

                listBox1.Items.Clear();
                textBox2.Clear();

                foreach (var item in sortedData)
                {
                    string computerType = item["ComputerType"].ToString();
                    string processorModel = item["Processor"].ToString();
                    string processorMod = item["Processor"]["Model"].ToString();
                    string graphicsCard = item["GraphicsCard"].ToString();
                    string graphicsCardFrom = item["GraphicsCard"]["Manufactures"].ToString();
                    string ram = item["RAM"].ToString();
                    string ramType = item["RAM"]["Type"].ToString();
                    string hardDrive = item["HardDrive"].ToString();
                    string hardDriveType = item["HardDrive"]["Type"].ToString();
                    string purchaseDate = item["PurchaseDate"].ToString();

                    
                    listBox1.Items.Add($"Тип: {computerType}, Процессор: {processorMod}, Видеокарта(производитель): {graphicsCardFrom}, ОЗУ(тип): {ramType}, Жесткий диск(тип): {hardDriveType}, Дата приобретения: {purchaseDate}");
                    textBox2.AppendText($"Тип: {computerType}, Процессор: {processorModel}, Видеокарта: {graphicsCard}, ОЗУ: {ram}, Жесткий диск: {hardDrive}, Дата приобретения: {purchaseDate}{Environment.NewLine}");
                }
                return sortedData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сортировке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void SaveResultsToJsonFile(List<JObject> results)
        {        
            if (results == null || results.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string filePath = "sortedResults.json";
                
                File.WriteAllText(filePath, string.Empty);

                string jsonOutput = JArray.FromObject(results).ToString();

                 
                File.WriteAllText(filePath, jsonOutput);

                MessageBox.Show($"Результаты успешно сохранены в файл: {filePath}", "Сохранение выполнено");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла JSON: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
           
            var results = allData.Cast<JObject>().ToList();
      
            SaveResultsToJsonFile(results);
        }
        private void SortForm_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
