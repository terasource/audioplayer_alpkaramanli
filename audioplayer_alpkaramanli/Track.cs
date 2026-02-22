using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace audioplayer_alpkaramanli
{
    public partial class Track : UserControl
    {
        private readonly ToolTip toolTip;

        private Control activeControl;
        private FlowLayoutPanel panel;

        private MusicTrack music;
        public Track()
        {
            InitializeComponent();
            toolTip = new ToolTip
            {
                ShowAlways = true
            };

            
            track_name.AutoEllipsis = true;
            this.BackColor = Color.AliceBlue;

            connectEvents(this);
        }

        public void connectEvents(Control parent)
        {

            foreach (Control c in parent.Controls)
            {
                c.Click += (sender, e) => this.OnClick(e);
                c.MouseDown += Track_MouseDown;
                c.MouseUp += Track_MouseUp;

                c.MouseMove += Track_MouseMove;

                if(c.HasChildren)
                {
                    connectEvents(c);
                }
            }
        }
        public void SetData(MusicTrack music)
        {
            track_name.Text = music.name;
            track_artist.Text = music.artist;
            //string durationText = string.Format("{0}:{1:00}", (int)music.duration.TotalMinutes, music.duration.Seconds);
            track_duration.Text = music.duration.ToString(@"mm\:ss");
            track_tag.Text = ((int)this.Tag + 1).ToString();
            this.music = music;
            toolTip.SetToolTip(track_name, music.name);
            toolTip.SetToolTip(track_artist, music.artist);
        }

        public void SetStatusBar(MusicTrack track)
        {
            using(var reader = TagLib.File.Create(track.path))
            music.SetData(
                           track.path,
                           Path.GetFileNameWithoutExtension(track.path),
                           reader.Properties.Duration,
                           reader.Tag.FirstPerformer,
                           reader.Tag.Title,
                           reader.Tag.Album ?? "Unknown",
                           reader.Tag.FirstGenre ?? "Unknown",
                           reader.Tag.Year,
                           $"{new FileInfo(track.path).Length / (1024 * 1024):F2} MB"
                        );

        }

        private Point _mousedownPos;
        public bool _isDragging;
        public event Action<int> onDeleteRequest;
        private void Track_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                onDeleteRequest?.Invoke((int)this.Tag);
            }

            if (e.Button == MouseButtons.Left)
            {
                _mousedownPos = e.Location;
                _isDragging = false;
                Control clickedControl = sender as Control;

                while (clickedControl != null && !(clickedControl.Parent is FlowLayoutPanel))
                {
                    clickedControl = clickedControl.Parent;
                }

                activeControl = clickedControl;
            }
        }

        private void Track_MouseMove(object sender, MouseEventArgs e)
        {
            if (activeControl == null) return;

            if (Math.Abs(e.X - _mousedownPos.X) > 5 || Math.Abs(e.Y - _mousedownPos.Y) > 5)
                _isDragging = true;

            if (_isDragging)
            {
                panel = activeControl.Parent as FlowLayoutPanel;

                Point mousePos = panel.PointToClient(Control.MousePosition);

                Control target = panel.GetChildAtPoint(mousePos);

                if (target != null && target != activeControl)
                {
                    Control foundcontrol = target;
                    while (foundcontrol != null && !(foundcontrol.Parent is FlowLayoutPanel))
                    {
                        foundcontrol = foundcontrol.Parent;
                    }

                    int index = panel.Controls.GetChildIndex(foundcontrol);

                    if (index != -1)
                        panel.Controls.SetChildIndex(activeControl, index);

                    panel.Invalidate();
                }
            }
            
        }

        private void Track_MouseUp(object sender, MouseEventArgs e)
        {
            if (activeControl == null || panel == null) return;
            List<MusicTrack> newplaylist = new List<MusicTrack>();
            for (int i = 0; i < panel.Controls.Count; i++)
            {

                if (panel.Controls[i] is Track t)
                {
                    t.Tag = i;
                    t.track_tag.Text = (i + 1).ToString();
                    newplaylist.Add(t.music);
                }
            }

            var mainform = this.FindForm() as Form1;

            if (mainform == null) return;

            
                mainform.playListManager.playlist.Clear();
                mainform.playListManager.playlist.AddRange(newplaylist);
                

                MusicTrack currentMusic = mainform.playListManager.playlist[mainform.playListManager.currentIndex];
                int newIndex = mainform.playListManager.playlist.IndexOf(currentMusic);

                mainform.playListManager.currentIndex = newIndex;

                
              
            activeControl = null;

        }


    }
}
