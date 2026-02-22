using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TagLib.Matroska;
using TagLib.Mpeg;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace audioplayer_alpkaramanli
{
    public partial class Form1 : Form
    {
        public AudioEngine audioEngine;
        public MusicTrack audioTrack;
        public PlaylistManager playListManager;
        WaveForm waveForm;
        FormSamples formSamples;
        FormSpectrogram formSpectrogram;
        public Form1()
        {
            InitializeComponent(); ;
            audioTrack = new MusicTrack();
            playListManager = new PlaylistManager();
            audioEngine = new AudioEngine(playListManager, audioTrack);
            waveForm = new WaveForm();
            formSamples = new FormSamples();
            formSpectrogram = new FormSpectrogram();
            audioEngine.newMusicLoaded += () => {
            pictureBox1.Image = null;
            };

       
            audioEngine.onSongChanged += () => {
                this.Invoke(new Action(() =>
                {
                SetStatusBar(playListManager.playlist[playListManager.currentIndex]);

                playbackprogress.Minimum = 0;
                playbackprogress.Maximum = (int)audioEngine.GetTotalSeconds();

                pictureBox1.Image = audioEngine.GetAlbumArt();

                    if (waveForm != null && !waveForm.IsDisposed && audioEngine.Provider != null)
                    {
                        audioEngine.Provider.onDataAvailable -= waveForm.UpdateWaveForm;
                        audioEngine.Provider.onDataAvailable += waveForm.UpdateWaveForm;
                    }

                    if (formSamples != null && !formSamples.IsDisposed && audioEngine.Provider != null)
                    {
                        audioEngine.Provider.onDataAvailable -= formSamples.UpdateSampleForm;
                        audioEngine.Provider.onDataAvailable += formSamples.UpdateSampleForm;
                    }

                    if (formSpectrogram != null && !formSpectrogram.IsDisposed && audioEngine.Provider != null)
                    {
                        audioEngine.Provider.onFFTDataAvailable -= formSpectrogram.UpdateSpectrogramForm;
                        audioEngine.Provider.onFFTDataAvailable += formSpectrogram.UpdateSpectrogramForm;  
                    }
                }));
            };


            playbackprogress.MouseDown += playbackprogress_MouseDown;
        }


        private void PopulatePlaylist(PlaylistManager playlistmanager)
        {
            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < playlistmanager.playlist.Count(); i++)
            {
                var music = playlistmanager.playlist[i];
                var item = new Track();
                item.Tag = i;
                item.SetData(music);

                item.onDeleteRequest += (index) =>
                {
                    playlistmanager.DeleteFromPlaylist(index);

                    PopulatePlaylist(playlistmanager);
                };

                item.Click += (s, e) =>
                {
                    Track t = s as Track;

                    if(t != null && !t._isDragging)
                    {
                        int index = (int)t.Tag;
                        playlistmanager.currentIndex = index;
                        audioEngine.PlayAtIndex(index);

                        SetStatusBar(music);
                        timer1.Start();
                    }

                };

                flowLayoutPanel1.Controls.Add(item);
                item.SetData(music);
            }

            flowLayoutPanel1.ResumeLayout();
        }

        private void SetStatusBar(MusicTrack music)
        {
            if (playListManager.currentIndex < 0 || playListManager.currentIndex >= playListManager.playlist.Count) return;

            music_album_label.Text = music.album;
            music_artist_label.Text = music.artist;
            music_duration_label.ToolTipText = music.duration.ToString(@"mm\:ss");
            music_genre_label.Text = music.genre;
            music_name_label.Text = music.name;
            music_size_label.Text = music.size;
            music_title_label.Text = music.title;
            music_year_label.Text = music.year.ToString();

        }

        private void select_music_Click(object sender, EventArgs e)
        {
            audioEngine.Load();
            PopulatePlaylist(playListManager);

        }
        private void load_playlist_Click(object sender, EventArgs e)
        {
            playListManager.LoadPlayList();
            PopulatePlaylist(playListManager);
        }


        private void play_music_Click(object sender, EventArgs e)
        {
            if (playListManager.playlist.Count == 0) return;

            audioEngine.Play();

            SetStatusBar(playListManager.playlist[playListManager.currentIndex]);
            timer1.Start();
        }

        private void pause_music_Click(object sender, EventArgs e)
        {
            audioEngine.Pause();
            timer1.Stop();
        }
        private void stop_music_Click(object sender, EventArgs e)
        {
            audioEngine.Stop();
            playbackprogress.Value = 0;
            timer1.Stop();
        }

        
        private void next_music_Click(object sender, EventArgs e)
        {
            audioEngine.Next();
        }

        private void previous_music_Click(object sender, EventArgs e)
        {
            audioEngine.Previous();
        }

        private void shuffle_playlist_Click(object sender, EventArgs e)
        {
            audioEngine.Shuffle();
            PopulatePlaylist(playListManager);
        }

        private void save_playlist_Click(object sender, EventArgs e)
        {
            SaveFileDialog filePath = new SaveFileDialog();
            filePath.Filter = "JSON File (*.json)|*.json";
            filePath.Title = "Save the Playlist";
            filePath.DefaultExt = "json";

            if (filePath.ShowDialog()== DialogResult.OK)
            {
                playListManager.SavePlaylist(filePath.FileName);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            music_duration_label.Text = audioEngine.audioFile.CurrentTime.ToString(@"mm\:ss");
            playbackprogress.Value = (int)audioEngine.GetCurrentSeconds();
            timeToEnd_song_label.Text = audioEngine.GetCurrentSongEndTime().ToString(@"mm\:ss");
            timeToEnd_playlist_label.Text = audioEngine.GetTotalSecondsPlayList().ToString(@"mm\:ss");
        }

        private void isLoopingTrack_CheckStateChanged(object sender, EventArgs e)
        {
            audioEngine.isLoopingTrack = isLoopingTrack.Checked;
        }

        private void isLoopingPlaylist_CheckStateChanged(object sender, EventArgs e)
        {
            audioEngine.isLoopingPlaylist = isLoopingPlaylist.Checked;

        }

        private void music_forward_Click(object sender, EventArgs e)
        {
            audioEngine.Forward();
        }

        private void music_rewind_Click(object sender, EventArgs e)
        {
            audioEngine.Rewind();
        }

        private void playbackprogress_MouseDown(object sender, MouseEventArgs e)
        {
            if (audioEngine.audioFile == null) return;

            float ratio = (float)e.X  / playbackprogress.Width;

            int target = (int)(ratio * playbackprogress.Maximum);

            audioEngine.SetPosition(target);

            if(target < playbackprogress.Maximum)
            {
                playbackprogress.Value = target + 1;
                playbackprogress.Value = target;
            }
            else
            {
                playbackprogress.Value = target;
            }
        }

        private void playToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (playListManager.playlist.Count == 0) return;
            audioEngine.Play();

            SetStatusBar(playListManager.playlist[playListManager.currentIndex]);
            timer1.Start();
        }

        private void pauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Pause();
            timer1.Stop();
        }

        private void stopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Stop();
            timer1.Stop();
        }

        private void nextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Next();
        }

        private void previousToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Previous();
        }

        private void forwardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Forward();
        }

        private void rewindToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Rewind();

        }

        private void shuffleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Shuffle();
            PopulatePlaylist(playListManager);
        }

        private void loopTrackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.isLoopingTrack = loopTrackToolStripMenuItem.Checked;
        }

        private void loopPlaylistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.isLoopingPlaylist = loopPlaylistToolStripMenuItem.Checked;

        }
        private void selectFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            audioEngine.Load();
            PopulatePlaylist(playListManager);
        }
        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            playListManager.LoadPlayList();
            PopulatePlaylist(playListManager);
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog filePath = new SaveFileDialog();
            filePath.Filter = "JSON File (*.json)|*.json";
            filePath.Title = "Save the Playlist";
            filePath.DefaultExt = "json";

            if (filePath.ShowDialog() == DialogResult.OK)
            {
                playListManager.SavePlaylist(filePath.FileName);
            }
        }

        private void volumeBar_Scroll(object sender, EventArgs e)
        {
            if (audioEngine.audioFile == null) return;

            audioEngine.SetVolume(volume_bar);
        }

        private void waveformToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (waveForm == null || waveForm.IsDisposed)
            {
                waveForm = new WaveForm();

                if (audioEngine.Provider != null)
                {
                    audioEngine.Provider.onDataAvailable += waveForm.UpdateWaveForm;
                }
            }

            waveForm.Show();
            
        }

        private void samplesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (formSamples == null || formSamples.IsDisposed)
            {
                formSamples = new FormSamples();

                if (audioEngine.Provider != null)
                {
                    audioEngine.Provider.onDataAvailable += formSamples.UpdateSampleForm;
                }
            }

            formSamples.Show();
        }

        private void spectogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (formSpectrogram == null || formSpectrogram.IsDisposed)
            {
                formSpectrogram = new FormSpectrogram();
            }

            if (audioEngine.Provider != null)
            {
                audioEngine.Provider.onFFTDataAvailable += formSpectrogram.UpdateSpectrogramForm;
            }

            formSpectrogram.Show();
        }
    }
}
