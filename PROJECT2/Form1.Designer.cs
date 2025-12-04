namespace PROJECT2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLoadImages;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnSaveCollage;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.ListBox lstImages;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Label lblImageCount;
        private System.Windows.Forms.ComboBox cbTemplate;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.GroupBox gbImages;
        private System.Windows.Forms.GroupBox gbSettings;
        private System.Windows.Forms.Button btnChangeBgColor;
        private System.Windows.Forms.Button btnChangeBorderColor;
        private System.Windows.Forms.NumericUpDown numBorderThickness;
        private System.Windows.Forms.Label lblBorder;
        private System.Windows.Forms.Button btnAddText;
        private System.Windows.Forms.GroupBox gbTools;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnLoadImages = new Button();
            btnClearAll = new Button();
            btnSaveCollage = new Button();
            pbPreview = new PictureBox();
            lstImages = new ListBox();
            btnRemoveSelected = new Button();
            lblImageCount = new Label();
            cbTemplate = new ComboBox();
            lblTemplate = new Label();
            gbImages = new GroupBox();
            gbSettings = new GroupBox();
            btnAddText = new Button();
            lblBorder = new Label();
            numBorderThickness = new NumericUpDown();
            btnChangeBorderColor = new Button();
            btnChangeBgColor = new Button();
            gbTools = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pbPreview).BeginInit();
            gbImages.SuspendLayout();
            gbSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBorderThickness).BeginInit();
            gbTools.SuspendLayout();
            SuspendLayout();
            // 
            // btnLoadImages
            // 
            btnLoadImages.Location = new Point(12, 15);
            btnLoadImages.Margin = new Padding(3, 4, 3, 4);
            btnLoadImages.Name = "btnLoadImages";
            btnLoadImages.Size = new Size(150, 50);
            btnLoadImages.TabIndex = 0;
            btnLoadImages.Text = "Загрузить изображения";
            btnLoadImages.UseVisualStyleBackColor = true;
            btnLoadImages.Click += btnLoadImages_Click;
            // 
            // btnClearAll
            // 
            btnClearAll.Location = new Point(168, 15);
            btnClearAll.Margin = new Padding(3, 4, 3, 4);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(150, 50);
            btnClearAll.TabIndex = 1;
            btnClearAll.Text = "Очистить все";
            btnClearAll.UseVisualStyleBackColor = true;
            btnClearAll.Click += btnClearAll_Click;
            // 
            // btnSaveCollage
            // 
            btnSaveCollage.Enabled = false;
            btnSaveCollage.Location = new Point(324, 15);
            btnSaveCollage.Margin = new Padding(3, 4, 3, 4);
            btnSaveCollage.Name = "btnSaveCollage";
            btnSaveCollage.Size = new Size(150, 50);
            btnSaveCollage.TabIndex = 2;
            btnSaveCollage.Text = "Сохранить коллаж";
            btnSaveCollage.UseVisualStyleBackColor = true;
            btnSaveCollage.Click += btnSaveCollage_Click;
            // 
            // pbPreview
            // 
            pbPreview.BorderStyle = BorderStyle.FixedSingle;
            pbPreview.Location = new Point(480, 15);
            pbPreview.Margin = new Padding(3, 4, 3, 4);
            pbPreview.Name = "pbPreview";
            pbPreview.Size = new Size(1042, 675);
            pbPreview.TabIndex = 3;
            pbPreview.TabStop = false;
            pbPreview.MouseDown += pbPreview_MouseDown;
            pbPreview.MouseMove += pbPreview_MouseMove;
            pbPreview.MouseUp += pbPreview_MouseUp;
            // 
            // lstImages
            // 
            lstImages.FormattingEnabled = true;
            lstImages.Location = new Point(6, 26);
            lstImages.Margin = new Padding(3, 4, 3, 4);
            lstImages.Name = "lstImages";
            lstImages.Size = new Size(288, 224);
            lstImages.TabIndex = 4;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(6, 259);
            btnRemoveSelected.Margin = new Padding(3, 4, 3, 4);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(150, 38);
            btnRemoveSelected.TabIndex = 5;
            btnRemoveSelected.Text = "Удалить выбранное";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // lblImageCount
            // 
            lblImageCount.AutoSize = true;
            lblImageCount.Location = new Point(162, 268);
            lblImageCount.Name = "lblImageCount";
            lblImageCount.Size = new Size(123, 20);
            lblImageCount.TabIndex = 6;
            lblImageCount.Text = "Изображений: 0";
            // 
            // cbTemplate
            // 
            cbTemplate.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTemplate.FormattingEnabled = true;
            cbTemplate.Location = new Point(6, 62);
            cbTemplate.Margin = new Padding(3, 4, 3, 4);
            cbTemplate.Name = "cbTemplate";
            cbTemplate.Size = new Size(288, 28);
            cbTemplate.TabIndex = 7;
            cbTemplate.SelectedIndexChanged += cbTemplate_SelectedIndexChanged;
            // 
            // lblTemplate
            // 
            lblTemplate.AutoSize = true;
            lblTemplate.Location = new Point(6, 39);
            lblTemplate.Name = "lblTemplate";
            lblTemplate.Size = new Size(69, 20);
            lblTemplate.TabIndex = 8;
            lblTemplate.Text = "Шаблон:";
            // 
            // gbImages
            // 
            gbImages.Controls.Add(lstImages);
            gbImages.Controls.Add(btnRemoveSelected);
            gbImages.Controls.Add(lblImageCount);
            gbImages.Location = new Point(12, 72);
            gbImages.Margin = new Padding(3, 4, 3, 4);
            gbImages.Name = "gbImages";
            gbImages.Padding = new Padding(3, 4, 3, 4);
            gbImages.Size = new Size(339, 312);
            gbImages.TabIndex = 9;
            gbImages.TabStop = false;
            gbImages.Text = "Загруженные изображения";
            // 
            // gbSettings
            // 
            gbSettings.Controls.Add(lblTemplate);
            gbSettings.Controls.Add(cbTemplate);
            gbSettings.Location = new Point(12, 392);
            gbSettings.Margin = new Padding(3, 4, 3, 4);
            gbSettings.Name = "gbSettings";
            gbSettings.Padding = new Padding(3, 4, 3, 4);
            gbSettings.Size = new Size(339, 112);
            gbSettings.TabIndex = 10;
            gbSettings.TabStop = false;
            gbSettings.Text = "Настройки шаблона";
            // 
            // btnAddText
            // 
            btnAddText.Location = new Point(6, 26);
            btnAddText.Margin = new Padding(3, 4, 3, 4);
            btnAddText.Name = "btnAddText";
            btnAddText.Size = new Size(150, 50);
            btnAddText.TabIndex = 11;
            btnAddText.Text = "Добавить текст";
            btnAddText.UseVisualStyleBackColor = true;
            btnAddText.Click += btnAddText_Click;
            // 
            // lblBorder
            // 
            lblBorder.AutoSize = true;
            lblBorder.Location = new Point(6, 89);
            lblBorder.Name = "lblBorder";
            lblBorder.Size = new Size(123, 20);
            lblBorder.TabIndex = 12;
            lblBorder.Text = "Толщина рамки:";
            // 
            // numBorderThickness
            // 
            numBorderThickness.Location = new Point(135, 87);
            numBorderThickness.Margin = new Padding(3, 4, 3, 4);
            numBorderThickness.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numBorderThickness.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numBorderThickness.Name = "numBorderThickness";
            numBorderThickness.Size = new Size(49, 27);
            numBorderThickness.TabIndex = 13;
            numBorderThickness.Value = new decimal(new int[] { 5, 0, 0, 0 });
            numBorderThickness.ValueChanged += numBorderThickness_ValueChanged;
            // 
            // btnChangeBorderColor
            // 
            btnChangeBorderColor.BackColor = Color.Black;
            btnChangeBorderColor.ForeColor = Color.White;
            btnChangeBorderColor.Location = new Point(207, 80);
            btnChangeBorderColor.Margin = new Padding(3, 4, 3, 4);
            btnChangeBorderColor.Name = "btnChangeBorderColor";
            btnChangeBorderColor.Size = new Size(132, 38);
            btnChangeBorderColor.TabIndex = 14;
            btnChangeBorderColor.Text = "Цвет рамки";
            btnChangeBorderColor.UseVisualStyleBackColor = false;
            btnChangeBorderColor.Click += btnChangeBorderColor_Click;
            // 
            // btnChangeBgColor
            // 
            btnChangeBgColor.BackColor = Color.White;
            btnChangeBgColor.Location = new Point(207, 132);
            btnChangeBgColor.Margin = new Padding(3, 4, 3, 4);
            btnChangeBgColor.Name = "btnChangeBgColor";
            btnChangeBgColor.Size = new Size(132, 38);
            btnChangeBgColor.TabIndex = 15;
            btnChangeBgColor.Text = "Цвет фона";
            btnChangeBgColor.UseVisualStyleBackColor = false;
            btnChangeBgColor.Click += btnChangeBgColor_Click;
            // 
            // gbTools
            // 
            gbTools.Controls.Add(btnAddText);
            gbTools.Controls.Add(lblBorder);
            gbTools.Controls.Add(numBorderThickness);
            gbTools.Controls.Add(btnChangeBgColor);
            gbTools.Controls.Add(btnChangeBorderColor);
            gbTools.Location = new Point(12, 512);
            gbTools.Margin = new Padding(3, 4, 3, 4);
            gbTools.Name = "gbTools";
            gbTools.Padding = new Padding(3, 4, 3, 4);
            gbTools.Size = new Size(345, 178);
            gbTools.TabIndex = 18;
            gbTools.TabStop = false;
            gbTools.Text = "Инструменты";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1534, 716);
            Controls.Add(gbTools);
            Controls.Add(gbSettings);
            Controls.Add(gbImages);
            Controls.Add(pbPreview);
            Controls.Add(btnSaveCollage);
            Controls.Add(btnClearAll);
            Controls.Add(btnLoadImages);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Collage Maker - Создатель фотоколлажей";
            ((System.ComponentModel.ISupportInitialize)pbPreview).EndInit();
            gbImages.ResumeLayout(false);
            gbImages.PerformLayout();
            gbSettings.ResumeLayout(false);
            gbSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBorderThickness).EndInit();
            gbTools.ResumeLayout(false);
            gbTools.PerformLayout();
            ResumeLayout(false);
        }
    }
}

