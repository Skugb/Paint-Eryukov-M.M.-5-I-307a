using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace PaintApp
{
    public partial class Form1 : Form
    {
        private Bitmap bmp = null!;
        private Graphics g = null!;
        private Point lastPoint;
        private bool isDrawing = false;

        private Color currentColor = Color.Black;
        private int brushSize = 5;
        private bool isEraser = false;

        public Form1()
        {
            InitializeComponent();
            this.Shown += (s, e) => InitCanvas();
        }

        private void InitCanvas()
        {
            if (canvas.ClientSize.Width > 0 && canvas.ClientSize.Height > 0)
            {
                bmp = new Bitmap(canvas.ClientSize.Width, canvas.ClientSize.Height);
                g = Graphics.FromImage(bmp);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                canvas.Image = bmp;
            }
        }

        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                lastPoint = e.Location;
            }
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && g != null)
            {
                Color drawColor = isEraser ? Color.White : currentColor;

                using (Pen pen = new Pen(drawColor, brushSize))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, lastPoint, e.Location);
                }

                lastPoint = e.Location;
                canvas.Invalidate();
            }
        }

        private void canvas_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
        }

        private void canvas_Resize(object sender, EventArgs e)
        {
            if (canvas.ClientSize.Width > 0 && canvas.ClientSize.Height > 0 && bmp != null)
            {
                Bitmap newBmp = new Bitmap(canvas.ClientSize.Width, canvas.ClientSize.Height);
                using (Graphics newG = Graphics.FromImage(newBmp))
                {
                    newG.Clear(Color.White);
                    newG.DrawImage(bmp, 0, 0);
                }

                g.Dispose();
                bmp = newBmp;
                g = Graphics.FromImage(bmp);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                canvas.Image = bmp;
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.FullOpen = true;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    currentColor = cd.Color;
                    btnColor.BackColor = currentColor;
                    isEraser = false;
                }
            }
        }

        private void btnPen_Click(object sender, EventArgs e)
        {
            isEraser = false;
        }

        private void btnEraser_Click(object sender, EventArgs e)
        {
            isEraser = true;
        }

        private void nudSize_ValueChanged(object sender, EventArgs e)
        {
            brushSize = (int)nudSize.Value;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (g != null)
            {
                g.Clear(Color.White);
                canvas.Invalidate();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (bmp == null) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg";
                sfd.Title = "Сохранить рисунок";
                sfd.DefaultExt = "png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat format = sfd.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                        ? ImageFormat.Jpeg
                        : ImageFormat.Png;

                    bmp.Save(sfd.FileName, format);
                    MessageBox.Show("Успешно сохранено!", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}