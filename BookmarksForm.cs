using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Technology_Encyclopedia
{
    public partial class BookmarksForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-PAJM8LL\\SQLEXPRESS;Initial Catalog=TechnopaediaDB;Integrated Security=True";
        private List<BookmarkItem> bookmarks = new List<BookmarkItem>();
        private string selectedTheme = "Default";
        private string currentUser = "DefaultUser";

        //private wikipedia_descriptions wikiForm = null;
        public BookmarksForm()
        {
            InitializeComponent();
        }

        private void BookmarksForm_Load(object sender, EventArgs e)
        {
            SetupForm();
            LoadBookmarksFromDatabase();
            ApplyThemeToBookmarksForm();
            LoadCurrentTheme();

        }

        private void LoadCurrentTheme()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT TOP 1 SelectedTheme 
                FROM Themes 
                WHERE UserName = @UserName 
                ORDER BY UpdatedAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", currentUser);

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            selectedTheme = result.ToString();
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

        private void ApplyThemeToBookmarksForm()
        {
            switch (selectedTheme)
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

            foreach (Control control in this.Controls)
            {
                UpdateControlTheme(control, selectedTheme);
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


        private void SetupForm()
        {
            this.Text = "Bookmarks";
            this.Size = new Size(600, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label bookmarksLabel = new Label
            {
                Text = "Bookmarks",
                Font = new Font("Arial", 24, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.None
            };

            bookmarksLabel.Location = new Point( (this.ClientSize.Width - bookmarksLabel.Width) / 2,20);
            this.Controls.Add(bookmarksLabel);

            TextBox searchBox = new TextBox
            {
              Location = new Point(50,110),  
                Size = new Size(500, 30),
                Font = new Font("Arial", 12),
                Text = "Search for bookmarks...",
                ForeColor = Color.Gray,
                Name = "searchBox"
            };
            searchBox.Enter += (s, e) =>
            {
                if (searchBox.Text == "Search for bookmarks...")
                {
                    searchBox.Text = "";
                    searchBox.ForeColor = Color.Black;
                }
            };
            searchBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    searchBox.Text = "Search for bookmarks...";
                    searchBox.ForeColor = Color.Gray;
                }
            };
            searchBox.TextChanged += (s, e) =>
            {
                FilterBookmarks(searchBox.Text);
            };
            this.Controls.Add(searchBox);

            Button searchButton = new Button
            {
                Location = new Point(550,110),
                Size = new Size(40, 30),
                Text = "🔍"
            };
            searchButton.Click += (s, e) => FilterBookmarks(searchBox.Text);
            this.Controls.Add(searchButton);

            Panel bookmarksContainer = new Panel
            {
                Location = new Point(50, 160),
                Size = new Size(500, 400),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "bookmarksContainer"
            };
            this.Controls.Add(bookmarksContainer);
        }





        public void LoadBookmarksFromDatabase()
        {
            bookmarks.Clear();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT UB.BookmarkID, T.TechID, T.Name, T.ShortDescription, UB.BookmarkDate
                FROM UserBookmarks UB
                JOIN Technology T ON UB.TechID = T.TechID
                WHERE UB.UserName = @UserName
                ORDER BY UB.BookmarkDate DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", currentUser);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BookmarkItem bookmark = new BookmarkItem
                                {
                                    Id = Convert.ToInt32(reader["BookmarkID"]),
                                    TechId = Convert.ToInt32(reader["TechID"]),
                                    Title = reader["Name"].ToString(),
                                    Description = reader["ShortDescription"].ToString(),
                                    BookmarkedAt = Convert.ToDateTime(reader["BookmarkDate"])
                                };

                                bookmarks.Add(bookmark);
                            }
                        }
                    }
                }

                // Update UI
                Panel container = (Panel)this.Controls["bookmarksContainer"];
                container.Controls.Clear();

                int y = 10;
                foreach (var bookmark in bookmarks)
                {
                    Panel panel = new Panel
                    {
                        Size = new Size(480, 130),
                        Location = new Point(10, y),
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = Color.LightGray
                    };

                    Label titleLabel = new Label
                    {
                        Text = bookmark.Title,
                        Font = new Font("Arial", 12, FontStyle.Bold),
                        Location = new Point(10, 10),
                        Size = new Size(300, 20)
                    };
                    panel.Controls.Add(titleLabel);

                    Label descLabel = new Label
                    {
                        Text = bookmark.Description,
                        Location = new Point(10, 40),
                        Size = new Size(400, 40),
                        Font = new Font("Arial", 9)
                    };
                    panel.Controls.Add(descLabel);

                    Button deleteButton = new Button
                    {
                        Text = "✕",
                        ForeColor = Color.Red,
                        BackColor = Color.White,
                        Size = new Size(25, 25),
                        Location = new Point(440, 10),
                        FlatStyle = FlatStyle.Flat,
                        Tag = bookmark.Id
                    };
                    deleteButton.Click += DeleteBookmark_Click;
                    panel.Controls.Add(deleteButton);

                    Button openButton = new Button
                    {
                        Text = "Open Page",
                        Size = new Size(100, 30),
                        Location = new Point(360, 85),
                        BackColor = Color.LightBlue,
                        Font = new Font("Arial", 9, FontStyle.Bold),
                        Tag = bookmark
                    };
                    openButton.Click += async (s, e) =>
                    {
                        BookmarkItem b = (BookmarkItem)((Button)s).Tag;
                        string description = await GetTechnologyDescription(b.Title);
                        SearchResult resultForm = new SearchResult(b.Title, description);
                        resultForm.Show();
                        this.Hide();
                        resultForm.FormClosed += (s2, e2) => this.Show();
                    };
                    panel.Controls.Add(openButton);

                    container.Controls.Add(panel);
                    y += panel.Height + 10;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bookmarks: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteBookmark_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                int bookmarkId = (int)btn.Tag;
                Debug.WriteLine($"DeleteBookmark_Click called with ID: {bookmarkId}");

                // Confirm deletion
                DialogResult result = MessageBox.Show($"Are you sure you want to remove this bookmark?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (RemoveBookmark(bookmarkId))
                    {
                        // Reload the bookmarks after deletion
                        LoadBookmarksFromDatabase();
                        MessageBox.Show("Bookmark successfully removed.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to remove bookmark. Please try again.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }




        // Keep only one implementation of DisplayBookmarks
        private void DisplayBookmarks(List<BookmarkItem> items)
        {
            Panel container = (Panel)this.Controls["bookmarksContainer"];
            container.Controls.Clear();

            int y = 10;
            foreach (var bookmark in items)
            {
                Panel bookmarkPanel = CreateBookmarkPanel(bookmark, y);
                container.Controls.Add(bookmarkPanel);
                y += bookmarkPanel.Height + 10;
            }
        }

        private Panel CreateBookmarkPanel(BookmarkItem bookmark, int yPosition)
        {
            Panel panel = new Panel
            {
                Size = new Size(480, 130),
                Location = new Point(10, yPosition),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray,
                Tag = bookmark
            };

            Label titleLabel = new Label
            {
                Text = bookmark.Title,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(300, 20)
            };
            panel.Controls.Add(titleLabel);

            Button minimizeBtn = new Button
            {
                Text = "—",
                Size = new Size(25, 25),
                Location = new Point(panel.Width - 90, 10),
                FlatStyle = FlatStyle.Flat
            };
            panel.Controls.Add(minimizeBtn);

            Button maximizeBtn = new Button
            {
                Text = "□",
                Size = new Size(25, 25),
                Location = new Point(panel.Width - 60, 10),
                FlatStyle = FlatStyle.Flat
            };
            panel.Controls.Add(maximizeBtn);

            Button closeBtn = new Button
            {
                Text = "✕",
                Size = new Size(25, 25),
                Location = new Point(panel.Width - 30, 10),
                FlatStyle = FlatStyle.Flat,
                Name = "closeButton",
                Tag = bookmark.Id  // Store the bookmark ID directly in the Tag
            };

            // Use the same DeleteBookmark_Click method for consistency
            closeBtn.Click += DeleteBookmark_Click;
            panel.Controls.Add(closeBtn);

            PictureBox warningIcon = new PictureBox
            {
                Size = new Size(40, 40),
                Location = new Point(20, 50),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            panel.Controls.Add(warningIcon);

            Label descLabel = new Label
            {
                Text = bookmark.Description,
                Location = new Point(80, 50),
                Size = new Size(350, 40),
                Font = new Font("Arial", 9)
            };
            panel.Controls.Add(descLabel);

            Button jumpButton = new Button
            {
                Text = "Open Page",
                Size = new Size(120, 30),
                Location = new Point(panel.Width - 150, 90),
                BackColor = Color.LightBlue,
                ForeColor = Color.Black,
                Font = new Font("Arial", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Name = "jumpButton",
                Tag = bookmark
            };

            jumpButton.Click += async (s, e) =>
            {
                BookmarkItem clickedBookmark = (BookmarkItem)((Button)s).Tag;
                Debug.WriteLine($"Jump button clicked for TechID: {clickedBookmark.TechId}, Title: {clickedBookmark.Title}");
                await OpenTechnologyPageAsync(clickedBookmark.Title, clickedBookmark.TechId);
            };
            panel.Controls.Add(jumpButton);

            return panel;
        }
       

        private async Task OpenTechnologyPageAsync(string techName, int techId)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                string description = await GetTechnologyDescription(techName);

                SearchResult resultForm = new SearchResult(techName, description);


                resultForm.Show();

                this.Hide();

                resultForm.FormClosed += (s, e) =>
                {
                    this.Show();
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening technology page: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

       
        private async Task<string> GetTechnologyDescription(string techName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"
                SELECT WD.FullDescription
                FROM WikiDescriptions WD
                JOIN Technology T ON WD.TechID = T.TechID
                WHERE T.Name = @Name";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", techName);
                        object result = await command.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }
                }

                // Fallback to Wikipedia if not found in database
                return await FetchWikipediaSummary(techName);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting technology description: {ex.Message}");
                return "Error fetching description: " + ex.Message;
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
                       
                        return await GetTechnologyDescriptionFromDatabase(term);
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Error fetching data: {ex.Message}";
            }
        }

       
        private async Task<string> GetTechnologyDescriptionFromDatabase(string techName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"
                    SELECT WD.FullDescription
                    FROM WikiDescriptions WD
                    JOIN Technology T ON WD.TechID = T.TechID
                    WHERE T.Name = @Name";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", techName);
                        object result = await command.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                        else
                        {
                            return $"Information about {techName} is currently unavailable.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Database error: {ex.Message}";
            }
        }

        private void FilterBookmarks(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search for bookmarks...")
            {
                DisplayBookmarks(bookmarks);
                return;
            }

            var filteredBookmarks = bookmarks
                .Where(b => b.Title.ToLower().Contains(searchText.ToLower()) ||
                           b.Description.ToLower().Contains(searchText.ToLower()))
                .ToList();

            DisplayBookmarks(filteredBookmarks);
        }


        private bool RemoveBookmark(int bookmarkId)
        {
            Debug.WriteLine($"Attempting to remove bookmark ID: {bookmarkId} for user: {currentUser}");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Debug: Show all bookmarks before deletion
                    Debug.WriteLine("Current bookmarks in database:");
                    using (var cmd = new SqlCommand("SELECT BookmarkID, TechID FROM UserBookmarks WHERE UserName = @UserName", connection))
                    {
                        cmd.Parameters.AddWithValue("@UserName", currentUser);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Debug.WriteLine($"- ID: {reader["BookmarkID"]}, TechID: {reader["TechID"]}");
                            }
                        }
                    }

                    // Proceed with deletion
                    string deleteQuery = "DELETE FROM UserBookmarks WHERE BookmarkID = @BookmarkID AND UserName = @UserName";
                    using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@BookmarkID", bookmarkId);
                        command.Parameters.AddWithValue("@UserName", currentUser);

                        int rowsAffected = command.ExecuteNonQuery();
                        Debug.WriteLine($"Rows affected: {rowsAffected}");

                        if (rowsAffected > 0)
                        {
                            // Verify deletion
                            var verifyCmd = new SqlCommand("SELECT COUNT(*) FROM UserBookmarks WHERE BookmarkID = @BookmarkID", connection);
                            verifyCmd.Parameters.AddWithValue("@BookmarkID", bookmarkId);
                            int remaining = (int)verifyCmd.ExecuteScalar();
                            Debug.WriteLine($"Bookmarks with this ID after deletion: {remaining}");

                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DELETE ERROR: {ex.ToString()}");
                MessageBox.Show($"Error removing bookmark: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        //private bool RemoveBookmark(int bookmarkId)
        //{
        //    try
        //    {
        //        Debug.WriteLine($"RemoveBookmark called with ID: {bookmarkId}");

        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            connection.Open();
        //            string query = "DELETE FROM UserBookmarks WHERE BookmarkID = @BookmarkID AND UserName = @UserName";

        //            using (SqlCommand command = new SqlCommand(query, connection))
        //            {
        //                command.Parameters.AddWithValue("@BookmarkID", bookmarkId);
        //                command.Parameters.AddWithValue("@UserName", currentUser);

        //                int rowsAffected = command.ExecuteNonQuery();
        //                Debug.WriteLine($"Rows affected by delete: {rowsAffected}");

        //                return rowsAffected > 0;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"Error in RemoveBookmark: {ex.Message}");
        //        MessageBox.Show($"Error removing bookmark: {ex.Message}",
        //            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }
        //}


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

           
        }
    }

    public class BookmarkItem
    {
        public int Id { get; set; }
        public int TechId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime BookmarkedAt { get; set; }
    }
}

