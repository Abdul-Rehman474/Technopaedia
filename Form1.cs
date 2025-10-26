using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; 
using System.Net.Http;
using Technology_Encyclopedia;



namespace Technology_Encyclopedia
{
    public partial class Form1 : Form
    {
        private List<string> recommendations = new List<string>();
        private string connectionString = "Data Source=DESKTOP-PAJM8LL\\SQLEXPRESS;Initial Catalog=TechnopaediaDB;Integrated Security=True"; // Add your real connection string here


        private List<string> all_factors = new List<string>
        {
            // Software
            "Windows", "Windows XP", "Windows 7", "Windows 10", "Windows 11", "Linux", "Ubuntu", "Fedora",
            "Debian", "Red Hat", "macOS", "Android", "iOS", "Chrome OS", "Unix", "C", "C++", "C#", "Java",
            "Python", "JavaScript", "PHP", "Ruby", "Swift", "Kotlin", "R", "MATLAB", "Go", "Rust",
            "Software Development Life Cycle", "SDLC", "Agile Methodology", "Waterfall Model", "DevOps",
            "Version control", "Git", "SVN", "Integrated Development Environments", "IDEs", "Visual Studio",
            "Eclipse", "IntelliJ IDEA", "HTML", "CSS", "Node.js", "React", "Angular", "Vue", "Django",
            "Flask", "Laravel", "Web browsers", "Chrome", "Firefox", "Safari", "Content Management Systems",
            "WordPress", "Joomla", "SQL", "MySQL", "PostgreSQL", "SQLite", "MS SQL Server", "NoSQL",
            "MongoDB", "Cassandra", "Redis", "Data Warehousing", "ER Diagrams", "Normalization",
            "Data visualization tools", "Tableau", "Power BI", "Machine Learning", "Scikit-learn",
            "TensorFlow", "PyTorch", "Natural Language Processing", "Computer Vision", "Neural Networks",
            "Deep Learning", "Software testing", "Debugging", "APIs", "Cloud platforms", "AWS", "Azure",
            "GCP", "Virtualization", "VMware", "VirtualBox",

            // Hardware
            "CPU", "Central Processing Unit", "RAM", "Random Access Memory", "ROM", "Read-Only Memory",
            "Motherboard", "Power Supply Unit", "PSU", "Hard Disk Drive", "HDD", "Solid-State Drive", "SSD",
            "Keyboard", "Mouse", "Touchscreen", "Microphone", "Scanner", "Joystick", "Monitor", "LCD",
            "LED", "OLED", "Printer", "Inkjet", "Laser", "Speaker", "Projector", "USB flash drive",
            "External hard drive", "Memory card", "Optical discs", "CD", "DVD", "Blu-ray", "Arduino",
            "Raspberry Pi", "Microcontrollers", "8051", "PIC", "AVR", "Sensors", "IR", "ultrasonic",
            "temperature", "Webcams", "External GPU", "Game controllers", "Graphics tablets",

            // Networking
            "LAN", "Local Area Network", "WAN", "Wide Area Network", "MAN", "Metropolitan Area Network",
            "PAN", "Personal Area Network", "WLAN", "Wireless LAN", "TCP/IP", "HTTP", "HTTPS", "FTP",
            "SFTP", "DNS", "DHCP", "IP addressing", "IPv4", "IPv6", "ICMP", "ARP", "Router", "Switch",
            "Hub", "Modem", "Access Point", "Repeater", "Network Interface Card", "NIC", "Ping",
            "Traceroute", "nslookup", "dig", "Wireshark", "netstat", "ipconfig", "ifconfig",
            "Client-Server model", "Peer-to-peer", "P2P", "Bandwidth", "latency", "Subnetting",
            "Network Address Translation", "NAT", "Virtual Private Network", "VPN",

            // Security
            "CIA Triad", "Confidentiality", "Integrity", "Availability", "Authentication", "Authorization",
            "Encryption", "AES", "RSA", "DES", "Hashing", "SHA", "MD5", "Viruses", "Worms", "Trojans",
            "Spyware", "Ransomware", "Rootkits", "Keyloggers", "Phishing", "SQL Injection",
            "Man-in-the-middle attack", "DDoS attack", "Cross-Site Scripting", "XSS", "Brute force attacks",
            "Antivirus software", "Firewalls", "Intrusion Detection Systems", "IDS", "Kali Linux",
            "penetration testing", "Nmap", "Metasploit", "Passwords", "Biometrics", "Multi-factor authentication",
            "MFA", "Role-based access control", "RBAC", "OAuth", "OpenID", "SSL", "TLS", "Secure Shell",
            "SSH", "Public Key Infrastructure", "PKI", "Cybersecurity", "Information Security", "Network Security"
        };

