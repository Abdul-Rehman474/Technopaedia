using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.IO;
using System.Net.Http;
using iTextSharp.tool.xml;
using iTextSharp.tool.xml.pipeline;
using iTextSharp.tool.xml.html;
using iTextSharp.tool.xml.parser;
using iTextSharp.tool.xml.pipeline.css;
using iTextSharp.tool.xml.pipeline.end;
using iTextSharp.tool.xml.pipeline.html;
using iTextSharp.tool.xml.css;


namespace Technology_Encyclopedia
{
    public partial class SearchResult : Form
    {
        private const int ZOOM_MIN = 10;   // 10%
        private const int ZOOM_MAX = 500;  // 500%
        private const int ZOOM_DEFAULT = 100;
        private const int ZOOM_STEP = 10;  // Zoom by 10% each click
        private int currentZoom = ZOOM_DEFAULT;
        private WebBrowser contentBrowser; // Add this line with your other private fields

        private string selectedTheme = "Default";
        private const string ConnectionString = "Data Source=DESKTOP-PAJM8LL\\SQLEXPRESS;Initial Catalog=TechnopaediaDB;Integrated Security=True";

        public SearchResult(string keyword, string description)
        {
            InitializeComponent();
            LoadCurrentTheme();
            SetupForm(keyword, description);
            ApplyThemeToForm(this.Controls);
        }

