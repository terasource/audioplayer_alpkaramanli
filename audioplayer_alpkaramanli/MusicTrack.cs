using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace audioplayer_alpkaramanli
{
    public class MusicTrack
    {
        public string path { get; set; }
        public string name { get; set; }
        public string artist { get; set; }
        public string title { get; set; }
        public string album { get; set; }
        public TimeSpan duration { get; set; }
        public string genre { get; set; }
        public uint year { get; set; }

        public string size { get; set; }


        public void SetData(string path, string name, TimeSpan duration, string artist, string title, string album, string genre, uint year, string size)
        {
            this.path = path;        
            this.name = name;         
            this.duration = duration; 
            this.artist = artist;     
            this.title = title;       
            this.album = album;       
            this.genre = genre;       
            this.year = year;        
            this.size = size;         
        }
    }
}