        private List<string> software = new List<string>
        {
            "Windows", "Windows XP", "Windows 7", "Windows 10", "Windows 11", "Linux", "Ubuntu", "Fedora",
            "Debian", "Red Hat", "macOS", "Android", "iOS", "Chrome OS", "Unix", "C", "C++", "C#", "Java",
            "Python", "JavaScript", "PHP", "Ruby", "Swift", "Kotlin", "R", "MATLAB", "Go", "Rust",
            "Software Development Life Cycle", "SDLC", "Agile Methodology", "Waterfall Model", "DevOps",
            "Version control", "Git", "SVN", "Integrated Development Environments", "IDEs", "Visual Studio",
            "Eclipse", "IntelliJ IDEA", "HTML", "CSS", "Node.js", "React", "Angular", "Vue", "Django",
            "Flask", "Laravel", "Web browsers", "Chrome", "Firefox", "Safari", "Content Management Systems",
            "WordPress", "Joomla", "SQL", "MySQL", "PostgreSQL", "SQLite", "MS SQL Server", "NoSQL",
            "MongoDB", "Cassandra", "Redis", "Data Warehousing", "ER Diagrams", "Normalization",
            "Data visualization tools", "Tableau", "Power BI", "Machine Learning", "Scikit-learn",
            "TensorFlow", "PyTorch", "Natural Language Processing", "Computer Vision", "Neural Networks",
            "Deep Learning", "Software testing", "Debugging", "APIs", "Cloud platforms", "AWS", "Azure",
            "GCP", "Virtualization", "VMware", "VirtualBox"
        };

        private List<string> hardware = new List<string>
        {
            "CPU", "Central Processing Unit", "RAM", "Random Access Memory", "ROM", "Read-Only Memory",
            "Motherboard", "Power Supply Unit", "PSU", "Hard Disk Drive", "HDD", "Solid-State Drive", "SSD",
            "Keyboard", "Mouse", "Touchscreen", "Microphone", "Scanner", "Joystick", "Monitor", "LCD",
            "LED", "OLED", "Printer", "Inkjet", "Laser", "Speaker", "Projector", "USB flash drive",
            "External hard drive", "Memory card", "Optical discs", "CD", "DVD", "Blu-ray", "Arduino",
            "Raspberry Pi", "Microcontrollers", "8051", "PIC", "AVR", "Sensors", "IR", "ultrasonic",
            "temperature", "Webcams", "External GPU", "Game controllers", "Graphics tablets"
        };

        private List<string> networking = new List<string>
        {
            "LAN", "Local Area Network", "WAN", "Wide Area Network", "MAN", "Metropolitan Area Network",
            "PAN", "Personal Area Network", "WLAN", "Wireless LAN", "TCP/IP", "HTTP", "HTTPS", "FTP",
            "SFTP", "DNS", "DHCP", "IP addressing", "IPv4", "IPv6", "ICMP", "ARP", "Router", "Switch",
            "Hub", "Modem", "Access Point", "Repeater", "Network Interface Card", "NIC", "Ping",
            "Traceroute", "nslookup", "dig", "Wireshark", "netstat", "ipconfig", "ifconfig",
            "Client-Server model", "Peer-to-peer", "P2P", "Bandwidth", "latency", "Subnetting",
            "Network Address Translation", "NAT", "Virtual Private Network", "VPN"
        };

        private List<string> security = new List<string>
        {
            "CIA Triad", "Confidentiality", "Integrity", "Availability", "Authentication", "Authorization",
            "Encryption", "AES", "RSA", "DES", "Hashing", "SHA", "MD5", "Viruses", "Worms", "Trojans",
            "Spyware", "Ransomware", "Rootkits", "Keyloggers", "Phishing", "SQL Injection",
            "Man-in-the-middle attack", "DDoS attack", "Cross-Site Scripting", "XSS", "Brute force attacks",
            "Antivirus software", "Firewalls", "Intrusion Detection Systems", "IDS", "Kali Linux",
            "penetration testing", "Nmap", "Metasploit", "Passwords", "Biometrics", "Multi-factor authentication",
            "MFA", "Role-based access control", "RBAC", "OAuth", "OpenID", "SSL", "TLS", "Secure Shell",
            "SSH", "Public Key Infrastructure", "PKI", "Cybersecurity", "Information Security", "Network Security"
        };

