using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_6_TASK_2
{
    internal class Program
    {
        public class Player
        {
            private string playerName;
            private int jerseyNumber;
            private string position;

            public Player(string name, int num, string pos)
            {
                playerName = name;
                jerseyNumber = num;
                position = pos;
            }

            public void Display()
            {
                Console.WriteLine($"  #{jerseyNumber,-3} {playerName,-15} - {position}");
            }

            public int GetJersey() => jerseyNumber;
        }

        // Class: Team
            public class Team
        {
            private string teamName;
            private string sport;
            private List<Player> players;

            public Team(string name, string sport)
            {
                teamName = name;
                this.sport = sport;
                players = new List<Player>();
            }

            public void AddPlayer(Player p) => players.Add(p);

            public void ShowRoster()
            {
                Console.WriteLine($"@@Team Roster: {teamName} [{sport}] @@");
                foreach (var player in players)
                {
                    player.Display();
                }
            }

            public void FindByJersey(int num)
            {
                Console.WriteLine($"Search for Jersey #{num}:");
                foreach (var player in players)
                {
                    if (player.GetJersey() == num)
                    {
                        Console.Write("  Found ->");
                        player.Display();
                        return;
                    }
                }
                Console.WriteLine("  Not found.");
            }
        }
        static void Main(string[] args)
        {
            Player p1 = new Player("NASEEM SHAH", 71, "BOLLER");
            Player p2 = new Player("BABAR AZAM", 56, "BATSMAN");
            Player p3 = new Player("HARIS RUAF", 97, "BOLLER");

            Team myTeam = new Team("PAKISTAN", "CRICKET TEAM");
            myTeam.AddPlayer(p1);
            myTeam.AddPlayer(p2);
            myTeam.AddPlayer(p3);

            myTeam.ShowRoster();
            myTeam.FindByJersey(71);
            myTeam.FindByJersey(99);
        }
    }
}
    
