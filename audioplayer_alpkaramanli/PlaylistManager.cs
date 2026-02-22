using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows.Forms;
using System.IO;
using NAudio.Wave;

namespace audioplayer_alpkaramanli
{
    public class PlaylistManager
    {
        public List<MusicTrack> playlist { get; set; }
        public int currentIndex { get; set; }

        public PlaylistManager() { playlist = new List<MusicTrack>();  currentIndex = 0; }

        public void DeleteFromPlaylist(int index)
        {
            if(index >= 0 && index < playlist.Count)
            {
                playlist.RemoveAt(index);
                

                if(index < currentIndex)
                {
                    currentIndex--;
                }
                   
            }
        }
        public void SavePlaylist(string filePath)
        {

            var settings = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
        
            try
             {
               string json = JsonSerializer.Serialize<PlaylistManager>(this, settings);

               File.WriteAllText(filePath, json);

             }
             catch (Exception e)
             {
               MessageBox.Show("Error: ", e.Message);
             }
            

 
        }
        public void LoadPlayList()
        {
            OpenFileDialog file = new OpenFileDialog();

            if(file.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(file.FileName);

                    var temp = JsonSerializer.Deserialize<PlaylistManager>(json);

                    if(temp != null)
                    {
                        this.playlist.Clear();
                        this.playlist.AddRange(temp.playlist);
                        this.currentIndex = temp.currentIndex;

                    }

                }catch { }
                
            }
        }
    }
}