        public Form1()
        {
            InitializeComponent();
            LoadUserTheme();
            textBox1.Text = "Search"; 
            textBox1.ForeColor = Color.Gray; 

            textBox1.Enter += textBox1_Enter;
            textBox1.Leave += textBox1_Leave;
            textBox1.TextChanged += textBox1_TextChanged; 

            SetupDataGridView();

            // Initialize combo box with categories
            comboBox1.Items.AddRange(new object[] { "(All)", "Software", "Hardware", "Networking", "Security" });
            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

        }

   

        private void SetupDataGridView()
        {
            dataGridView1.Visible = false; 
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CellClick += dataGridView1_CellContentClick; 
        }
     

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Search")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
            ShowRecommendedSearches(); 
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Search";
                textBox1.ForeColor = Color.Gray;
            }
            dataGridView1.Visible = false;
        }




        private async void ShowRecommendedSearches()
        {
            string searchTerm = textBox1.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchTerm) || searchTerm == "search")
            {
                dataGridView1.Visible = false;
                return;
            }

            //string selectedCategory = comboBox1.SelectedItem.ToString();
            string selectedCategory = comboBox1.SelectedItem.ToString();
            List<string> searchSource;

            // Determine which list to search based on selected category
            switch (selectedCategory)
            {
                case "Software":
                    searchSource = software;
                    break;
                case "Hardware":
                    searchSource = hardware;
                    break;
                case "Networking":
                    searchSource = networking;
                    break;
                case "Security":
                    searchSource = security;
                    break;
                default: // "(All)"
                    searchSource = all_factors;
                    break;
            }

            // Perform local search first
            var localResults = searchSource
                .Where(item => item.ToLower().Contains(searchTerm))
                .ToList();

            if (localResults.Count > 0)
            {
                dataGridView1.DataSource = localResults.Select(r => new { Name = r }).ToList();
                dataGridView1.Visible = true;
                dataGridView1.BringToFront();
                return;
            }

            // If no local results, fall back to Wikipedia API with strict tech filtering
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string apiUrl = $"https://en.wikipedia.org/w/api.php?action=opensearch&search={Uri.EscapeDataString(searchTerm)}&limit=20&namespace=0&format=json";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

                        var allSuggestions = ((Newtonsoft.Json.Linq.JArray)result[1]).ToObject<List<string>>();

                        // Strictly filter Wikipedia results to only include tech terms
                        List<string> filteredSuggestions = selectedCategory == "(All)"
                            ? allSuggestions.Where(s => all_factors.Any(tech => s.ToLower().Contains(tech.ToLower()))).ToList()
                            : await FilterByCategory(allSuggestions, selectedCategory);

                        if (filteredSuggestions.Count > 0)
                        {
                            dataGridView1.DataSource = filteredSuggestions.Select(r => new { Name = r }).ToList();
                        }
                        else
                        {
                            dataGridView1.DataSource = new List<object> { new { Name = "No technology-related results found" } };
                        }

                        dataGridView1.Visible = true;
                        dataGridView1.BringToFront();
                    }
                }
            }
            catch (Exception ex)
            {
                dataGridView1.DataSource = new List<object> { new { Name = $"Error fetching suggestions: {ex.Message}" } };
                dataGridView1.Visible = true;
                dataGridView1.BringToFront();
            }

            //try
            //{
            //    // Fetch Wikipedia search suggestions
            //    using (HttpClient client = new HttpClient())
            //    {
            //        string apiUrl = $"https://en.wikipedia.org/w/api.php?action=opensearch&search={Uri.EscapeDataString(searchTerm)}&limit=20&namespace=0&format=json";
            //        HttpResponseMessage response = await client.GetAsync(apiUrl);

            //        if (response.IsSuccessStatusCode)
            //        {
            //            string json = await response.Content.ReadAsStringAsync();
            //            dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

            //            // Get all suggestions
            //            var allSuggestions = ((Newtonsoft.Json.Linq.JArray)result[1]).ToObject<List<string>>();

            //            // Filter based on category
            //            List<string> filteredSuggestions = selectedCategory == "(All)"
            //                ? allSuggestions
            //                : await FilterByCategory(allSuggestions, selectedCategory);

            //            if (filteredSuggestions.Count > 0)
            //            {
            //                dataGridView1.DataSource = filteredSuggestions.Select(r => new { Name = r }).ToList();
            //                dataGridView1.Visible = true;
            //                dataGridView1.BringToFront();
            //            }
            //            else
            //            {
            //                // Show helpful message based on whether we found any results at all
            //                string message = allSuggestions.Count > 0
            //                    ? $"No {selectedCategory} results found (showing all results)"
            //                    : "No results found";

            //                // Fall back to showing all results if no category matches found
            //                var displayResults = allSuggestions.Count > 0 ? allSuggestions : new List<string> { message };
            //                dataGridView1.DataSource = displayResults.Select(r => new { Name = r }).ToList();
            //                dataGridView1.Visible = true;
            //                dataGridView1.BringToFront();
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    dataGridView1.DataSource = new List<object> { new { Name = $"Error fetching suggestions: {ex.Message}" } };
            //    dataGridView1.Visible = true;
            //    dataGridView1.BringToFront();
            //}
        }
        //private async Task<List<string>> FilterByCategory(List<string> suggestions, string category){
        //    var filtered = new List<string>();
        //    var categoryKeywords = GetCategoryKeywords(category);

        //    using (HttpClient client = new HttpClient())
        //    {
        //        foreach (var suggestion in suggestions)
        //        {
        //            try
        //            {
        //                // First check if the title itself contains category keywords
        //                if (categoryKeywords.Any(kw => suggestion.ToLower().Contains(kw)))
        //                {
        //                    filtered.Add(suggestion);
        //                    continue;
        //                }

        //                // If not, fetch the page to check categories
        //                string apiUrl = $"https://en.wikipedia.org/w/api.php?action=query&prop=categories&titles={Uri.EscapeDataString(suggestion)}&cllimit=10&format=json";
        //                HttpResponseMessage response = await client.GetAsync(apiUrl);

        //                if (response.IsSuccessStatusCode)
        //                {
        //                    string json = await response.Content.ReadAsStringAsync();
        //                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

        //                    var pages = result.query.pages;
        //                    foreach (var page in pages)
        //                    {
        //                        if (page.Value.categories != null)
        //                        {
        //                            foreach (var cat in page.Value.categories)
        //                            {
        //                                string categoryName = cat.title.ToString().ToLower();
        //                                if (categoryKeywords.Any(kw => categoryName.Contains(kw)))
        //                                {
        //                                    filtered.Add(suggestion);
        //                                    break;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            catch
        //            {
        //                // If we can't check categories, include the result anyway
        //                filtered.Add(suggestion);
        //            }
        //        }
        //    }

        //    return filtered;
        //}

        //new one ----
        private async Task<List<string>> FilterByCategory(List<string> suggestions, string category)
        {
            List<string> categoryTerms = new List<string>();

            switch (category)
            {
                case "Software":
                    categoryTerms = software;
                    break;
                case "Hardware":
                    categoryTerms = hardware;
                    break;
                case "Networking":
                    categoryTerms = networking;
                    break;
                case "Security":
                    categoryTerms = security;
                    break;
            }

            // First filter by our predefined terms
            var filtered = suggestions
                .Where(s => categoryTerms.Any(term => s.ToLower().Contains(term.ToLower())))
                .ToList();

            // If we didn't get enough results, check Wikipedia categories
            if (filtered.Count < 5)
            {
                var categoryKeywords = GetCategoryKeywords(category);
                using (HttpClient client = new HttpClient())
                {
                    foreach (var suggestion in suggestions.Except(filtered))
                    {
                        try
                        {
                            string apiUrl = $"https://en.wikipedia.org/w/api.php?action=query&prop=categories&titles={Uri.EscapeDataString(suggestion)}&cllimit=10&format=json";
                            HttpResponseMessage response = await client.GetAsync(apiUrl);

                            if (response.IsSuccessStatusCode)
                            {
                                string json = await response.Content.ReadAsStringAsync();
                                dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

                                var pages = result.query.pages;
                                foreach (var page in pages)
                                {
                                    if (page.Value.categories != null)
                                    {
                                        foreach (var cat in page.Value.categories)
                                        {
                                            string categoryName = cat.title.ToString().ToLower();
                                            if (categoryKeywords.Any(kw => categoryName.Contains(kw)))
                                            {
                                                filtered.Add(suggestion);
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
            }

            return filtered;
        }

        private List<string> GetCategoryKeywords(string category)
{
    switch (category.ToLower())
    {
        case "software":
            return new List<string> { "software", "program", "application", "computing", "algorithm" };
        case "hardware":
            return new List<string> { "hardware", "device", "computer", "processor", "memory", "storage" };
        case "networking":
            return new List<string> { "network", "internet", "protocol", "tcp", "ip", "ethernet", "wireless" };
        case "security":
            return new List<string> { "security", "encryption", "firewall", "cyber", "authentication", "cryptography" };
        default:
            return new List<string>();
    }
}
        

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Only trigger search if there's text in the search box
            if (textBox1.Text != "Search" && !string.IsNullOrWhiteSpace(textBox1.Text))
            {
                ShowRecommendedSearches();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ShowRecommendedSearches(); 
        }


        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString() != "No results found" &&
                !dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString().StartsWith("Error fetching suggestions"))
            {
                string selectedTerm = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                textBox1.Text = selectedTerm;
                dataGridView1.Visible = false;

                string wikiSummary = await FetchWikipediaSummary(selectedTerm);
                SearchResult resultForm = new SearchResult(selectedTerm, wikiSummary);
                resultForm.Show();
            }
        }
 
        private async Task<string> FetchWikipediaSummary(string term)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string apiUrl = $"https://en.wikipedia.org/api/rest_v1/page/summary/{term.Replace(" ", "_")}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

                        if (result.extract != null)
                            return result.extract.ToString();
                        else
                            return "No summary available for this topic.";
                    }
                    else
                    {
                        return "Failed to fetch data from Wikipedia.";
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Form bookmarksForm = new BookmarksForm(); 
            bookmarksForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form themesForm = new ThemesForm(); 
            themesForm.Show();
        }


        private void LoadUserTheme()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT TOP 1 SelectedTheme 
                FROM Themes 
                WHERE UserName = 'DefaultUser' 
                ORDER BY UpdatedAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            string theme = result.ToString();
                            ApplyTheme(theme); 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading theme: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheme(string theme)
        {
            switch (theme)
            {
                case "Default":
                    this.BackColor = SystemColors.ControlLightLight;
                    this.ForeColor = SystemColors.ControlText;
                    break;
                case "Dark Mode":
                    this.BackColor = Color.FromArgb(50, 50, 50);
                    this.ForeColor = Color.White;
                    break;
                case "High Contrast":
                    this.BackColor = Color.Black;
                    this.ForeColor = Color.White;
                    break;
                case "Blue Theme":
                    this.BackColor = Color.AliceBlue;
                    this.ForeColor = Color.Navy;
                    break;
            }

            // Update all controls
            foreach (Control control in this.Controls)
            {
                UpdateControlTheme(control, theme);
            }
        }

        private void UpdateControlTheme(Control control, string theme)
        {
            
            switch (theme)
            {
                case "Default":
                    control.BackColor = SystemColors.ControlLightLight;
                    control.ForeColor = SystemColors.ControlText;
                    break;
                case "Dark Mode":
                    control.BackColor = Color.FromArgb(60, 60, 60);
                    control.ForeColor = Color.White;
                    break;
                case "High Contrast":
                    control.BackColor = Color.Black;
                    control.ForeColor = Color.White;
                    break;
                case "Blue Theme":
                    control.BackColor = Color.AliceBlue;
                    control.ForeColor = Color.Navy;
                    break;
            }

            foreach (Control child in control.Controls)
            {
                UpdateControlTheme(child, theme);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Create and show the art_works form
            using (art_works gallery = new art_works())
            {
                // Show as modal dialog (blocks interaction with parent form)
                gallery.ShowDialog();

                // OR for non-modal (both forms can interact):
                // gallery.Show();
            }
        }
    }
}
