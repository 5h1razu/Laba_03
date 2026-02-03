using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Laba_03
{
    public partial class Form1 : Form
    {
        private RestClient client;
        private string apiKey = "";
        private string accessKey = "";
        private string secretKey = "";

        public Form1()
        {
            InitializeComponent();
            InitializeNessusClient();
        }

        private void InitializeNessusClient()
        {
            string nessusUrl = "";
            client = new RestClient(nessusUrl);
            client.AddDefaultHeader("Accept", "application/json");
        }

        private async void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtApiKey.Text))
            {
                MessageBox.Show("Введите API ключ");
                return;
            }

            apiKey = txtApiKey.Text;
            var request = new RestRequest("/session", Method.Post);
            request.AddHeader("X-ApiKeys", $"accessKey={accessKey}; secretKey={secretKey}");

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    txtLog.AppendText("Подключение к Nessus успешно\n");
                    var json = JObject.Parse(response.Content);
                    var token = json["token"]?.ToString();
                    if (!string.IsNullOrEmpty(token))
                    {
                        client.AddDefaultHeader("X-Cookie", $"token={token}");
                    }
                }
                else
                {
                    txtLog.AppendText($"Ошибка подключения: {response.StatusCode}\n");
                }
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"Исключение: {ex.Message}\n");
            }
        }

        private async void btnStartScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTarget.Text))
            {
                MessageBox.Show("Введите целевой IP или хост");
                return;
            }

            var request = new RestRequest("/scans", Method.Post);
            var scanConfig = new
            {
                uuid = "731a8e52-3ea6-a291-ec0a-d2ff0619c19d",
                settings = new
                {
                    name = $"Scan_{DateTime.Now:yyyyMMdd_HHmmss}",
                    text_targets = txtTarget.Text,
                    enabled = true
                }
            };

            request.AddJsonBody(scanConfig);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    txtLog.AppendText($"Сканирование запущено: {txtTarget.Text}\n");
                    var json = JObject.Parse(response.Content);
                    var scanId = json["scan"]?["id"]?.ToString();
                    if (!string.IsNullOrEmpty(scanId))
                    {
                        txtScanId.Text = scanId;
                    }
                }
                else
                {
                    txtLog.AppendText($"Ошибка запуска сканирования: {response.StatusCode}\n");
                }
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"Исключение: {ex.Message}\n");
            }
        }

        private async void btnGetStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtScanId.Text))
            {
                MessageBox.Show("Нет ID сканирования");
                return;
            }

            var request = new RestRequest($"/scans/{txtScanId.Text}", Method.Get);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    var json = JObject.Parse(response.Content);
                    var status = json["info"]?["status"]?.ToString();
                    var name = json["info"]?["name"]?.ToString();
                    txtLog.AppendText($"Сканирование '{name}': {status}\n");
                }
                else
                {
                    txtLog.AppendText($"Ошибка получения статуса: {response.StatusCode}\n");
                }
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"Исключение: {ex.Message}\n");
            }
        }

        private async void btnGetResults_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtScanId.Text))
            {
                MessageBox.Show("Нет ID сканирования");
                return;
            }

            var request = new RestRequest($"/scans/{txtScanId.Text}", Method.Get);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    var json = JObject.Parse(response.Content);
                    var vulnerabilities = json["vulnerabilities"] as JArray;

                    if (vulnerabilities != null && vulnerabilities.Count > 0)
                    {
                        txtLog.AppendText($"Найдено уязвимостей: {vulnerabilities.Count}\n");

                        foreach (var vuln in vulnerabilities)
                        {
                            var name = vuln["plugin_name"]?.ToString();
                            var severity = vuln["severity"]?.ToString();
                            txtLog.AppendText($"- {name} (Уровень: {severity})\n");
                        }
                    }
                    else
                    {
                        txtLog.AppendText("Уязвимости не найдены\n");
                    }
                }
                else
                {
                    txtLog.AppendText($"Ошибка получения результатов: {response.StatusCode}\n");
                }
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"Исключение: {ex.Message}\n");
            }
        }
    }
}