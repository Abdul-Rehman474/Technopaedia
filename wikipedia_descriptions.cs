using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;
using System.IO;
using PdfFont = iTextSharp.text.Font;
using System.Diagnostics;
namespace Technology_Encyclopedia
{
    public partial class wikipedia_descriptions : Form
    {
        private string connectionString = "Data Source=DESKTOP-PAJM8LL\\SQLEXPRESS;Initial Catalog=TechnopaediaDB;Integrated Security=True";
        private static readonly HttpClient client = new HttpClient();
        private int techId;
        private string techName;
        private string currentUser = "DefaultUser"; 
        private Panel contentPanel;
        private WebBrowser contentBrowser;
        public wikipedia_descriptions(int techId, string techName)
        {
            InitializeComponent();
            this.techId = techId;
            this.techName = techName;
            this.Text = techName + " - Technopaedia";

            InitializeWikiUI();
        }
        //public wikipedia_descriptions()
        //{
        //    InitializeComponent();
        //}
        private void InitializeWikiUI()
        {
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.WhiteSmoke
            };
            this.Controls.Add(headerPanel);

            Label titleLabel = new Label
            {
                Text = "Technopaedia",
                Font = new System.Drawing.Font("Arial", 16, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };
            headerPanel.Controls.Add(titleLabel);
            

            Button bookmarkButton = new Button
            {
                Text = "Bookmark",
                Size = new Size(100, 30),
                Location = new Point(headerPanel.Width - 240, 15),
                BackColor = Color.LightBlue
            };
            bookmarkButton.Click += BookmarkButton_Click;
            headerPanel.Controls.Add(bookmarkButton);

           

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };
            this.Controls.Add(contentPanel);

