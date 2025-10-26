using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Technology_Encyclopedia
{
    public partial class ThemesForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-PAJM8LL\\SQLEXPRESS;Initial Catalog=TechnopaediaDB;Integrated Security=True";
        private string selectedTheme = "Default";
        private string currentUser = "DefaultUser"; 
        public ThemesForm()
        {
            InitializeComponent();
        }

        private void ThemesForm_Load(object sender, EventArgs e)
        {
            SetupForm();
            LoadCurrentTheme();
        }

        private void SetupForm()
        {
           
            this.Text = "Themes";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Created header label
            Label headerLabel = new Label
            {
                Text = "Choose a Theme",
                Font = new Font("Arial", 20, FontStyle.Bold),
                Location = new Point(200, 30),
                AutoSize = true
            };
            this.Controls.Add(headerLabel);

            // options for themses
            CreateThemeOption("Default", "Classic style with light background", new Point(50, 100));
            CreateThemeOption("Dark Mode", "Dark background with light text", new Point(50, 180));
            CreateThemeOption("High Contrast", "Maximum readability", new Point(50, 260));
            CreateThemeOption("Blue Theme", "Calming blue color scheme", new Point(50, 340));

           
            Button applyButton = new Button
            {
                Text = "Apply Theme",
                Size = new Size(150, 40),
                Location = new Point(220, 420),
                Font = new Font("Arial", 12),
                BackColor = Color.LightBlue
            };
            applyButton.Click += ApplyButton_Click;
            this.Controls.Add(applyButton);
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
                            UpdateRadioButtons();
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

        private void UpdateRadioButtons()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Panel panel)
                {
                    foreach (Control panelControl in panel.Controls)
                    {
                        if (panelControl is RadioButton radioButton)
                        {
                            radioButton.Checked = (radioButton.Text == selectedTheme);
                        }
                    }
                }
            }
        }

        private void CreateThemeOption(string themeName, string description, Point location)
        {
            Panel panel = new Panel
            {
                Size = new Size(500, 60),
                Location = location,
                BorderStyle = BorderStyle.FixedSingle
            };

            RadioButton radioButton = new RadioButton
            {
                Text = themeName,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(20, 10),
                Size = new Size(150, 20),
                Checked = themeName == selectedTheme
            };
            radioButton.CheckedChanged += (s, e) =>
            {
                if (radioButton.Checked)
                {
                    selectedTheme = themeName;
                }
            };

            Label descLabel = new Label
            {
                Text = description,
                Font = new Font("Arial", 10),
                Location = new Point(40, 35),
                Size = new Size(400, 20),
                ForeColor = Color.Gray
            };

            
            Panel previewPanel = new Panel
            {
                Size = new Size(40, 40),
                Location = new Point(440, 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            
            switch (themeName)
            {
                case "Default":
                    previewPanel.BackColor = SystemColors.ControlLightLight;
                    break;
                case "Dark Mode":
                    previewPanel.BackColor = Color.DarkGray;
                    break;
                case "High Contrast":
                    previewPanel.BackColor = Color.Black;
                    break;
                case "Blue Theme":
                    previewPanel.BackColor = Color.LightBlue;
                    break;
            }

            panel.Controls.Add(radioButton);
            panel.Controls.Add(descLabel);
            panel.Controls.Add(previewPanel);
            this.Controls.Add(panel);
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            SaveThemeToDatabase();
            ApplyThemeToMainForm();
        }

        private void SaveThemeToDatabase()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO Themes (UserName, SelectedTheme, UpdatedAt)
                        VALUES (@UserName, @SelectedTheme, GETDATE())";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", currentUser);
                        command.Parameters.AddWithValue("@SelectedTheme", selectedTheme);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"{selectedTheme} theme has been saved and applied!",
                                "Theme Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Failed to save theme.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving theme: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyThemeToMainForm()
        {
            
            Form mainForm = Application.OpenForms["Form1"];

            if (mainForm != null)
            {
                switch (selectedTheme)
                {
                    case "Default":
                        mainForm.BackColor = SystemColors.ControlLightLight;
                        mainForm.ForeColor = SystemColors.ControlText;
                        break;
                    case "Dark Mode":
                        mainForm.BackColor = Color.FromArgb(50, 50, 50);
                        mainForm.ForeColor = Color.White;
                        break;
                    case "High Contrast":
                        mainForm.BackColor = Color.Black;
                        mainForm.ForeColor = Color.White;
                        break;
                    case "Blue Theme":
                        mainForm.BackColor = Color.AliceBlue;
                        mainForm.ForeColor = Color.Navy;
                        break;
                }

                
                foreach (Control control in mainForm.Controls)
                {
                    UpdateControlTheme(control, selectedTheme);
                }
            }
        }

        private void UpdateControlTheme(Control control, string theme)
        {
            
            switch (theme)
            {
                case "Default":
                    control.BackColor = SystemColors.ControlLightLight;
                    control.ForeColor = SystemColors.ControlText;
                    if (control is Button btn)
                    {
                        btn.BackColor = SystemColors.Control;
                    }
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
    }
}


    

