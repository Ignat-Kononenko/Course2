using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class ResultsForm : Form
    {
        private JArray allData; // Все данные из JSON

        public ResultsForm(JArray data)
        {
            InitializeComponent();
            allData = data;

            // Настраиваем ComboBox для выбора поля
            comboBox1.Items.AddRange(new string[]
            {
            "ComputerType",
            "Processor.Model",
            "GraphicsCard.Model",
            "RAM.Type"
            });
            comboBox1.SelectedIndex = 0; // Устанавливаем первое значение по умолчанию
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Получаем введенные данные
            string regexPattern = textBox1.Text;
            string searchField = comboBox1.SelectedItem?.ToString();

            // Проверяем ввод пользователя
            if (string.IsNullOrEmpty(regexPattern))
            {
                MessageBox.Show("Введите регулярное выражение.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(searchField))
            {
                MessageBox.Show("Выберите поле для поиска.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Выполняем поиск
            PerformSearch(regexPattern, searchField);
        }

        private void PerformSearch(string regexPattern, string searchField)
        {
            listBox1.Items.Clear(); // Очищаем предыдущие результаты

            try
            {
                Regex regex = new Regex(regexPattern);
                var results = new List<JObject>();

                foreach (var item in allData)
                {
                    var obj = (JObject)item;

                    switch (searchField)
                    {
                        case "ComputerType":
                            if (regex.IsMatch(obj["ComputerType"].ToString()))
                                results.Add(obj);
                            break;

                        case "Processor.Model":
                            if (regex.IsMatch(obj["Processor"]["Model"].ToString()))
                                results.Add(obj);
                            break;

                        case "GraphicsCard.Model":
                            if (regex.IsMatch(obj["GraphicsCard"]["Model"].ToString()))
                                results.Add(obj);
                            break;

                        case "RAM.Type":
                            if (regex.IsMatch(obj["RAM"]["Type"].ToString()))
                                results.Add(obj);
                            break;

                        default:
                            MessageBox.Show("Поле для поиска не поддерживается.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                    }
                }

                SaveResultsToJsonFile(results);
                // Если ничего не найдено
                if (results.Count == 0)
                {
                    MessageBox.Show("По вашему запросу ничего не найдено.", "Результаты поиска");
                    return;
                }

                // Отображаем результаты
                foreach (var result in results)
                {
                    string computerType = result["ComputerType"].ToString();
                    string processorModel = result["Processor"].ToString();
                    string processorMod = result["Processor"]["Model"].ToString();
                    string graphicsCard = result["GraphicsCard"].ToString();
                    string graphicsCardFrom = result["GraphicsCard"]["Manufactures"].ToString();
                    string ram = result["RAM"].ToString();
                    string ramType = result["RAM"]["Type"].ToString();
                    string hardDrive = result["HardDrive"].ToString();
                    string hardDriveType = result["HardDrive"]["Type"].ToString();
                    string purchaseDate = result["PurchaseDate"].ToString();
                    /*string processorManufacture = result["Processor"]*/
                    listBox1.Items.Add($"Тип: {computerType}, Процессор: {processorMod}, Видеокарта(производитель): {graphicsCardFrom}, ОЗУ(тип): {ramType}, Жесткий диск(тип): {hardDriveType}, Дата приобретения: {purchaseDate}");
                    textBox2.AppendText($"Тип: {computerType}, Процессор: {processorModel}, Видеокарта: {graphicsCard}, ОЗУ: {ram}, Жесткий диск: {hardDrive}, Дата приобретения: {purchaseDate}{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    private void ResultsForm_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Сохранено");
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
                string filePath = "Results.json";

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

   
    }
}
