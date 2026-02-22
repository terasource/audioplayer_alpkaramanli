using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace audioplayer_alpkaramanli
{
    public interface MusicPlayer
    {
        TimeSpan current { get; set; }
        TimeSpan total { get;  set; }
        bool isPlaying { get; }

        void Load();
        void Play();
        void Pause();
        void Stop();
        void SetVolume(TrackBar trackbar);
    }
}
