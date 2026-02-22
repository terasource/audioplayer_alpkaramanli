using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace audioplayer_alpkaramanli
{
    public partial class FormSpectrogram : Form
    {
        private Bitmap spectrogramBitmap;

        public FormSpectrogram()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.Size = new Size(800, 400);

            spectrogramBitmap = new Bitmap(this.Width, this.Height);
            using (Graphics g = Graphics.FromImage(spectrogramBitmap))
            {
                g.Clear(Color.Black);
            }
        }

        public void UpdateSpectrogramForm(float[] fftData)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (fftData == null || fftData.Length == 0) return;

            try
            {
                this.Invoke(new Action(() =>
                {
                    AddSpectrogramColumn(fftData);
                    this.Invalidate();
                }));
            }
            catch (ObjectDisposedException) { }
        }

        private void AddSpectrogramColumn(float[] fftData)
        {
            if (spectrogramBitmap == null) return;

            using (Graphics g = Graphics.FromImage(spectrogramBitmap))
            {
                g.DrawImage(spectrogramBitmap, -1, 0);
                g.FillRectangle(Brushes.Black, this.Width - 1, 0, 1, this.Height);
            }

            int height = this.Height;
            int usefulBins = Math.Min(fftData.Length / 2, height);

            for (int y = 0; y < height; y++)
            {
                int fftIndex = (height - 1 - y) * usefulBins / height;

                if (fftIndex >= 0 && fftIndex < usefulBins)
                {
                    float magnitude = fftData[fftIndex];

                    float db = 20 * (float)Math.Log10(Math.Max(magnitude, 0.000001f));

                    float normalized = (db + 100) / 80f;
                    normalized = Math.Max(0, Math.Min(1, normalized));

                    normalized = (float)Math.Pow(normalized, 0.7); 

                    Color color = GetSpectrogramColor(normalized);
                    spectrogramBitmap.SetPixel(this.Width - 1, y, color);
                }
            }
        }

        private Color GetSpectrogramColor(float intensity)
        {
            intensity = Math.Max(0, Math.Min(1, intensity));

            if (intensity < 0.15f)
            {
                float t = intensity / 0.15f;
                return Color.FromArgb(0, 0, (int)(t * 128));
            }
            else if (intensity < 0.35f)
            {
                float t = (intensity - 0.15f) / 0.2f;
                int blue = 128 + (int)(t * 127);
                int green = (int)(t * 255);
                return Color.FromArgb(0, green, blue);
            }
            else if (intensity < 0.55f)
            {
                float t = (intensity - 0.35f) / 0.2f;
                int blue = 255 - (int)(t * 255);
                return Color.FromArgb(0, 255, blue);
            }
            else if (intensity < 0.75f)
            {
                float t = (intensity - 0.55f) / 0.2f;
                int red = (int)(t * 255);
                return Color.FromArgb(red, 255, 0);
            }
            else if (intensity < 0.9f)
            {
                float t = (intensity - 0.75f) / 0.15f;
                int green = 255 - (int)(t * 255);
                return Color.FromArgb(255, green, 0);
            }
            else
            {
                float t = (intensity - 0.9f) / 0.1f;
                int gb = (int)(t * 255);
                return Color.FromArgb(255, gb, gb);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (spectrogramBitmap != null)
            {
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                e.Graphics.DrawImage(spectrogramBitmap, 0, 0);
            }
        }

        
    }
}
