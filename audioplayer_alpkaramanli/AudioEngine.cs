using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TagLib;

namespace audioplayer_alpkaramanli
{
    public class AudioEngine : MusicPlayer
    {
        private readonly Random rng = new Random();

        public TimeSpan current { get; set; }
        public TimeSpan total { get; set; }
        public bool isPlaying { get; set; }

        public bool isLoopingTrack { get; set; }
        public bool isLoopingPlaylist { get; set; }

        private const int fr_threshold = 5;
        PlaylistManager originalPlayList { get; set; }

        PlaylistManager shuffledPlayList { get; set; }

        PlaylistManager currentPlayList { get; set; }

        MusicTrack musicFile { get; set; }
        public IWavePlayer outputDevice { get; set; }
        public AudioFileReader audioFile { get; set; }

        public Audio_Visualizer Provider { get; set; }

        public event Action onSongChanged;
        public event Action newMusicLoaded;

        public double GetTotalSeconds() => audioFile?.TotalTime.TotalSeconds ?? 0;

        public double GetCurrentSeconds() => audioFile?.CurrentTime.TotalSeconds ?? 0;

        public TimeSpan GetCurrentSongEndTime() => audioFile != null ? audioFile.TotalTime - audioFile.CurrentTime : TimeSpan.Zero;

        public TimeSpan GetTotalSecondsPlayList()
        {
            if (audioFile == null || currentPlayList.playlist.Count == 0) return TimeSpan.Zero;
           
            TimeSpan totalRemaining = GetCurrentSongEndTime();

            for(int i = currentPlayList.currentIndex + 1; i < currentPlayList.playlist.Count; i++)
             totalRemaining += currentPlayList.playlist[i].duration;

            return totalRemaining;
        }
        public void SetPosition(int time)
        {
            if(audioFile != null)
            {
                audioFile.CurrentTime = TimeSpan.FromSeconds(time);
            }
        }
        public AudioEngine(PlaylistManager playlistManager, MusicTrack file) 
        { 
            this.originalPlayList = playlistManager; 
            this.currentPlayList = originalPlayList; 
            musicFile = file;
            outputDevice = new WaveOutEvent();

            outputDevice.PlaybackStopped += OnPlaybackStopped;
        }

        private void OnPlaybackStopped(object sender, EventArgs e)
        {
            if(audioFile.Position >= audioFile.Length)
            {
                if (isLoopingTrack)
                {
                    PlayAtIndex(currentPlayList.currentIndex);
                }
                else
                {
                    Next(); 
                }
            }

        }
        public void Load()
        {
            OpenFileDialog music_file = new OpenFileDialog();
            music_file.Multiselect = true;
            music_file.Filter = "Music Files|*.mp3;*.wav;*.flac;*.wma;*.m4a";
            if (music_file.ShowDialog() == DialogResult.OK)
            {

                string[] musicPaths = music_file.FileNames;

                foreach(var musicPath in musicPaths)
                {
                    using (var reader = TagLib.File.Create(musicPath))
                    {
                        MusicTrack track = new MusicTrack();

                        track.SetData(
                           musicPath,
                           Path.GetFileNameWithoutExtension(musicPath),
                           reader.Properties.Duration,  
                           reader.Tag.FirstPerformer,
                           reader.Tag.Title,
                           reader.Tag.Album ?? "Unknown",
                           reader.Tag.FirstGenre ?? "Unknown",
                           reader.Tag.Year,
                           $"{new FileInfo(musicPath).Length / (1024 * 1024):F2} MB"
                        );

                        originalPlayList.playlist.Add(track);


                    }
                  }

                }
                originalPlayList.currentIndex = 0;

                currentPlayList = originalPlayList;

               if (currentPlayList.currentIndex == -1 || currentPlayList.playlist.Count == 0) return;

                audioFile = new AudioFileReader(currentPlayList.playlist[currentPlayList.currentIndex].path);
                outputDevice?.Stop();
                newMusicLoaded?.Invoke();

                outputDevice.Init(audioFile);
            }

