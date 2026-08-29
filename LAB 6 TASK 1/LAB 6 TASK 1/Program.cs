using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_6_TASK_1
{
    internal class Program
    {

        public class Track
        {
            private string title;
            private string artist;
            private int duration;

            public Track(string title, string artist, int dur)
            {
                this.title = title;
                this.artist = artist;
                this.duration = dur;
            }

            public void Display()
            {
                int minutes = duration / 60;
                int seconds = duration % 60;
                Console.WriteLine($"  {title,-20} - {artist,-15} [{minutes}:{seconds:D2}]");
            }

            public int GetDuration() => duration;
        }

        // Class: Playlist
        public class Playlist
        {
            private string playlistName;
            private List<Track> tracks;

            public Playlist(string name)
            {
                playlistName = name;
                tracks = new List<Track>();
            }

            public void AddTrack(Track t) => tracks.Add(t);

            public void ShowPlaylist()
            {
                Console.WriteLine($"Playlist: {playlistName} ({tracks.Count} tracks)");
                foreach (var track in tracks) 
                {
                    track.Display();
                }
            }

            public int GetTotalDuration()
            {
                int total = 0;
                foreach (var track in tracks) total += track.GetDuration();
                return total;
            }
        }

        // Class: MusicPlayer
        public class MusicPlayer
        {
            private string playerName;
            private Playlist currentPlaylist;

            public MusicPlayer(string name, Playlist pl)
            {
                playerName = name;
                currentPlaylist = pl; 
            }

            public void Play()
            {
                Console.WriteLine($"### Music Player: {playerName}###");
                currentPlaylist.ShowPlaylist();
                int totalSec = currentPlaylist.GetTotalDuration();
                Console.WriteLine($"Total Duration: {totalSec / 60}:{totalSec % 60:D2}");
            }
        }
        class Musictrack
        {  
            static void Main()
            {
                // --- Music Player Execution ---
                Track t1 = new Track("sargoshi", "ahsan javed", 200);
                Track t2 = new Track("zahir batin", "soner akalim", 203);
                Track t3 = new Track("the fate of ophelia", "tylor swift", 141);

                Playlist myPlaylist = new Playlist("MALO");
                myPlaylist.AddTrack(t1);
                myPlaylist.AddTrack(t2);
                myPlaylist.AddTrack(t3);

                MusicPlayer player = new MusicPlayer("MyPlayer", myPlaylist);
                player.Play();

                Console.WriteLine();

            }
        }
    }
}
