using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Technology_Encyclopedia
{
    public partial class art_works : Form
    {
        private Panel mainPanel;
        private VScrollBar scrollBar;
        private const int ImageWidth = 700;  // Reduced from 846
        private const int ImageHeight = 450; // Reduced from 575
        private const int ImagePadding = 15;  // Reduced padding
        private const int FormWidth = 730;   // Reduced form width
        private const int FormHeight = 500;  // Reduced form height
        private const int ScrollExtraSpace = 220;  // Additional space for scrolling

        public art_works()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Smooth rendering
            InitializeGallery();
            LoadImagesFromResources();
            this.KeyPreview = true; // Enable keyboard events

        }
        private void InitializeGallery()
        {
            // Set form properties
            this.Text = "Technology Art Gallery";
            this.ClientSize = new Size(FormWidth, FormHeight);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Calculate total content height with extra space
            int totalContentHeight = (ImageHeight + ImagePadding) * 5 + ScrollExtraSpace *2;

           

            // Create main panel with double buffering
            mainPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(ImageWidth, totalContentHeight),
                AutoScroll = false,
                BackColor = Color.Black,
            };

            // Configure optimized scrollbar
            scrollBar = new VScrollBar
            {
                Dock = DockStyle.Right,
                Width = 17, // Slimmer scrollbar
                Minimum = 0,
                Maximum = Math.Max(0, totalContentHeight - this.ClientSize.Height),
                LargeChange = ImageHeight, // Better scrolling increments
                SmallChange = ImageHeight / 2
            };
            scrollBar.Scroll += ScrollBar_Scroll;

            this.Controls.Add(mainPanel);
            this.Controls.Add(scrollBar);
            // Handle keyboard events
            this.KeyDown += ArtWorks_KeyDown;
        }

        private void ArtWorks_KeyDown(object sender, KeyEventArgs e)
        {

            // Handle keyboard navigation
            switch (e.KeyCode)
            {
                case Keys.Down:
                    scrollBar.Value = Math.Min(scrollBar.Value + scrollBar.SmallChange, scrollBar.Maximum);
                    break;
                case Keys.Up:
                    scrollBar.Value = Math.Max(scrollBar.Value - scrollBar.SmallChange, scrollBar.Minimum);
                    break;
                case Keys.PageDown:
                    scrollBar.Value = Math.Min(scrollBar.Value + scrollBar.LargeChange, scrollBar.Maximum);
                    break;
                case Keys.PageUp:
                    scrollBar.Value = Math.Max(scrollBar.Value - scrollBar.LargeChange, scrollBar.Minimum);
                    break;
                case Keys.Home:
                    scrollBar.Value = scrollBar.Minimum;
                    break;
                case Keys.End:
                    scrollBar.Value = scrollBar.Maximum;
                    break;
            }
            mainPanel.Top = -scrollBar.Value;
        }
        private void ScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            mainPanel.Top = -scrollBar.Value;
        }
        private void LoadImagesFromResources()
        {
            mainPanel.SuspendLayout(); // Suspend layout for faster loading

            for (int i = 1; i <= 5; i++)
            {
                var pictureBox = new PictureBox
                {
                    Size = new Size(ImageWidth, ImageHeight),
                    Location = new Point(0, (i - 1) * (ImageHeight + ImagePadding)),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.White
                };

                try
                {
                    pictureBox.Image = (Image)Properties.Resources.ResourceManager.GetObject($"image{i}");
                }
                catch
                {
                    pictureBox.Image = CreatePlaceholderImage($"Image {i}");
                }

                mainPanel.Controls.Add(pictureBox);
            }

            mainPanel.ResumeLayout(); // Resume layout after all images added
        }

        private Image CreatePlaceholderImage(string message)
        {
            Bitmap bmp = new Bitmap(ImageWidth, ImageHeight);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                using (Font font = new Font("Arial", 24))
                using (StringFormat sf = new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString(message, font, Brushes.Black,
                               new RectangleF(0, 0, ImageWidth, ImageHeight), sf);
                }
            }
            return bmp;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (scrollBar != null && mainPanel != null)
            {
                // Increased maximum scroll range
                scrollBar.Maximum = Math.Max(0, mainPanel.Height - this.ClientSize.Height + ScrollExtraSpace);
                scrollBar.LargeChange = this.ClientSize.Height;

                if (scrollBar.Value > scrollBar.Maximum)
                {
                    scrollBar.Value = scrollBar.Maximum;
                    mainPanel.Top = -scrollBar.Value;
                }
            }
        }
    }
}
