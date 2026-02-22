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
    public partial class FormSamples : Form
    {
        public float[] currentBuffer;

        public FormSamples()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
        }

        public void UpdateSampleForm(float[] buffer)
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

            using (SolidBrush barBrush = new SolidBrush(Color.MediumOrchid))
            {
                int barCount = 64; 
                float barWidth = (float)this.Width / barCount;
                int samplesPerBar = Math.Max(1, currentBuffer.Length / barCount);

                for (int i = 0; i < barCount; i++)
                {
                    float max = 0;
                    for (int j = 0; j < samplesPerBar; j++)
                    {
                        int idx = i * samplesPerBar + j;
                        if (idx < currentBuffer.Length)
                        {
                            float val = Math.Abs(currentBuffer[idx]);
                            if (val > max) max = val;
                        }
                    }

                    float barHeight = max * this.Height * 0.9f;
                    float x = i * barWidth;
                    float y = this.Height - barHeight;

                    e.Graphics.FillRectangle(barBrush, x, y, barWidth - 2, barHeight);
                }
            }
        }
    }
}
