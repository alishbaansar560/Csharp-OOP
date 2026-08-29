using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private bool isXTurn = true;
        private int xScore = 0;
        private int oScore = 0;
        private Button[] gridButtons;

        public Form1()
        {
            InitializeComponent();
            InitializeGameGrid();
        }

        private void InitializeGameGrid()
        {
            
            gridButtons = new Button[] {
                btn1, btn2, btn3,
                btn4, btn5, btn6,
                btn7, btn8, btn9
            };

            // Safely assign actions to the grid
            foreach (Button btn in gridButtons)
            {
                if (btn != null)
                {
                    btn.Text = "";
                    btn.Font = new Font("Arial", 24, FontStyle.Bold);
                    btn.Click += GridButton_Click;
                }
            }

            if (btncancel != null)
            {
                btncancel.Click += btnCancel_Click;
            }

            ResetBoard();
        }

        private void GridButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;

            if (clickedButton.Text != "") return;

            if (isXTurn)
            {
                clickedButton.Text = "X";
                clickedButton.ForeColor = Color.Blue;
                SetTopTurnText("O's Turn");
            }
            else
            {
                clickedButton.Text = "O";
                clickedButton.ForeColor = Color.Red;
                SetTopTurnText("X's Turn");
            }

            isXTurn = !isXTurn;
            CheckGameStatus();
        }

        private void CheckGameStatus()
        {
            int[][] winCombinations = new int[][]
            {
                new int[] {0, 1, 2}, new int[] {3, 4, 5}, new int[] {6, 7, 8}, // Rows
                new int[] {0, 3, 6}, new int[] {1, 4, 7}, new int[] {2, 5, 8}, // Columns
                new int[] {0, 4, 8}, new int[] {2, 4, 6}                       // Diagonals
            };

            foreach (int[] combo in winCombinations)
            {
                if (gridButtons[combo[0]] == null || gridButtons[combo[1]] == null || gridButtons[combo[2]] == null)
                    continue;

                string b1 = gridButtons[combo[0]].Text;
                string b2 = gridButtons[combo[1]].Text;
                string b3 = gridButtons[combo[2]].Text;

                if (b1 != "" && b1 == b2 && b1 == b3)
                {
                    AnnounceWinner(b1);
                    return;
                }
            }

            bool isDraw = true;
            foreach (Button btn in gridButtons)
            {
                if (btn != null && btn.Text == "") { isDraw = false; break; }
            }

            if (isDraw)
            {
                MessageBox.Show("It's a tie!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetBoard();
            }
        }

        private void AnnounceWinner(string winner)
        {
            MessageBox.Show($"Player {winner} Wins!", "Match Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (winner == "X") xScore++; else oScore++;
            UpdateScoreDisplay();
            ResetBoard();
        }

        private void UpdateScoreDisplay()
        {
            // STEP 3: UPDATE THE SCORE DISPLAY NAMES
            // Replace 'button10' with your X Score button name
            // Replace 'button11' with your O Score button name
            if (lblOScore != null) lblOScore.Text = $"X's Score: {xScore}";
            if (lblXScore != null) lblXScore.Text = $"O's Score: {oScore}";
        }

        private void SetTopTurnText(string text)
        {
            // STEP 4: UPDATE YOUR TOP DISPLAY BANNER NAME
            // Replace 'label1' with the exact name of your top grey rectangular display component
            if (label1 != null)
            {
                label1.Text = text;
            }
        }

        private void ResetBoard()
        {
            foreach (Button btn in gridButtons)
            {
                if (btn != null) btn.Text = "";
            }
            isXTurn = true;
            SetTopTurnText("X's Turn");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            xScore = 0;
            oScore = 0;
            UpdateScoreDisplay();
            ResetBoard();
        }
    }
}