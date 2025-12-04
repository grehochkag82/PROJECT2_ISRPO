using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PROJECT2
{
    public partial class Form1 : Form
    {
        private List<Image> selectedImages = new List<Image>();
        private List<ImagePosition> imagePositions = new List<ImagePosition>();
        private ImagePosition selectedImage = null;
        private bool isDragging = false;
        private Point dragStartPoint;

        private Color backgroundColor = Color.White;
        private int collageWidth = 800;
        private int collageHeight = 600;
        private int borderThickness = 5;
        private Color borderColor = Color.Black;

        private Dictionary<string, Point> collageTemplates = new Dictionary<string, Point>
        {
            {"2 фото (рядом)", new Point(2, 1)},
            {"2 фото (столбик)", new Point(1, 2)},
            {"4 фото (квадрат)", new Point(2, 2)},
            {"6 фото (2x3)", new Point(2, 3)},
            {"6 фото (3x2)", new Point(3, 2)},
            {"9 фото (3x3)", new Point(3, 3)},
            {"Свободный режим", new Point(0, 0)}
        };

        public Form1()
        {
            InitializeComponent();
            InitializeCollageTemplates();
            UpdateImageCount();
        }

        private void InitializeCollageTemplates()
        {
            cbTemplate.Items.Clear();
            foreach (var template in collageTemplates.Keys)
            {
                cbTemplate.Items.Add(template);
            }
            cbTemplate.SelectedIndex = 0;
        }

        private void btnLoadImages_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Multiselect = true;
                openFileDialog.Title = "Выберите изображения для коллажа";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImages.Clear();
                    lstImages.Items.Clear();

                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        try
                        {
                            Image img = Image.FromFile(filePath);
                            selectedImages.Add(img);
                            lstImages.Items.Add(Path.GetFileName(filePath));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка загрузки {filePath}: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    UpdateImageCount();
                    AutoArrangeImages();
                }
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            selectedImages.Clear();
            imagePositions.Clear();
            lstImages.Items.Clear();
            pbPreview.Image = null;
            UpdateImageCount();
            pbPreview.Invalidate();
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (lstImages.SelectedIndex >= 0 && lstImages.SelectedIndex < selectedImages.Count)
            {
                selectedImages.RemoveAt(lstImages.SelectedIndex);
                lstImages.Items.RemoveAt(lstImages.SelectedIndex);
                UpdateImageCount();
                AutoArrangeImages();
            }
        }

        private void AutoArrangeImages()
        {
            if (selectedImages.Count == 0) return;

            string selectedTemplate = cbTemplate.SelectedItem?.ToString();
            if (selectedTemplate == null || selectedTemplate == "Свободный режим")
            {
                return;
            }

            imagePositions.Clear();

            Point template = collageTemplates[selectedTemplate];
            int cols = template.X;
            int rows = template.Y;

            int maxCells = cols * rows;
            int cellsToUse = Math.Min(selectedImages.Count, maxCells);

            if (selectedTemplate == "2 фото (рядом)" || selectedTemplate == "2 фото (столбик)")
            {
            }
            else
            {
                cols = (int)Math.Ceiling(Math.Sqrt(cellsToUse));
                rows = (int)Math.Ceiling((double)cellsToUse / cols);
            }

            int cellWidth = collageWidth / cols;
            int cellHeight = collageHeight / rows;

            for (int i = 0; i < cellsToUse; i++)
            {
                int row = i / cols;
                int col = i % cols;

                int x = col * cellWidth + borderThickness;
                int y = row * cellHeight + borderThickness;
                int width = cellWidth - (2 * borderThickness);
                int height = cellHeight - (2 * borderThickness);

                imagePositions.Add(new ImagePosition
                {
                    Image = selectedImages[i],
                    Rectangle = new Rectangle(x, y, width, height),
                    Rotation = 0,
                    IsSelected = false
                });
            }

            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (selectedImages.Count == 0)
            {
                pbPreview.Image = null;
                return;
            }

            Bitmap collage = new Bitmap(collageWidth, collageHeight);
            using (Graphics g = Graphics.FromImage(collage))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                using (Brush bgBrush = new SolidBrush(backgroundColor))
                {
                    g.FillRectangle(bgBrush, 0, 0, collageWidth, collageHeight);
                }

                foreach (var imgPos in imagePositions)
                {
                    DrawImageWithBorder(g, imgPos);
                }
            }

            pbPreview.Image = collage;
        }

        private void DrawImageWithBorder(Graphics g, ImagePosition imgPos)
        {
            Rectangle rect = imgPos.Rectangle;

            if (borderThickness > 0)
            {
                using (Pen borderPen = new Pen(borderColor, borderThickness))
                {
                    Rectangle borderRect = new Rectangle(
                        rect.X - borderThickness / 2,
                        rect.Y - borderThickness / 2,
                        rect.Width + borderThickness,
                        rect.Height + borderThickness);
                    g.DrawRectangle(borderPen, borderRect);
                }
            }

            GraphicsState state = g.Save();

            if (imgPos.Rotation != 0)
            {
                PointF center = new PointF(
                    rect.X + rect.Width / 2f,
                    rect.Y + rect.Height / 2f);
                g.TranslateTransform(center.X, center.Y);
                g.RotateTransform(imgPos.Rotation);
                g.TranslateTransform(-center.X, -center.Y);
            }

            g.DrawImage(imgPos.Image, rect);
            g.Restore(state);

            if (imgPos.IsSelected)
            {
                using (Pen selectionPen = new Pen(Color.Red, 2) { DashStyle = DashStyle.Dash })
                {
                    g.DrawRectangle(selectionPen, rect);
                    int markerSize = 8;
                    Rectangle[] markers = new Rectangle[]
                    {
                        new Rectangle(rect.Left - markerSize/2, rect.Top - markerSize/2, markerSize, markerSize),
                        new Rectangle(rect.Right - markerSize/2, rect.Top - markerSize/2, markerSize, markerSize),
                        new Rectangle(rect.Left - markerSize/2, rect.Bottom - markerSize/2, markerSize, markerSize),
                        new Rectangle(rect.Right - markerSize/2, rect.Bottom - markerSize/2, markerSize, markerSize)
                    };

                    using (Brush markerBrush = new SolidBrush(Color.Blue))
                    {
                        foreach (var marker in markers)
                        {
                            g.FillRectangle(markerBrush, marker);
                        }
                    }
                }
            }
        }

        private void pbPreview_MouseDown(object sender, MouseEventArgs e)
        {
            selectedImage = null;
            foreach (var imgPos in imagePositions)
            {
                if (imgPos.Rectangle.Contains(e.Location))
                {
                    selectedImage = imgPos;
                    imgPos.IsSelected = true;
                    isDragging = true;
                    dragStartPoint = e.Location;
                    foreach (var other in imagePositions)
                    {
                        if (other != imgPos) other.IsSelected = false;
                    }

                    pbPreview.Invalidate();
                    return;
                }
            }

            foreach (var imgPos in imagePositions)
            {
                imgPos.IsSelected = false;
            }
            pbPreview.Invalidate();
        }

        private void pbPreview_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && selectedImage != null)
            {
                int dx = e.X - dragStartPoint.X;
                int dy = e.Y - dragStartPoint.Y;

                selectedImage.Rectangle = new Rectangle(
                    selectedImage.Rectangle.X + dx,
                    selectedImage.Rectangle.Y + dy,
                    selectedImage.Rectangle.Width,
                    selectedImage.Rectangle.Height);

                dragStartPoint = e.Location;
                pbPreview.Invalidate();
            }
        }

        private void pbPreview_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void btnSaveCollage_Click(object sender, EventArgs e)
        {
            if (pbPreview.Image == null)
            {
                MessageBox.Show("Нет изображения для сохранения!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";
                saveDialog.Title = "Сохранить коллаж";
                saveDialog.FileName = $"collage_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ImageFormat format = ImageFormat.Jpeg;
                        switch (Path.GetExtension(saveDialog.FileName).ToLower())
                        {
                            case ".png":
                                format = ImageFormat.Png;
                                break;
                            case ".bmp":
                                format = ImageFormat.Bmp;
                                break;
                        }

                        pbPreview.Image.Save(saveDialog.FileName, format);
                        MessageBox.Show("Коллаж успешно сохранен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnChangeBgColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = backgroundColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    backgroundColor = colorDialog.Color;
                    btnChangeBgColor.BackColor = backgroundColor;
                    UpdatePreview();
                }
            }
        }

        private void btnChangeBorderColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = borderColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    borderColor = colorDialog.Color;
                    btnChangeBorderColor.BackColor = borderColor;
                    UpdatePreview();
                }
            }
        }

        private void numBorderThickness_ValueChanged(object sender, EventArgs e)
        {
            borderThickness = (int)numBorderThickness.Value;
            UpdatePreview();
        }

        private void cbTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            AutoArrangeImages();
        }

        private void btnAddText_Click(object sender, EventArgs e)
        {
            if (pbPreview.Image == null) return;

            string text = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите текст для добавления на коллаж:");

            if (!string.IsNullOrEmpty(text))
            {
                using (FontDialog fontDialog = new FontDialog())
                {
                    if (fontDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (ColorDialog colorDialog = new ColorDialog())
                        {
                            if (colorDialog.ShowDialog() == DialogResult.OK)
                            {
                                Bitmap newCollage = new Bitmap(pbPreview.Image);
                                using (Graphics g = Graphics.FromImage(newCollage))
                                {
                                    g.SmoothingMode = SmoothingMode.HighQuality;

                                    using (Brush textBrush = new SolidBrush(colorDialog.Color))
                                    using (StringFormat format = new StringFormat())
                                    {
                                        format.Alignment = StringAlignment.Center;
                                        format.LineAlignment = StringAlignment.Center;

                                        RectangleF textRect = new RectangleF(0, 0, collageWidth, 50);
                                        g.DrawString(text, fontDialog.Font, textBrush, textRect, format);
                                    }
                                }

                                pbPreview.Image = newCollage;
                            }
                        }
                    }
                }
            }
        }

        private void UpdateImageCount()
        {
            lblImageCount.Text = $"Изображений: {selectedImages.Count}";
            btnSaveCollage.Enabled = selectedImages.Count > 0;
        }
    }

    public class ImagePosition
    {
        public Image Image { get; set; }
        public Rectangle Rectangle { get; set; }
        public float Rotation { get; set; }
        public bool IsSelected { get; set; }
    }
}