using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator1
{
    public partial class Form1 : Form
    {
        private double resultValue = 0;
        private string operationPerformed = "";
        private bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
            InitializeCalculatorSetup();
        }

        private void InitializeCalculatorSetup()
        {
            // Group all your digit buttons together
            // Ensure these match the exact (Name) properties of your number buttons!
            Button[] digitButtons = { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9, btnDot };

            foreach (Button btn in digitButtons)
            {
                if (btn != null)
                {
                    btn.Click -= DigitButton_Click; // Clear old links
                    btn.Click += DigitButton_Click; // Attach fresh click link
                }
            }

            // Group all your operator buttons together
            Button[] opButtons = { btnPlus, btnMinus, btnMultiply, btnDivide };
            foreach (Button btn in opButtons)
            {
                if (btn != null)
                {
                    btn.Click -= OperatorButton_Click;
                    btn.Click += OperatorButton_Click;
                }
            }

            // Bind the special action buttons safely
            if (btnEquals != null)
            {
                btnEquals.Click -= btnEquals_Click;
                btnEquals.Click += btnEquals_Click;
            }

            if (btnClear != null)
            {
                btnClear.Click -= btnClear_Click;
                btnClear.Click += btnClear_Click;
            }

            // Set up the default display state
            if (txtDisplay != null)
            {
                txtDisplay.Text = "0";
            }
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Clear display if we just clicked an operator or if it's currently a single "0"
            if ((txtDisplay.Text == "0") || (isOperationPerformed))
            {
                txtDisplay.Text = "";
            }

            isOperationPerformed = false;

            if (button.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                {
                    txtDisplay.Text += ".";
                }
            }
            else
            {
                txtDisplay.Text += button.Text;
            }
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (resultValue != 0)
            {
                // Allows chaining operations (e.g., 5 + 5 + 5)
                btnEquals.PerformClick();
                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                resultValue = double.Parse(txtDisplay.Text);
                isOperationPerformed = true;
            }
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            double currentValue = double.Parse(txtDisplay.Text);

            switch (operationPerformed)
            {
                case "+":
                    txtDisplay.Text = (resultValue + currentValue).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (resultValue - currentValue).ToString();
                    break;
                case "*":
                case "x": // Handles both styles of multiplication labels
                    txtDisplay.Text = (resultValue * currentValue).ToString();
                    break;
                case "/":
                    if (currentValue != 0)
                    {
                        txtDisplay.Text = (resultValue / currentValue).ToString();
                    }
                    else
                    {
                        txtDisplay.Text = "Error";
                    }
                    break;
                default:
                    break;
            }

            resultValue = double.Parse(txtDisplay.Text);
            operationPerformed = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
            isOperationPerformed = false;
        }
    }
}