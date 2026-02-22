using NAudio.CoreAudioApi;
using NAudio.Wave;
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
    public partial class WaveForm : Form
    {
        public float[] currentBuffer;
        public WaveForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
        }


        public void UpdateWaveForm(float[] buffer)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;

            currentBuffer = (float[])buffer.Clone();

            try
            {
                this.Invoke(new Action(() => this.Invalidate()));
            }
            catch (ObjectDisposedException) { }
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Black);
            base.OnPaint(e);

            if (currentBuffer == null || currentBuffer.Length == 0) return;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Pen wavePen = new Pen(Color.Cyan, 2))
            {
                float centerY = this.Height / 2.0f;
                int targetPoints = this.Width; // Her pixel için bir nokta
                int samplesPerPoint = Math.Max(1, currentBuffer.Length / targetPoints);

                for (int i = 0; i < targetPoints - 1; i++)
                {
                    int startIdx = i * samplesPerPoint;
                    int endIdx = (i + 1) * samplesPerPoint;

                    if (endIdx >= currentBuffer.Length) break;

                    // Her grup için ortalama al
                    float avg1 = currentBuffer.Skip(startIdx).Take(samplesPerPoint).Average();
                    float avg2 = currentBuffer.Skip(endIdx).Take(samplesPerPoint).Average();

                    float x1 = i;
                    float y1 = centerY + (avg1 * centerY * 0.9f);

                    float x2 = i + 1;
                    float y2 = centerY + (avg2 * centerY * 0.9f);

                    e.Graphics.DrawLine(wavePen, x1, y1, x2, y2);
                }
            }
        }

    }
}
