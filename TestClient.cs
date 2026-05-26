using System.ComponentModel;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace TestClient {
    public partial class TestClient : Form {
        public string BaseUrl = "";
        private static readonly HttpClient HttpClient = new() {
            Timeout = TimeSpan.FromMilliseconds(600000)
        };

        private static readonly JsonSerializerOptions JsonIndented = new() { WriteIndented = true };

        private static readonly string ConfigFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            @"Rototype\Rototype.KioskService\Service.json");

        private class ServiceConfigT {
            public string Device_IPAddress { get; set; } = "10.1.1.26";
            public string ServiceUrl { get; set; } = "http://localhost:80/Rototype.KioskService";
            public int Device_ConnectPort { get; set; } = 3001;
            public int Device_ScanPort { get; set; } = 3000;
            public string Device_ScanHome { get; set; } = "0.0.0.0";
        }

        private void ApplyServiceUrl(string serviceUrl) {
            try {
                var uri = new Uri(serviceUrl);
                BaseUrl = $"{uri.Scheme}://{uri.Host}:{uri.Port}{uri.AbsolutePath.TrimEnd('/')}";
            }
            catch { }
        }

        private void LoadConfig() {
            try {
                if (!File.Exists(ConfigFile))
                    return;
                var cfg = JsonSerializer.Deserialize<ServiceConfigT>(File.ReadAllText(ConfigFile)) ?? new ServiceConfigT();
                tbServiceUrl.Text = cfg.ServiceUrl;
                tbDevice_IPAddress.Text = cfg.Device_IPAddress;
                tbDevice_ConnectPort.Text = cfg.Device_ConnectPort.ToString();
                tbDevice_ScanPort.Text = cfg.Device_ScanPort.ToString();
                tbDevice_ScanHome.Text = cfg.Device_ScanHome;
                ApplyServiceUrl(cfg.ServiceUrl);
            }
            catch { }
        }

        private void SaveConfig() {
            try {
                var cfg = new ServiceConfigT {
                    ServiceUrl = tbServiceUrl.Text,
                    Device_IPAddress = tbDevice_IPAddress.Text,
                    Device_ConnectPort = int.TryParse(tbDevice_ConnectPort.Text, out int cp) ? cp : 3001,
                    Device_ScanPort = int.TryParse(tbDevice_ScanPort.Text, out int sp) ? sp : 3000,
                    Device_ScanHome = tbDevice_ScanHome.Text,
                };
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigFile)!);
                File.WriteAllText(ConfigFile, JsonSerializer.Serialize(cfg, JsonIndented));
                ApplyServiceUrl(cfg.ServiceUrl);
            }
            catch { }
        }

        private void TestClient_Load(object sender, EventArgs e) {
            LoadConfig();
        }

        private void buttonLoadConfig_Click(object sender, EventArgs e) {
            LoadConfig();
        }

        private void buttonSaveConfig_Click(object sender, EventArgs e) {
            SaveConfig();
        }

        public TestClient() {
            InitializeComponent();
            textBox4.TextChanged += TextBox4_TextChanged;
            TextBox4_TextChanged(textBox4, EventArgs.Empty);
        }

        private bool _formattingTextBox4 = false;
        private void TextBox4_TextChanged(object? sender, EventArgs e) {
            if (_formattingTextBox4) return;
            string formatted = TryPrettyJson(textBox4.Text);
            if (formatted == textBox4.Text) return;
            _formattingTextBox4 = true;
            try {
                int sel = textBox4.SelectionStart;
                textBox4.Text = formatted;
                textBox4.SelectionStart = Math.Min(sel, textBox4.Text.Length);
            }
            finally {
                _formattingTextBox4 = false;
            }
        }

        private static string TryPrettyJson(string body) {
            if (string.IsNullOrWhiteSpace(body)) return body;
            try {
                using JsonDocument doc = JsonDocument.Parse(body);
                return JsonSerializer.Serialize(doc.RootElement, JsonIndented);
            }
            catch {
                return body;
            }
        }

        private class PayloadT {
            public string uri = "";
            public string filename = "";
            public string jsonpostdata = "";
        }

        private void button1_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgGET = new();
            bgGET.DoWork += BgGET_DoWork;
            bgGET.RunWorkerCompleted += BgGET_RunWorkerCompleted;
            PayloadT payload = new() {
                uri = $"{BaseUrl}/status"
            };
            bgGET.RunWorkerAsync(payload);
        }

        private void button2_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgPOST = new();
            bgPOST.DoWork += BgPOST_DoWork;
            bgPOST.RunWorkerCompleted += BgPOST_RunWorkerCompleted;
            PayloadT payload = new() {
                uri = $"{BaseUrl}/restart",
                jsonpostdata = ""
            };
            bgPOST.RunWorkerAsync(payload);
        }

        private void button3_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgPUT = new();
            bgPUT.DoWork += BgPUT_DoWork;
            bgPUT.RunWorkerCompleted += BgPUT_RunWorkerCompleted;
            PayloadT payload = new();
            string fn = Path.GetFileName(textBox2.Text);
            payload.uri = $"{BaseUrl}/firmware/{fn}";
            payload.filename = textBox2.Text;
            bgPUT.RunWorkerAsync(payload);
        }

        private void button8_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgPUT = new();
            bgPUT.DoWork += BgPUT_DoWork;
            bgPUT.RunWorkerCompleted += BgPUT_RunWorkerCompleted;
            PayloadT payload = new();
            string fn = Path.GetFileName(textBox3.Text);
            payload.uri = $"{BaseUrl}/template/{fn}";
            payload.filename = textBox3.Text;
            bgPUT.RunWorkerAsync(payload);
        }

        private void button5_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgGET = new();
            bgGET.DoWork += BgGET_DoWork;
            bgGET.RunWorkerCompleted += BgGET_RunWorkerCompleted;
            PayloadT payload = new() {
                uri = $"{BaseUrl}/confirmTaken?waitFor={numericUpDown1.Value}"
            };
            bgGET.RunWorkerAsync(payload);
        }

        private void button6_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgGET = new();
            bgGET.DoWork += BgGET_DoWork;
            bgGET.RunWorkerCompleted += BgGET_RunWorkerCompleted;
            PayloadT payload = new() {
                uri = $"{BaseUrl}/trace.zip"
            };
            bgGET.RunWorkerAsync(payload);
        }

        private void button10_Click(object sender, EventArgs e) {
            OpenFileDialog ofd = new() { 
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                InitialDirectory = Path.Combine(AppContext.BaseDirectory, "resources")
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            string text = File.ReadAllText(ofd.FileName);
            try {
                JsonDocument.Parse(text);
            }
            catch (JsonException ex) {
                MessageBox.Show($"Invalid JSON at line {ex.LineNumber}, col {ex.BytePositionInLine}:\n{ex.Message}",
                    "JSON error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            textBox4.Text = text;
        }

        private void button9_Click(object sender, EventArgs e) {
            textBox1.Text = "";
            BackgroundWorker bgPOST = new();
            bgPOST.DoWork += BgPOST_DoWork;
            bgPOST.RunWorkerCompleted += BgPOST_RunWorkerCompleted;
            PayloadT payload = new() {
                uri = $"{BaseUrl}/print",
                jsonpostdata = textBox4.Text
            };
            bgPOST.RunWorkerAsync(payload);
        }

        private void BgGET_DoWork(object? sender, DoWorkEventArgs e) {
            string Result = GET((PayloadT)e.Argument!);
            e.Result = Result;
        }

        private void BgGET_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e) {
            textBox1.Text = (string)e.Result!;
        }


        string GET(PayloadT payload) {
            try {
                string request = $"GET {payload.uri}\r\n\r\n";
                using HttpResponseMessage response = HttpClient.GetAsync(payload.uri).GetAwaiter().GetResult();
                string headers = FormatHeaders(response);
                if (IsZipResponse(response)) {
                    string fn = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        Path.GetFileName(new Uri(payload.uri).AbsolutePath));
                    using (Stream responseStream = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    using (FileStream fs = new(fn, FileMode.Create)) {
                        responseStream.CopyTo(fs);
                    }
                    return request + headers + "\r\nSaved file:" + fn + "\r\n";
                }

                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return request + headers + FormatJsonBody(body);
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }

        private void BgPOST_DoWork(object? sender, DoWorkEventArgs e) {
            string Result = POST((PayloadT)e.Argument!);
            e.Result = Result;
        }

        private void BgPOST_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e) {
            textBox1.Text = (string)e.Result!;
        }

        string POST(PayloadT payload) {
            try {
                string request = $"POST {payload.uri}\r\n{payload.jsonpostdata}\r\n\r\n";
                using StringContent content = new(payload.jsonpostdata, Encoding.UTF8, "application/json");
                using HttpResponseMessage response = HttpClient.PostAsync(payload.uri, content).GetAwaiter().GetResult();
                string headers = FormatHeaders(response);
                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return request + headers + FormatJsonBody(body);
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }

        private void BgPUT_DoWork(object? sender, DoWorkEventArgs e) {
            string Result = PUT((PayloadT)e.Argument!);
            e.Result = Result;
        }

        private void BgPUT_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e) {
            textBox1.Text = (string)e.Result!;
        }

        string PUT(PayloadT payload) {
            try {
                string request = $"PUT {payload.uri}\r\n(file: {payload.filename})\r\n\r\n";
                using FileStream fs = new(payload.filename, FileMode.Open, FileAccess.Read);
                using StreamContent content = new(fs);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
                using HttpResponseMessage response = HttpClient.PutAsync(payload.uri, content).GetAwaiter().GetResult();
                string headers = FormatHeaders(response);
                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return request + headers + FormatJsonBody(body);
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }

        private static string FormatHeaders(HttpResponseMessage response) {
            string headers = "HTTP " + (int)response.StatusCode + " " + response.ReasonPhrase + "\r\n";
            foreach (KeyValuePair<string, IEnumerable<string>> header in response.Headers)
                foreach (string value in header.Value)
                    headers += header.Key + ":" + value + "\r\n";
            foreach (KeyValuePair<string, IEnumerable<string>> header in response.Content.Headers)
                foreach (string value in header.Value)
                    headers += header.Key + ":" + value + "\r\n";
            return headers;
        }

        private static bool IsZipResponse(HttpResponseMessage response) {
            return response.Content.Headers.ContentType != null
                && response.Content.Headers.ContentType.MediaType == "application/zip";
        }

        private static string FormatJsonBody(string body) {
            return TryPrettyJson(body);
        }

        private void button4_Click(object sender, EventArgs e) {
            OpenFileDialog ofd = new() {
                Filter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*",
                InitialDirectory = Path.Combine(AppContext.BaseDirectory, "resources")
            };
            if (ofd.ShowDialog() == DialogResult.OK) {
                textBox2.Text = ofd.FileName;
            }
        }

        private void button7_Click(object sender, EventArgs e) {
            OpenFileDialog ofd = new() {
                Filter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*",
                InitialDirectory = Path.Combine(AppContext.BaseDirectory, "resources")
            };
            if (ofd.ShowDialog() == DialogResult.OK) {
                textBox3.Text = ofd.FileName;
            }
        }

    }
}
