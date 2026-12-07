namespace PaintApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (g != null) g.Dispose();
            if (bmp != null) bmp.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelToolbar = new Panel();
            nudSize = new NumericUpDown();
            lblSize = new Label();
            btnSave = new Button();
            btnClear = new Button();
            btnEraser = new Button();
            btnPen = new Button();
            btnColor = new Button();
            canvas = new PictureBox();
            panelToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)canvas).BeginInit();
            SuspendLayout();
            // 
            // panelToolbar
            // 
            panelToolbar.BackColor = Color.FromArgb(240, 240, 240);
            panelToolbar.Controls.Add(nudSize);
            panelToolbar.Controls.Add(lblSize);
            panelToolbar.Controls.Add(btnSave);
            panelToolbar.Controls.Add(btnClear);
            panelToolbar.Controls.Add(btnEraser);
            panelToolbar.Controls.Add(btnPen);
            panelToolbar.Controls.Add(btnColor);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Location = new Point(0, 0);
            panelToolbar.Margin = new Padding(4, 3, 4, 3);
            panelToolbar.Name = "panelToolbar";
            panelToolbar.Size = new Size(1031, 58);
            panelToolbar.TabIndex = 0;
            // 
            // nudSize
            // 
            nudSize.Location = new Point(583, 17);
            nudSize.Margin = new Padding(4, 3, 4, 3);
            nudSize.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(70, 23);
            nudSize.TabIndex = 7;
            nudSize.Value = new decimal(new int[] { 5, 0, 0, 0 });
            nudSize.ValueChanged += nudSize_ValueChanged;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(513, 21);
            lblSize.Margin = new Padding(4, 0, 4, 0);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(50, 15);
            lblSize.TabIndex = 6;
            lblSize.Text = "Размер:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(397, 15);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(93, 29);
            btnSave.TabIndex = 5;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(292, 15);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(93, 29);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnEraser
            // 
            btnEraser.Location = new Point(198, 15);
            btnEraser.Margin = new Padding(4, 3, 4, 3);
            btnEraser.Name = "btnEraser";
            btnEraser.Size = new Size(82, 29);
            btnEraser.TabIndex = 3;
            btnEraser.Text = "Ластик";
            btnEraser.UseVisualStyleBackColor = true;
            btnEraser.Click += btnEraser_Click;
            // 
            // btnPen
            // 
            btnPen.Location = new Point(105, 15);
            btnPen.Margin = new Padding(4, 3, 4, 3);
            btnPen.Name = "btnPen";
            btnPen.Size = new Size(82, 29);
            btnPen.TabIndex = 2;
            btnPen.Text = "Кисть";
            btnPen.UseVisualStyleBackColor = true;
            btnPen.Click += btnPen_Click;
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.Black;
            btnColor.FlatStyle = FlatStyle.Flat;
            btnColor.ForeColor = Color.White;
            btnColor.Location = new Point(12, 15);
            btnColor.Margin = new Padding(4, 3, 4, 3);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(82, 29);
            btnColor.TabIndex = 1;
            btnColor.Text = "Цвет";
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // canvas
            // 
            canvas.BackColor = Color.White;
            canvas.Cursor = Cursors.Cross;
            canvas.Dock = DockStyle.Fill;
            canvas.Location = new Point(0, 58);
            canvas.Margin = new Padding(4, 3, 4, 3);
            canvas.Name = "canvas";
            canvas.Size = new Size(1031, 589);
            canvas.TabIndex = 1;
            canvas.TabStop = false;
            canvas.MouseDown += canvas_MouseDown;
            canvas.MouseMove += canvas_MouseMove;
            canvas.MouseUp += canvas_MouseUp;
            canvas.Resize += canvas_Resize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 647);
            Controls.Add(canvas);
            Controls.Add(panelToolbar);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paint 1.5D (Beta)";
            Load += Form1_Load;
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)canvas).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Button btnPen;
        private System.Windows.Forms.Button btnEraser;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.NumericUpDown nudSize;
        private System.Windows.Forms.PictureBox canvas;
    }
}