            Label techTitleLabel = new Label
            {
                Text = techName,
                Font = new System.Drawing.Font("Arial", 24, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(contentPanel.Width - 40, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            contentPanel.Controls.Add(techTitleLabel);

            contentBrowser = new WebBrowser
            {
                Location = new Point(20, 70),
                Size = new Size(contentPanel.Width - 40, contentPanel.Height - 90),
                Dock = DockStyle.Fill,
                ScriptErrorsSuppressed = true
            };
            contentPanel.Controls.Add(contentBrowser);



        }

      

        private void wikipedia_descriptions_Load(object sender, EventArgs e)
        {
            LoadWikiContent();
        }
        private async void LoadWikiContent()
        {
            try
            {
                string cachedContent = GetCachedWikiDescription();

                if (!string.IsNullOrEmpty(cachedContent))
                {
                    DisplayWikiHTML(cachedContent);
                }
                else
                {
                    DisplayWikiHTML("<html><body><h2>Loading content...</h2><p>Please wait while we fetch information about " + techName + "...</p></body></html>");

                    string wikiContent = await FetchFromWikipedia(techName);

                    if (!string.IsNullOrEmpty(wikiContent))
                    {
                        SaveWikiDescription(wikiContent);

                        DisplayWikiHTML(wikiContent);
                    }
                    else
                    {
                        DisplayWikiHTML("<html><body><h2>Content Not Found</h2><p>Sorry, we couldn't find information about " + techName + ".</p></body></html>");
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayWikiHTML("<html><body><h2>Error</h2><p>An error occurred: " + ex.Message + "</p></body></html>");
            }
        }

        private async Task<string> FetchFromWikipedia(string searchTerm)
        {
            try
            {
                string url = $"https://en.wikipedia.org/api/rest_v1/page/html/{Uri.EscapeDataString(searchTerm.Replace(" ", "_"))}";
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string htmlContent = await response.Content.ReadAsStringAsync();
                    return ProcessWikipediaHTML(htmlContent, searchTerm);
                }
                else
                {
                    // Fallback to extract if HTML not available
                    return await FetchWikipediaExtract(searchTerm);
                }
            }
            catch (Exception ex)
            {
                return GenerateErrorHTML("Error: " + ex.Message);
            }
        }

        private async Task<string> FetchWikipediaExtract(string searchTerm)
        {
            try
            {
                string url = $"https://en.wikipedia.org/w/api.php?action=query&prop=extracts&exintro&explaintext&titles={Uri.EscapeDataString(searchTerm)}&format=json";

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                JObject json = JObject.Parse(responseBody);
                var pages = json["query"]["pages"].First;
                string extract = pages.First["extract"]?.ToString();

                // Fetch images for this search term
                var images = await FetchWikipediaImages(searchTerm);

                return FormatAsHTML(searchTerm, extract ?? "No content available", images);
            }
            catch
            {
                return GenerateErrorHTML("Could not fetch content");
            }
        }

        private async Task<List<string>> FetchWikipediaImages(string title)
        {
            var imageUrls = new List<string>();
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // First, get the page ID for the title
                    string pageIdUrl = $"https://en.wikipedia.org/w/api.php?action=query&titles={Uri.EscapeDataString(title)}&format=json";
                    HttpResponseMessage pageIdResponse = await client.GetAsync(pageIdUrl);
                    pageIdResponse.EnsureSuccessStatusCode();

                    dynamic pageIdResult = Newtonsoft.Json.JsonConvert.DeserializeObject(await pageIdResponse.Content.ReadAsStringAsync());
                    string pageId = pageIdResult.query.pages.First.First.pageid.ToString();

                    // Then get images for that page
                    string imagesUrl = $"https://en.wikipedia.org/w/api.php?action=query&prop=images&pageids={pageId}&imlimit=5&format=json";
                    HttpResponseMessage imagesResponse = await client.GetAsync(imagesUrl);
                    imagesResponse.EnsureSuccessStatusCode();

                    dynamic imagesResult = Newtonsoft.Json.JsonConvert.DeserializeObject(await imagesResponse.Content.ReadAsStringAsync());

                    // Get image URLs for each image
                    foreach (var image in imagesResult.query.pages.First.First.images)
                    {
                        string imageName = image.title.ToString();
                        if (IsImageFile(imageName))
                        {
                            // Get image info to get the URL
                            string imageInfoUrl = $"https://en.wikipedia.org/w/api.php?action=query&titles={Uri.EscapeDataString(imageName)}&prop=imageinfo&iiprop=url&format=json";
                            HttpResponseMessage imageInfoResponse = await client.GetAsync(imageInfoUrl);
                            imageInfoResponse.EnsureSuccessStatusCode();

                            dynamic imageInfo = Newtonsoft.Json.JsonConvert.DeserializeObject(await imageInfoResponse.Content.ReadAsStringAsync());
                            string imageUrl = imageInfo.query.pages.First.First.imageinfo[0].url.ToString();
                            imageUrls.Add(imageUrl);
                        }
                    }

                    return imageUrls;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error fetching images: {ex.Message}");
                return imageUrls; // Return empty list if error occurs
            }
        }

        private bool IsImageFile(string filename)
        {
            string lower = filename.ToLower();
            return lower.EndsWith(".jpg") || lower.EndsWith(".png") ||
                   lower.EndsWith(".jpeg") || lower.EndsWith(".svg") ||
                   lower.EndsWith(".gif");
        }
        private string ProcessWikipediaHTML(string htmlContent, string title)
        {
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(htmlContent);

            var unwantedElements = doc.DocumentNode.SelectNodes("//*[contains(@class,'hatnote') or contains(@class,'noprint') or contains(@class,'metadata')]");
            if (unwantedElements != null)
            {
                foreach (var element in unwantedElements)
                {
                    element.Remove();
                }
            }

            var styleNode = HtmlAgilityPack.HtmlNode.CreateNode(
                @"<style>
            body { 
                font-family: 'Segoe UI', Arial, sans-serif; 
                line-height: 1.6; 
                margin: 20px; 
                color: #333;
            }
            h1, h2 {
                color: #2c3e50;
                border-bottom: 1px solid #eee;
                padding-bottom: 5px;
            }
            h1 {
                font-size: 28px;
                margin-bottom: 20px;
            }
            h2 {
                font-size: 22px;
                margin-top: 30px;
            }
            p {
                margin-bottom: 15px;
                font-size: 16px;
            }
            img {
                max-width: 100%;
                height: auto;
                margin: 10px 0;
                border: 1px solid #ddd;
                border-radius: 4px;
            }
            .tech-header {
                background-color: #f8f9fa;
                padding: 15px;
                border-radius: 5px;
                margin-bottom: 20px;
            }
            .image-container {
                text-align: center;
                margin: 20px 0;
            }
            .image-caption {
                font-size: 14px;
                color: #666;
                margin-top: 5px;
            }
        </style>");

            doc.DocumentNode.SelectSingleNode("//head").AppendChild(styleNode);

            var headerDiv = HtmlAgilityPack.HtmlNode.CreateNode(
                $@"<div class='tech-header'>
            <h1>{title}</h1>
            <p>Content sourced from Wikipedia</p>
        </div>");

            var body = doc.DocumentNode.SelectSingleNode("//body");
            body.InsertBefore(headerDiv, body.FirstChild);

            return doc.DocumentNode.OuterHtml;
        }

        private string FormatAsHTML(string title, string content, List<string> images)
        {
            // CSS Styles
            string css = @"
                body {
                    font-family: 'Segoe UI', Arial, sans-serif;
                    line-height: 1.6;
                    margin: 20px;
                    color: #202122;
                    max-width: 800px;
                    margin: 0 auto;
                    padding: 20px;
                }
                .tech-header {
                    background-color: #f8f9fa;
                    padding: 15px;
                    border-radius: 5px;
                    margin-bottom: 20px;
                    border: 1px solid #a2a9b1;
                }
                h1 {
                    font-family: 'Linux Libertine', 'Georgia', 'Times', serif;
                    font-size: 28px;
                    font-weight: normal;
                    margin: 0.5em 0;
                    padding: 0;
                    color: #000;
                    border-bottom: 1px solid #a2a9b1;
                }
                h2 {
                    font-size: 22px;
                    font-weight: normal;
                    margin: 1em 0 0.25em 0;
                    padding: 0;
                    border-bottom: 1px solid #a2a9b1;
                }
                p {
                    margin: 0.7em 0;
                    text-align: justify;
                    font-size: 16px;
                }
                .images-section {
                    margin: 30px 0;
                    clear: both;
                }
                .image-gallery {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 20px;
                    justify-content: center;
                }
                .image-item {
                    width: 300px;
                    margin-bottom: 15px;
                    border: 1px solid #ddd;
                    padding: 10px;
                    background: #f8f9fa;
                    border-radius: 3px;
                    box-shadow: 0 1px 3px rgba(0,0,0,0.1);
                }
                .image-item img {
                    max-width: 100%;
                    height: auto;
                    display: block;
                    margin: 0 auto;
                }
                .image-caption {
                    font-size: 12px;
                    color: #666;
                    margin-top: 8px;
                    text-align: center;
                    font-style: italic;
                }
                .no-content {
                    color: #666;
                    font-style: italic;
                }
                .error-message {
                    color: #d33;
                    background-color: #fee;
                    padding: 10px;
                    border-radius: 3px;
                    border: 1px solid #fcc;
                }";

            // Create HTML structure
            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='en'>");
            html.AppendLine("<head>");
            html.AppendLine($"<meta charset='UTF-8'>");
            html.AppendLine($"<title>{title} - Technopaedia</title>");
            html.AppendLine($"<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            html.AppendLine("<style>");
            html.AppendLine(css);
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            // Header section
            html.AppendLine("<div class='tech-header'>");
            html.AppendLine($"<h1>{title}</h1>");
            html.AppendLine("<p>Content sourced from Wikipedia</p>");
            html.AppendLine("</div>");

            // Handle case when no content is available
            if (string.IsNullOrWhiteSpace(content) || content == "No content available")
            {
                html.AppendLine("<p class='no-content'>No detailed content available for this topic.</p>");
            }
            else
            {
                // Process content paragraphs
                string[] paragraphs = content.Split(new[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string paragraph in paragraphs)
                {
                    if (!string.IsNullOrWhiteSpace(paragraph))
                    {
                        if (paragraph.StartsWith("==") && paragraph.EndsWith("=="))
                        {
                            string headingText = paragraph.Trim('=').Trim();
                            html.AppendLine($"<h2>{headingText}</h2>");
                        }
                        else
                        {
                            html.AppendLine($"<p>{paragraph}</p>");
                        }
                    }
                }
            }

            // Image gallery section
            if (images != null && images.Count > 0)
            {
                html.AppendLine("<div class='images-section'>");
                html.AppendLine("<h2>Related Images</h2>");
                html.AppendLine("<div class='image-gallery'>");

                foreach (var image in images.Take(3)) // Show max 3 images
                {
                    string imageName = image.Replace("File:", "");
                    string imageUrl = $"https://commons.wikimedia.org/wiki/Special:FilePath/{Uri.EscapeDataString(image)}?width=300";
                    html.AppendLine($@"
                <div class='image-item'>
                    <img src='{imageUrl}' 
                         alt='{imageName}'
                         loading='lazy'
                         onerror='this.src=""https://upload.wikimedia.org/wikipedia/commons/thumb/a/ac/No_image_available.svg/300px-No_image_available.svg.png""'/>
                    <div class='image-caption'>{imageName}</div>
                </div>");
                }

                html.AppendLine("</div></div>");
            }
            else
            { // Fallback images when no Wikipedia images are found
                html.AppendLine("<div class='images-section'>");
                html.AppendLine("<h2>Technology Images</h2>");
                html.AppendLine("<div class='image-gallery'>");
                html.AppendLine(@"
                <div class='image-item'>
                    <img src='https://upload.wikimedia.org/wikipedia/commons/thumb/5/52/Hard_drive-en.svg/300px-Hard_drive-en.svg.png' 
                         alt='Technology Diagram'
                        loading='lazy'/>
                    <div class='image-caption'>Technology Diagram</div>
                </div>
                <div class='image-item'>
                    <img src='https://upload.wikimedia.org/wikipedia/commons/thumb/0/02/Seagate_ST33232A_hard_disk_inner_controller.jpg/300px-Seagate_ST33232A_hard_disk_inner_controller.jpg' 
                        alt='Technology Components'
                        loading='lazy'/>
                    <div class='image-caption'>Technology Components</div>
                </div>");
                    html.AppendLine("</div></div>");
                }

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            return html.ToString();
        }



        private string GenerateErrorHTML(string errorMessage)
        {
            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; padding: 20px; }}
                        .error-container {{ background-color: #fff0f0; border: 1px solid #ffcccc; padding: 20px; border-radius: 5px; }}
                        h2 {{ color: #cc0000; }}
                    </style>
                </head>
                <body>
                    <div class='error-container'>
                        <h2>Information Not Available</h2>
                        <p>{errorMessage}</p>
                        <p>Try searching for a different technology or check your internet connection.</p>
                    </div>
                </body>
                </html>";
        }

        private void DisplayWikiHTML(string htmlContent)
        {
            contentBrowser.DocumentText = htmlContent;
        }

        private string GetCachedWikiDescription()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT FullDescription FROM WikiDescriptions WHERE TechID = @TechID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TechID", techId);
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
            }

            return null;
        }

        private void SaveWikiDescription(string content)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM WikiDescriptions WHERE TechID = @TechID";
                    bool exists = false;

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@TechID", techId);
                        int count = (int)checkCommand.ExecuteScalar();
                        exists = count > 0;
                    }

                    string query = exists
                        ? "UPDATE WikiDescriptions SET FullDescription = @Content WHERE TechID = @TechID"
                        : "INSERT INTO WikiDescriptions (TechID, FullDescription) VALUES (@TechID, @Content)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TechID", techId);
                        command.Parameters.AddWithValue("@Content", content);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving wiki content: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BookmarkButton_Click(object sender, EventArgs e)
        {
            AddBookmark();
        }

        private void AddBookmark()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM UserBookmarks WHERE UserName = @UserName AND TechID = @TechID";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@UserName", currentUser);
                        checkCommand.Parameters.AddWithValue("@TechID", techId);
                        int count = (int)checkCommand.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("This technology is already in your bookmarks.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO UserBookmarks (UserName, TechID, BookmarkedAt) VALUES (@UserName, @TechID, GETDATE())";
                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@UserName", currentUser);
                        insertCommand.Parameters.AddWithValue("@TechID", techId);
                        insertCommand.ExecuteNonQuery();

                        MessageBox.Show("Technology bookmarked successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding bookmark: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
