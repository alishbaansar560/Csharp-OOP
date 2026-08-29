using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace LAB_QUIZ_TASK_t
{
    internal class Program
    {
        public class TicTacToe
        {
            private string[,] board = new string[3, 3];

            private string currentp;
            //parameterized consutructor
            public TicTacToe()
            {
                int a = 1;
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        board[i, j] = a.ToString();
                        a++;
                    }
                }

                currentp = "X";
            }

            // Display Board
            public void DisplayBoard()
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("----------------");
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write("| " + board[i, j] + " ");
                    }
                    Console.WriteLine("|");
                }
                Console.WriteLine("----------------");
            }
            // Switch Player
            public void SwitchTurn()
            {
                if (currentp == "X")
                    currentp = "O";
                else
                    currentp = "X";
            }
            // Get Current Player
            public string GetCurrentPlayer()
            {
                return currentp;
            }

            // Make Move
            public bool MakeTurn(string cell)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (board[i, j] == cell)
                        {
                            board[i, j] = currentp;
                            return true;
                        }
                    }
                }
                return false;
            }
            // Check Winner
            public string CheckWinner()
            {
                // is
                for (int i = 0; i < 3; i++)
                {
                    if (board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
                        return board[i, 0];
                }

                // jumns
                for (int i = 0; i < 3; i++)
                {
                    if (board[0, i] == board[1, i] && board[1, i] == board[2, i])
                        return board[0, i];
                }

                // Diagonals
                if (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
                    return board[0, 0];

                if (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
                    return board[0, 2];

                return " ";
            }
        }

        class TestTicTacToe
        {
            static void Main(string[] args)
            {
                TicTacToe t = new TicTacToe();
                string input;

                while (true)
                {
                    
                    Console.WriteLine("Current Board:");
                    t.DisplayBoard();

                    Console.Write("Player " + t.GetCurrentPlayer() + " turn. Enter cell (1-9): ");
                    input = Console.ReadLine();

                    int num;
                    if (!int.TryParse(input, out num) || num < 1 || num > 9)
                    {
                        Console.WriteLine("Invalid input. Press key...");
                        Console.ReadKey();
                        continue;
                    }

                    if (!t.MakeTurn(input))
                    {
                        Console.WriteLine("Cell already filled. Press key...");
                        Console.ReadKey();
                        continue;
                    }

                    string winner = t.CheckWinner();

                    if (winner != " ")
                    {
                       
                        t.DisplayBoard();
                        Console.WriteLine("Winner: " + winner);
                        break;
                    }

                    t.SwitchTurn();
                }

                Console.ReadLine();
            }
        }
    }
}