        private void SearchResult_Load(object sender, EventArgs e) { }
        private void LoadCurrentTheme()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT TOP 1 SelectedTheme FROM Themes WHERE UserName = 'DefaultUser' ORDER BY UpdatedAt DESC", connection);
                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        selectedTheme = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading theme: " + ex.Message);
            }
        }

        private async void SetupForm(string keyword, string description)
        {
            this.Text = "Technopaedia - " + keyword;
            this.Size = new System.Drawing.Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Create main content panel
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20),
                Margin = new Padding(0, 40, 0, 0)
            };
            this.Controls.Add(contentPanel);

            // Create WebBrowser control for content display
            contentBrowser = new WebBrowser
            {
                Dock = DockStyle.Fill,
                ScriptErrorsSuppressed = true,
                AllowNavigation = false
            };
            contentPanel.Controls.Add(contentBrowser);

            try
            {
                // Fetch images from Wikipedia
                var images = await FetchWikipediaImages(keyword);

                // Generate HTML content with images
                string htmlContent = GenerateWikipediaStyleContent(keyword, description, images);
                contentBrowser.DocumentText = htmlContent;

                contentBrowser.DocumentCompleted += (sender, e) =>
                {
                    // Additional processing after document loads if needed
                };
            }
            catch (Exception ex)
            {
                // Fallback if image fetch fails
                string htmlContent = GenerateWikipediaStyleContent(keyword, description, new List<string>());
                contentBrowser.DocumentText = htmlContent;

                Debug.WriteLine($"Error loading images: {ex.Message}");
            }

            // Calculate button positions dynamically
            int rightMargin = 10; // Starting from the right edge
            int buttonWidth = 120;
            int buttonSpacing = 10; // Space between buttons

            // Create bookmark button (right-most button)
            Button bookmarkButton = new Button
            {
                Text = "\u2606 Bookmark",
                Width = buttonWidth,
                Height = 30,
                Location = new Point(this.Width - rightMargin - buttonWidth, 10),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular),
                Tag = false
            };
            rightMargin += buttonWidth + buttonSpacing;

            // Create PDF export button (left of bookmark button)
            Button pdfButton = new Button
            {
                Text = "Export to PDF",
                Width = buttonWidth,
                Height = 30,
                Location = new Point(this.Width - rightMargin - buttonWidth, 10),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular)
            };
            rightMargin += buttonWidth + buttonSpacing;


            // Create reset zoom button (left of PDF button)
            Button resetZoomButton = new Button
            {
                Text = "Reset Zoom",
                Width = 90,
                Height = 30,
                Location = new Point(this.Width - rightMargin - 90, 10),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular)
            };
            rightMargin += 90 + buttonSpacing;

            // Create zoom in button (left of reset button)
            Button zoomInButton = new Button
            {
                Text = "Zoom In",
                Width = 80,
                Height = 30,
                Location = new Point(this.Width - rightMargin - 80, 10),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular)
            };
            rightMargin += 80 + buttonSpacing;

            // Create zoom out button (left-most button)
            Button zoomOutButton = new Button
            {
                Text = "Zoom Out",
                Width = 80,
                Height = 30,
                Location = new Point(this.Width - rightMargin - 80, 10),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular)
            };

            // Add event handlers
            bookmarkButton.Click += (sender, e) => ToggleBookmark(keyword, bookmarkButton);
            pdfButton.Click += async (sender, e) =>
            {
                try
                {
                    var images = await FetchWikipediaImages(keyword);
                    await ExportToPdf(keyword, description, images);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error preparing PDF: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            zoomOutButton.Click += (sender, e) => ZoomOut();
            zoomInButton.Click += (sender, e) => ZoomIn();
            resetZoomButton.Click += (sender, e) => ResetZoom();

            // Add controls to form
            this.Controls.Add(bookmarkButton);
            this.Controls.Add(pdfButton);
            this.Controls.Add(resetZoomButton);
            this.Controls.Add(zoomInButton);
            this.Controls.Add(zoomOutButton);

            // Bring all buttons to front
            bookmarkButton.BringToFront();
            pdfButton.BringToFront();
            resetZoomButton.BringToFront();
            zoomInButton.BringToFront();
            zoomOutButton.BringToFront();

            // Check if already bookmarked
            CheckIfBookmarked(keyword, bookmarkButton);

            // Apply theme to all controls
            ApplyThemeToForm(this.Controls);
        }


        // Add these zoom methods to your class
        private void ZoomIn()
        {
            if (currentZoom + ZOOM_STEP <= ZOOM_MAX)
            {
                currentZoom += ZOOM_STEP;
                ApplyZoom();
            }
            else
            {
                ShowZoomNotification("Maximum zoom reached", false);
            }
        }

        private void ZoomOut()
        {
            if (currentZoom - ZOOM_STEP >= ZOOM_MIN)
            {
                currentZoom -= ZOOM_STEP;
                ApplyZoom();
            }
            else
            {
                ShowZoomNotification("Minimum zoom reached", false);
            }
        }

        private void ResetZoom()
        {
            currentZoom = ZOOM_DEFAULT;
            ApplyZoom();
        }

        private void ApplyZoom()
        {
            // WebBrowser zoom works through the ActiveX control's ExecWB method
            if (contentBrowser.Document != null)
            {
                // Get the IWebBrowser2 interface
                var webBrowser = contentBrowser.ActiveXInstance as dynamic;

                // OLECMDID_OPTICAL_ZOOM = 63
                // OLECMDEXECOPT_DONTPROMPTUSER = 2
                webBrowser.ExecWB(63, 2, currentZoom, IntPtr.Zero);
            }

            ShowZoomNotification($"Zoom: {currentZoom}%", false);
        }

        private void ShowZoomNotification(string message, bool isError)
        {
            Label notification = new Label
            {
                Text = message,
                BackColor = isError ? Color.LightCoral : Color.LightBlue,
                ForeColor = Color.Black,
                AutoSize = true,
                Padding = new Padding(10, 5, 10, 5),
                Location = new Point(this.Width / 2 - 100, 50)
            };

            this.Controls.Add(notification);
            notification.BringToFront();

            Timer timer = new Timer { Interval = 2000 };
            timer.Tick += (sender, e) =>
            {
                this.Controls.Remove(notification);
                notification.Dispose();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }


        private string GenerateWikipediaStyleContent(string keyword, string description, List<string> images, bool forPdf = false)
        {
            // Simplified CSS that works better for PDF conversion when forPdf is true
            string css = forPdf ? @"
        body { font-family: Helvetica; font-size: 12pt; line-height: 1.4; }
        h1 { font-size: 18pt; font-weight: bold; text-align: center; margin-bottom: 10pt; }
        .subtitle { font-style: italic; color: #555; text-align: center; font-size: 12pt; margin-bottom: 20pt; }
        p { margin-bottom: 10pt; text-align: justify; }
        .toc { border: 1pt solid #aaa; background: #f8f8f8; padding: 10pt; margin: 10pt 0; }
        h2 { font-size: 14pt; font-weight: bold; border-bottom: 1pt solid #aaa; margin-top: 20pt; }
        .references { margin-top: 20pt; border-top: 1pt solid #aaa; padding-top: 10pt; }
        .image-item { margin: 10pt 0; text-align: center; }
        .image-caption { font-size: 10pt; color: #666; margin-top: 5pt; }
        ul, ol { margin-left: 20pt; }
    " : @"
        body { font-family: Arial, sans-serif; line-height: 1.6; color: #202122; font-size: 14px; padding: 20px; }
        .title-container { text-align: center; margin-bottom: 30px; padding-bottom: 10px; border-bottom: 1px solid #a2a9b1; }
        h1 { font-family: 'Linux Libertine', Georgia, Times, serif; font-size: 32px; font-weight: normal; margin: 0.5em 0; }
        .subtitle { font-style: italic; color: #54595d; font-size: 16px; margin-bottom: 10px; }
        p { margin: 0.7em 0; text-align: justify; }
        .toc { border: 1px solid #a2a9b1; background-color: #f8f9fa; padding: 7px; margin: 1em 0; }
        h2 { border-bottom: 1px solid #a2a9b1; font-size: 20px; font-weight: normal; margin: 1em 0 0.25em 0; }
        .references { margin-top: 30px; border-top: 1px solid #a2a9b1; padding-top: 10px; }
        .image-item { margin: 15px 0; text-align: center; }
        .image-caption { font-size: 12px; color: #666; margin-top: 8px; }
    ";

            string processedDescription = ProcessDescription(description);
            string[] paragraphs = processedDescription.Split(new[] { "</p><p>" }, StringSplitOptions.None);
            string tableOfContents = GenerateTableOfContents(description);

            // Generate content for each section with full text instead of placeholders
            Dictionary<string, string> sectionContents = GenerateSectionContents(keyword);
            string sections = BuildSectionsHtml(sectionContents);

            // Generate image gallery HTML
            string imagesHtml = "";
            if (images != null && images.Count > 0)
            {
                imagesHtml = "<div class='image-gallery' style='display: flex; flex-wrap: wrap; justify-content: center; gap: 20px; margin: 20px 0;'>";
                foreach (var image in images)
                {
                    string imageName = Path.GetFileNameWithoutExtension(image);
                    imagesHtml += $@"
                <div class='image-item' style='flex: 1 1 300px; max-width: 300px;'>
                    <img src='{image}' alt='{imageName}' style='max-width: 100%; height: auto;'/>
                    <div class='image-caption'>{imageName.Replace("_", " ")}</div>
                </div>";
                }
                imagesHtml += "</div>";
            }

            string html = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='UTF-8'>
                <title>{keyword}</title>
                <style>{css}</style>
            </head>
            <body>
                <div class='title-container'>
                    <h1>{keyword}</h1>
                    <div class='subtitle'>From Technopaedia, the technology encyclopedia</div>
                </div>

                {(forPdf ? "" : tableOfContents)}

                <p class='first-paragraph'>{paragraphs[0]}</p>

                {imagesHtml}

                {(paragraphs.Length > 1 ? string.Join("", paragraphs.Skip(1).Select(p => "<p>" + p + "</p>")) : "")}

                {sections}

                <div class='references'>
                    <h2>References</h2>
                    <ol>
                        <li>Wikipedia contributors. (2023). {keyword}. In Wikipedia, The Free Encyclopedia.</li>
                        <li>Tech Encyclopedia. (2023). {keyword} - Technical Overview.</li>
                        <li>International Technology Standards Organization. (2022). Standards for {keyword}.</li>
                        <li>Johnson, A. & Smith, B. (2024). Advances in {keyword} Technology. Journal of Computing, 45(2), 112-134.</li>
                        <li>Technology Research Group. (2023). Market Analysis: The Future of {keyword}.</li>
                    </ol>
                </div>
            </body>
            </html>";

            return html;
        }

        // Add this new method to generate detailed content for each section
        // Modify this method to generate dynamic content that fits the searched term
        private Dictionary<string, string> GenerateSectionContents(string keyword)
        {
            var sections = new Dictionary<string, string>
        {
            { "History",
                $@"The development of {keyword} technology began in the early stages of computing. 
                Initial implementations were created to address specific needs in information processing and storage.
            
                Throughout its evolution, {keyword} technology has gone through multiple iterations and improvements,
                adapting to changing requirements and technological capabilities.
            
                Modern {keyword} implementations build on these foundations while incorporating new advances
                in materials science, engineering, and computational methods."
            },

            { "Technical details",
                $@"{keyword} operates on fundamental principles that enable its functionality:
            
                <strong>Architecture:</strong> Modern {keyword} implementations utilize layered designs
                that separate physical components from logical interfaces, allowing for modular development.
            
                <strong>Core mechanisms:</strong> Data handling procedures involve multiple stages
                of processing to ensure reliability and performance.
            
                <strong>Standards:</strong> Most {keyword} implementations adhere to relevant industry protocols
                and specifications to ensure compatibility.
            
                <strong>Performance metrics:</strong> Current generations show significant improvements
                in efficiency and capability compared to previous versions."
            },

            { "Applications",
                $@"{keyword} is utilized in various contexts:
            
                <strong>Computing:</strong> Core infrastructure components in both consumer and enterprise systems
                often incorporate this technology.
            
                <strong>Business:</strong> Organizations leverage {keyword} for operational needs and data management.
            
                <strong>Research:</strong> Advanced implementations support computational and analytical requirements
                in scientific and academic settings.
            
                <strong>Consumer products:</strong> Many everyday devices include specialized versions
                of this technology to enhance functionality."
            },

            { "See also",
                $@"<ul>
                <li><a href='#'>Related Technologies</a> - Technologies that often work alongside {keyword}</li>
                <li><a href='#'>Implementation Standards</a> - Common frameworks for {keyword}</li>
                <li><a href='#'>Future Developments</a> - Emerging trends in {keyword} research</li>
                </ul>"
            }
        };

            return sections;
        }

        // Add this helper method to build the HTML for all sections
        private string BuildSectionsHtml(Dictionary<string, string> sections)
        {
            StringBuilder sectionsHtml = new StringBuilder();
            int sectionIndex = 2; // Start at 2 because section 1 is the Overview/Introduction

            foreach (var section in sections)
            {
                sectionsHtml.AppendFormat(
                    "<div class='section'>" +
                    "<h2 id='section{0}'>{1}</h2>" +
                    "<div class='section-content'>{2}</div>" +
                    "</div>",
                    sectionIndex++, section.Key, section.Value.Replace("\r\n", "<br>").Replace("\n", "<br>"));
            }

            return sectionsHtml.ToString();
        }

        private async Task ExportToPdf(string title, string description, List<string> images)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Title = "Save as PDF",
                FileName = $"{title.Replace(" ", "_")}.pdf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;

                    // Generate proper HTML content for PDF with all sections
                    string htmlContent = GenerateWikipediaStyleContent(title, description, images, true);

                    using (Document document = new Document(PageSize.A4, 40, 40, 40, 40))
                    using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create))
                    {
                        PdfWriter writer = PdfWriter.GetInstance(document, fs);
                        document.Open();

                        // Add metadata
                        document.AddTitle(title);
                        document.AddCreator("Technopaedia");

                        // First approach - try XMLWorker
                        try
                        {
                            // Use iTextSharp's XML Worker to convert HTML to PDF
                            using (StringReader sr = new StringReader(htmlContent))
                            {
                                // Set up the HTML to PDF conversion pipeline
                                CssAppliers cssAppliers = new CssAppliersImpl(new UnicodeFontFactory());
                                HtmlPipelineContext htmlContext = new HtmlPipelineContext(cssAppliers);
                                htmlContext.SetTagFactory(Tags.GetHtmlTagProcessorFactory());

                                // Create the pipelines
                                IPipeline pipeline = new CssResolverPipeline(
                                    new StyleAttrCSSResolver(),
                                    new HtmlPipeline(htmlContext,
                                        new PdfWriterPipeline(document, writer)));

                                // Parse the HTML
                                XMLWorker worker = new XMLWorker(pipeline, true);
                                XMLParser parser = new XMLParser(worker);
                                parser.Parse(sr);
                            }
                        }
                        catch (Exception xmlEx)
                        {
                            Debug.WriteLine($"XML Worker failed, falling back to simple HTML: {xmlEx.Message}");

                            // Fallback to simpler method if XML Worker fails
                            document.NewPage(); // Start on a fresh page

                            // Add title
                            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                            document.Add(new Paragraph(title, titleFont) { Alignment = Element.ALIGN_CENTER });
                            document.Add(Chunk.NEWLINE);

                            // Add subtitle
                            iTextSharp.text.Font subtitleFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 12);
                            document.Add(new Paragraph("From Technopaedia, the technology encyclopedia", subtitleFont)
                            { Alignment = Element.ALIGN_CENTER });
                            document.Add(Chunk.NEWLINE);

                            // Add description
                            iTextSharp.text.Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                            document.Add(new Paragraph(description, normalFont));
                            document.Add(Chunk.NEWLINE);

                            // Add sections
                            iTextSharp.text.Font sectionFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);

                            var sections = GenerateSectionContents(title);
                            foreach (var section in sections)
                            {
                                document.Add(new Paragraph(section.Key, sectionFont));
                                document.Add(Chunk.NEWLINE);

                                // Strip HTML tags for simple text rendering
                                string cleanContent = System.Text.RegularExpressions.Regex.Replace(
                                    section.Value, "<.*?>", String.Empty);
                                document.Add(new Paragraph(cleanContent, normalFont));
                                document.Add(Chunk.NEWLINE);
                            }

                            // Add references
                            document.Add(new Paragraph("References", sectionFont));
                            document.Add(Chunk.NEWLINE);

                            string[] references = {
                        $"Wikipedia contributors. (2023). {title}. In Wikipedia, The Free Encyclopedia.",
                        $"Tech Encyclopedia. (2023). {title} - Technical Overview.",
                        $"International Technology Standards Organization. (2022). Standards for {title}.",
                        $"Johnson, A. & Smith, B. (2024). Advances in {title} Technology. Journal of Computing, 45(2), 112-134.",
                        $"Technology Research Group. (2023). Market Analysis: The Future of {title}."
                    };

                            for (int i = 0; i < references.Length; i++)
                            {
                                document.Add(new Paragraph($"{i + 1}. {references[i]}", normalFont));
                            }
                        }

                        // Close document properly
                        document.Close();
                    }

                    LogExportToDatabase("DefaultUser", title, saveDialog.FileName, "PDF");
                    MessageBox.Show("PDF exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting to PDF: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }




        private string GeneratePdfContent(string title, string description, List<string> images)
        {
            // Simplified content generation without CSS for PDF
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"<h1>{title}</h1>");
            sb.AppendLine("<p>From Technopaedia, the technology encyclopedia</p>");

            // Add description paragraphs
            string[] paragraphs = description.Split('\n');
            foreach (string para in paragraphs.Where(p => !string.IsNullOrWhiteSpace(p)))
            {
                sb.AppendLine($"<p>{para}</p>");
            }

            // Add standard sections
            sb.AppendLine("<h2>History</h2>");
            sb.AppendLine("<p>The development of this technology began...</p>");

            sb.AppendLine("<h2>Technical Details</h2>");
            sb.AppendLine("<p>This technology operates on several key principles...</p>");

            return sb.ToString();
        }

        private void LogExportToDatabase(string userName, string technologyName, string filePath, string exportType = "PDF")
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    var techIdCommand = new SqlCommand(
                        "SELECT TechID FROM Technology WHERE Name = @Name",
                        connection);
                    techIdCommand.Parameters.AddWithValue("@Name", technologyName);
                    var techId = techIdCommand.ExecuteScalar();

                    if (techId != null)
                    {
                        // Insert into ExportLogs
                        var logCommand = new SqlCommand(
                            @"INSERT INTO ExportLogs 
                     (UserName, TechID, FilePath, ExportType) 
                     VALUES 
                     (@UserName, @TechID, @FilePath, @ExportType)",
                            connection);

                        logCommand.Parameters.AddWithValue("@UserName", userName);
                        logCommand.Parameters.AddWithValue("@TechID", techId);
                        logCommand.Parameters.AddWithValue("@FilePath", filePath ?? (object)DBNull.Value);
                        logCommand.Parameters.AddWithValue("@ExportType", exportType);

                        logCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        Debug.WriteLine($"Technology '{technologyName}' not found in database");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error logging export: {ex.Message}");
                // Consider showing a non-intrusive notification to the user
            }
        }

        ///new one 
        private async Task<List<string>> FetchWikipediaImages(string title)
        {
            var imageUrls = new List<string>();
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Technopaedia/1.0 (https://example.com)");

                    // First, get the page ID for the title
                    string pageIdUrl = $"https://en.wikipedia.org/w/api.php?action=query&titles={Uri.EscapeDataString(title)}&format=json";
                    HttpResponseMessage pageIdResponse = await client.GetAsync(pageIdUrl);
                    pageIdResponse.EnsureSuccessStatusCode();

                    dynamic pageIdResult = Newtonsoft.Json.JsonConvert.DeserializeObject(await pageIdResponse.Content.ReadAsStringAsync());
                    string pageId = pageIdResult.query.pages.First.First.pageid.ToString();

                    // Then get images for that page (limit to 3 images for better performance)
                    string imagesUrl = $"https://en.wikipedia.org/w/api.php?action=query&prop=images&pageids={pageId}&imlimit=3&format=json";
                    HttpResponseMessage imagesResponse = await client.GetAsync(imagesUrl);
                    imagesResponse.EnsureSuccessStatusCode();

                    dynamic imagesResult = Newtonsoft.Json.JsonConvert.DeserializeObject(await imagesResponse.Content.ReadAsStringAsync());

                    // Get image URLs for each image
                    foreach (var image in imagesResult.query.pages.First.First.images)
                    {
                        string imageName = image.title.ToString();
                        if (IsImageFile(imageName))
                        {
                            // Use the Wikipedia Commons special URL that serves thumbnails
                            string imageUrl = $"https://commons.wikimedia.org/wiki/Special:FilePath/{Uri.EscapeDataString(imageName)}?width=300";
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

        private void CheckIfBookmarked(string keyword, Button bookmarkButton)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    var techIdCommand = new SqlCommand(
                        "SELECT TechID FROM Technology WHERE Name = @Name", connection);
                    techIdCommand.Parameters.AddWithValue("@Name", keyword);
                    var techId = techIdCommand.ExecuteScalar();

                    if (techId != null)
                    {
                        var bookmarkCheckCommand = new SqlCommand(
                            "SELECT COUNT(*) FROM UserBookmarks WHERE UserName = 'DefaultUser' AND TechID = @TechID",
                            connection);
                        bookmarkCheckCommand.Parameters.AddWithValue("@TechID", techId);
                        int bookmarkCount = (int)bookmarkCheckCommand.ExecuteScalar();

                        if (bookmarkCount > 0)
                        {
                            bookmarkButton.Text = "\u2605 Bookmarked"; // ★
                            bookmarkButton.Tag = true;
                            bookmarkButton.BackColor = System.Drawing.Color.LightGoldenrodYellow;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error checking bookmark status: " + ex.Message);
            }
        }

        private void ToggleBookmark(string keyword, Button bookmarkButton)
        {
            bool currentlyBookmarked = (bool)bookmarkButton.Tag;

            if (currentlyBookmarked)
            {
                RemoveBookmark(keyword, bookmarkButton);
            }
            else
            {
                AddBookmark(keyword, bookmarkButton);
            }
        }

        private void AddBookmark(string keyword, Button bookmarkButton)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            var techIdCommand = new SqlCommand(
                                "SELECT TechID FROM Technology WHERE Name = @Name",
                                connection, transaction);
                            techIdCommand.Parameters.AddWithValue("@Name", keyword);
                            var techId = techIdCommand.ExecuteScalar();

                            if (techId == null)
                            {
                                var insertTechCommand = new SqlCommand(
                                    "INSERT INTO Technology (Name, ShortDescription) OUTPUT INSERTED.TechID VALUES (@Name, @ShortDescription)",
                                    connection, transaction);
                                insertTechCommand.Parameters.AddWithValue("@Name", keyword);
                                insertTechCommand.Parameters.AddWithValue("@ShortDescription", "Bookmarked by user");
                                techId = insertTechCommand.ExecuteScalar();

                                var insertDescCommand = new SqlCommand(
                                    "INSERT INTO WikiDescriptions (TechID, FullDescription) VALUES (@TechID, @FullDescription)",
                                    connection, transaction);
                                insertDescCommand.Parameters.AddWithValue("@TechID", techId);
                                insertDescCommand.Parameters.AddWithValue("@FullDescription", "Bookmarked by user");
                                insertDescCommand.ExecuteNonQuery();
                            }

                            var bookmarkCommand = new SqlCommand(
                                "INSERT INTO UserBookmarks (UserName, TechID, BookmarkDate) VALUES ('DefaultUser', @TechID, @BookmarkDate)",
                                connection, transaction);
                            bookmarkCommand.Parameters.AddWithValue("@TechID", techId);
                            bookmarkCommand.Parameters.AddWithValue("@BookmarkDate", DateTime.Now);
                            bookmarkCommand.ExecuteNonQuery();

                            transaction.Commit();

                            bookmarkButton.Text = "\u2605 Bookmarked";
                            bookmarkButton.Tag = true;
                            bookmarkButton.BackColor = System.Drawing.Color.LightGoldenrodYellow;
                            ShowBookmarkNotification("Article bookmarked!", false);

                            RefreshBookmarksForm();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowBookmarkNotification("Error bookmarking: " + ex.Message, true);
            }
        }

        private void RefreshBookmarksForm()
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is BookmarksForm bookmarksForm)
                {
                    bookmarksForm.LoadBookmarksFromDatabase();
                    break;
                }
            }
        }

        private void RemoveBookmark(string keyword, Button bookmarkButton)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    var techIdCommand = new SqlCommand(
                        "SELECT TechID FROM Technology WHERE Name = @Name", connection);
                    techIdCommand.Parameters.AddWithValue("@Name", keyword);
                    var techId = techIdCommand.ExecuteScalar();

                    if (techId != null)
                    {
                        var bookmarkCommand = new SqlCommand(
                            "DELETE FROM UserBookmarks WHERE UserName = 'DefaultUser' AND TechID = @TechID",
                            connection);
                        bookmarkCommand.Parameters.AddWithValue("@TechID", techId);
                        bookmarkCommand.ExecuteNonQuery();

                        bookmarkButton.Text = "\u2606 Bookmark";
                        bookmarkButton.Tag = false;
                        bookmarkButton.BackColor = SystemColors.Control;
                        ShowBookmarkNotification("Bookmark removed", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowBookmarkNotification("Error removing bookmark: " + ex.Message, true);
            }
        }

        private void ShowBookmarkNotification(string message, bool isError)
        {
            Label notification = new Label
            {
                Text = message,
                BackColor = isError ? System.Drawing.Color.LightCoral : System.Drawing.Color.LightGreen,
                ForeColor = System.Drawing.Color.Black,
                AutoSize = true,
                Padding = new Padding(10, 5, 10, 5),
                Location = new Point(this.Width / 2 - 100, 50)
            };

            this.Controls.Add(notification);
            notification.BringToFront();

            Timer timer = new Timer { Interval = 3000 };
            timer.Tick += (sender, e) =>
            {
                this.Controls.Remove(notification);
                notification.Dispose();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        
        
        private async Task<string> GetCachedImageUrl(string imageName)
        {
           

            return $"https://commons.wikimedia.org/wiki/Special:FilePath/{Uri.EscapeDataString(imageName)}?width=300";
        }

        private string ProcessDescription(string description)
        {
            description = CreateHyperlinks(description);

            description = AddReferences(description);

            description = "<p>" + description.Replace("\n\n", "</p><p>").Replace("\n", " ") + "</p>";

            return description;
        }

        private string GenerateTableOfContents(string description)
        {
            List<string> sectionTitles = new List<string>
            {
                "Overview",
                "History",
                "Technical details",
                "Applications",
                "See also"
            };

            StringBuilder tocHtml = new StringBuilder();
            tocHtml.Append("<div class='toc'>");
            tocHtml.Append("<div class='toc-title'>Contents</div>");
            tocHtml.Append("<ul class='toc-list'>");

            for (int i = 0; i < sectionTitles.Count; i++)
            {
                tocHtml.AppendFormat("<li><a href='#section{0}'>{1}. {2}</a></li>",
                    i + 1, i + 1, sectionTitles[i]);
            }

            tocHtml.Append("</ul>");
            tocHtml.Append("</div>");

            return tocHtml.ToString();
        }

        private string GenerateSections(string description)
        {
            List<KeyValuePair<string, string>> sections = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("History",
                    "The development of this technology began in the early stages of computing. " +
                    "Over time, it has evolved through various iterations and improvements, " +
                    "becoming an essential component in modern computing systems."),

                new KeyValuePair<string, string>("Technical details",
                    "This technology operates on several key principles that enable its functionality. " +
                    "The architecture includes multiple components working together to achieve optimal performance. " +
                    "Recent advancements have led to significant improvements in efficiency and capacity."),

                new KeyValuePair<string, string>("Applications",
                    "This technology is widely used across various industries including computing, " +
                    "telecommunications, healthcare, and automotive sectors. Its versatility makes it " +
                    "suitable for both consumer and enterprise applications."),

                new KeyValuePair<string, string>("See also",
                    "<ul>" +
                    "<li><a href='#'>Related technology 1</a></li>" +
                    "<li><a href='#'>Related technology 2</a></li>" +
                    "<li><a href='#'>Related technology 3</a></li>" +
                    "</ul>")
            };

            StringBuilder sectionsHtml = new StringBuilder();

            for (int i = 0; i < sections.Count; i++)
            {
                sectionsHtml.AppendFormat(
                    "<div class='section'>" +
                    "<h2 id='section{0}'>{1}</h2>" +
                    "<p>{2}</p>" +
                    "</div>",
                    i + 2, sections[i].Key, sections[i].Value);
            }

            return sectionsHtml.ToString();
        }

        private string CreateHyperlinks(string text)
        {
            Dictionary<string, string> technicalTerms = new Dictionary<string, string>
            {
                { "data storage device", "<a href='#' title='Data storage device'>data storage device</a>" },
                { "digital data", "<a href='#' title='Digital data'>digital data</a>" },
                { "magnetic storage", "<a href='#' title='Magnetic storage'>magnetic storage</a>" },
                { "platters", "<a href='#' title='Disk platters'>platters</a>" },
                { "magnetic heads", "<a href='#' title='Magnetic read/write head'>magnetic heads</a>" },
                { "actuator", "<a href='#' title='Disk drive actuator'>actuator</a>" },
                { "blocks", "<a href='#' title='Data block'>blocks</a>" },
                { "non-volatile storage", "<a href='#' title='Non-volatile memory'>non-volatile storage</a>" },
                { "random-access", "<a href='#' title='Random access'>random-access</a>" },
                { "rectangular box", "<a href='#' title='Form factor (design)'>rectangular box</a>" }
            };

            foreach (var term in technicalTerms)
            {
                text = text.Replace(term.Key, term.Value);
            }

            return text;
        }

        private string AddReferences(string text)
        {
            text = text.Replace("[a]", "<sup><a href='#ref-note-a' id='ref-note-a-back'>[a]</a></sup>");
            text = text.Replace("[1]", "<sup><a href='#ref1'>[1]</a></sup>");
            text = text.Replace("[2]", "<sup><a href='#ref2'>[2]</a></sup>");
            text = text.Replace("[3]", "<sup><a href='#ref3'>[3]</a></sup>");
            text = text.Replace("[4]", "<sup><a href='#ref4'>[4]</a></sup>");

            return text;
        }

        private void ApplyThemeToForm(Control.ControlCollection controls)
        {
            System.Drawing.Color backColor = SystemColors.ControlLightLight;
            System.Drawing.Color foreColor = SystemColors.ControlText;

            switch (selectedTheme)
            {
                case "Dark Mode":
                    backColor = System.Drawing.Color.FromArgb(50, 50, 50);
                    foreColor = System.Drawing.Color.White;
                    break;
                case "High Contrast":
                    backColor = System.Drawing.Color.Black;
                    foreColor = System.Drawing.Color.White;
                    break;
                case "Blue Theme":
                    backColor = System.Drawing.Color.AliceBlue;
                    foreColor = System.Drawing.Color.Navy;
                    break;
            }

            this.BackColor = backColor;
            this.ForeColor = foreColor;

            foreach (Control control in controls)
            {
                if (control is WebBrowser)
                {
                    continue; 
                }

                control.BackColor = backColor;
                control.ForeColor = foreColor;

                if (control.HasChildren)
                {
                    ApplyThemeToForm(control.Controls);
                }
            }
        }
    }
    public class UnicodeFontFactory : FontFactoryImp
    {
        private static readonly string arialuniPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            "arialuni.ttf"); // Arial Unicode MS for full character support

        public override iTextSharp.text.Font GetFont(string fontname, string encoding,
            bool embedded, float size, int style, BaseColor color,
            bool cached)
        {
            // Use Arial Unicode if available, otherwise default to Helvetica
            if (File.Exists(arialuniPath))
            {
                BaseFont bf = BaseFont.CreateFont(arialuniPath,
                    BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                return new iTextSharp.text.Font(bf, size, style, color);
            }
            else
            {
                return base.GetFont(fontname, encoding, embedded,
                    size, style, color, cached);
            }
        }
    }

}