        public void Play()
        {
            if (currentPlayList.playlist.Count == 0) return;
            if (outputDevice.PlaybackState == PlaybackState.Stopped)
            {
                PlayAtIndex(currentPlayList.currentIndex);
            }
            else
            {
                outputDevice.Play();
            }
            isPlaying = true;
        }

        public void PlayAtIndex(int index)
        {
            if (index < 0 || index >= currentPlayList.playlist.Count) return;
            outputDevice?.Stop();

            isPlaying = true;

            string path = currentPlayList.playlist[index].path;
            audioFile = new AudioFileReader(path);

            Provider = new Audio_Visualizer(audioFile);

            outputDevice.Init(Provider);

            outputDevice.Play();

            onSongChanged?.Invoke();
            
        }
        public void Pause()
        {

            if (audioFile == null) return;
            outputDevice.Pause();
        }

        public void Stop()
        {
            outputDevice.Stop();
            audioFile.Position = 0;
        }
        public void SetVolume(TrackBar trackBar)
        {
           audioFile.Volume = trackBar.Value / 100f;
        }

        public void Next()
        {
            if (currentPlayList.playlist.Count == 0) return;

       
            if (isLoopingPlaylist)
            {
                currentPlayList.currentIndex = (currentPlayList.currentIndex + 1) % currentPlayList.playlist.Count();
                PlayAtIndex(currentPlayList.currentIndex);
            }
            else if (currentPlayList.currentIndex < currentPlayList.playlist.Count() - 1)
                PlayAtIndex(++currentPlayList.currentIndex);
            else
                outputDevice.Stop();

                onSongChanged?.Invoke();      

        }
        public void Shuffle() {

            var copiedList = originalPlayList.playlist.ToList();

            for (int i = copiedList.Count() - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                (copiedList[i], copiedList[j]) = (copiedList[j], copiedList[i]);
            }

            if (isPlaying)
            {
                outputDevice.Stop();
                audioFile?.Dispose();
            }

            this.shuffledPlayList = new PlaylistManager { playlist = copiedList, currentIndex = 0 };

            currentPlayList.playlist = shuffledPlayList.playlist.ToList();

            audioFile = new AudioFileReader(this.currentPlayList.playlist[this.currentPlayList.currentIndex].path);

            Provider = new Audio_Visualizer(audioFile);

            outputDevice.Init(Provider);

        }
        public void Previous() {
            if (audioFile == null) return;

            //currentPlayList.currentIndex = (currentPlayList.currentIndex + count - 1) % currentPlayList.playlist.Count();

            if (isLoopingPlaylist)
            {
                currentPlayList.currentIndex = (currentPlayList.currentIndex + currentPlayList.playlist.Count() - 1) % currentPlayList.playlist.Count();
                PlayAtIndex(currentPlayList.currentIndex);
            } 
            else if (currentPlayList.currentIndex > 0)
                PlayAtIndex(--currentPlayList.currentIndex);
            else
                outputDevice.Stop();

                onSongChanged?.Invoke();
        }


        public void Forward()
        {
            TimeSpan targetTime = audioFile.CurrentTime.Add(TimeSpan.FromSeconds(fr_threshold));

            if (audioFile == null) return;

            if (targetTime < audioFile.TotalTime){
                audioFile.CurrentTime = targetTime;
            }
            else
            {
                Next();
            }
        }

        public void Rewind()
        {
            TimeSpan targetTime = audioFile.CurrentTime.Subtract(TimeSpan.FromSeconds(fr_threshold));

            if (audioFile == null) return;

            if (targetTime > TimeSpan.Zero)
            {
                audioFile.CurrentTime = targetTime;
            }
            else
            {
                Previous();
            }
        }
        public Image GetAlbumArt()
        {
            string path = currentPlayList.playlist[currentPlayList.currentIndex].path;

            using (var reader = TagLib.File.Create(path))
            {
                if(reader.Tag.Pictures.Length > 0)
                {
                    var bin = reader.Tag.Pictures[0].Data.Data;

                    using(MemoryStream ms = new MemoryStream(bin))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }

            return null;
        }
    }
}
