using NAudio.Dsp;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace audioplayer_alpkaramanli
{
    public class Audio_Visualizer : ISampleProvider
    {
        private readonly ISampleProvider source;
        private readonly int fftLength = 2048;
        private readonly Complex[] fftBuffer;
        private readonly float[] fftResult;
        private int fftPos = 0;

        public event Action<float[]> onDataAvailable;
        public event Action<float[]> onFFTDataAvailable;
        public Audio_Visualizer(ISampleProvider source)
        {
            this.source = source;
            this.fftBuffer = new Complex[fftLength];
            this.fftResult = new float[fftLength / 2];
        }

        public WaveFormat WaveFormat => source.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int read = source.Read(buffer, offset, count);

            if(read > 0 && onDataAvailable != null)
            {
                int targetSize = 2048;
                int step = Math.Max(1, read / targetSize);

                List<float> downsampledData = new List<float>();
                for (int i = 0; i < read; i += step)
                {
                    downsampledData.Add(buffer[offset + i]);
                }

                onDataAvailable.Invoke(downsampledData.ToArray());
            }

            if (read > 0 && onFFTDataAvailable != null)
            {
                for (int i = 0; i < read; i++)
                {
                    float hannWindow = 0.5f * (1 - (float)Math.Cos(2 * Math.PI * fftPos / fftLength));
                    fftBuffer[fftPos].X = buffer[offset + i] * hannWindow;
                    fftBuffer[fftPos].Y = 0;
                    fftPos++;

                    if (fftPos >= fftLength)
                    {
                        FastFourierTransform.FFT(true, (int)Math.Log(fftLength, 2), fftBuffer);

                        for (int j = 0; j < fftLength / 2; j++)
                        {
                            float real = (float)fftBuffer[j].X;
                            float imag = (float)fftBuffer[j].Y;
                            fftResult[j] = (float)Math.Sqrt(real * real + imag * imag);
                        }

                        onFFTDataAvailable.Invoke(fftResult);

                        fftPos = 0; 
                    }
                }
            }
            return read;
        }
    }
}
