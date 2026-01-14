using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator_App
{
    public partial class CalculatorForm : Form
    {
        double storedValue = 0;
        string pendingOperator = "";
        bool isNewEntry = true;

        private double PerformCalculation(double num1, double num2, string op)
        {
            switch (op)
            {
                case "+":
                    return num1 + num2;
                case "-":
                    return num1 - num2;
                case "×":
                case "*":
                    return num1 * num2;
                case "÷":
                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return num1;
                    }
                    return num1 / num2;
                default:
                    return num2;
            }
        }
        private void ApplyPendingOperation()
        {
            double currentValue = Convert.ToDouble(txtDisplay.Text);

            switch (pendingOperator)
            {
                case "+":
                    storedValue += currentValue;
                    break;
                case "-":
                    storedValue -= currentValue;
                    break;
                case "×":
                case "*":
                    storedValue *= currentValue;
                    break;
                case "÷":
                case "/":
                    if (currentValue == 0)
                    {
                        MessageBox.Show("Cannot divide by zero");
                        return;
                    }
                    storedValue /= currentValue;
                    break;
                default:
                    storedValue = currentValue;
                    break;
            }

            txtDisplay.Text = storedValue.ToString();
        }
        private void SimulateButtonClick(string buttonText)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn && btn.Text == buttonText)
                {
                    btn.PerformClick();
                    return;
                }
            }
        }


        public CalculatorForm()
        {
            InitializeComponent();
        }

        private void CalculatorForm_Load(object sender, EventArgs e)
        {

        }
        private void btnBack_Click(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
        private void btnSubtract_Click(object sender, EventArgs e)
        {

        }
        private void btnMultiply_Click(object sender, EventArgs e)
        {

        }
        private void btnDivide_Click(object sender, EventArgs e)
        {

        }
        private void btnEquals_Click(object sender, EventArgs e)
        {

        }
        private void btnDecimal_Click(object sender, EventArgs e)
        {

        }
        private void btnClear_Click(object sender, EventArgs e)
        {

        }
        private void btn4_Click(object sender, EventArgs e)
        {

        }
        private void btn7_Click(object sender, EventArgs e)
        {

        }
        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (isNewEntry)
            {
                txtDisplay.Text = btn.Text;
                isNewEntry = false;
            }
            else
                txtDisplay.Text += btn.Text;

        }
        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (!isNewEntry)
                ApplyPendingOperation();

            pendingOperator = btn.Text;
            isNewEntry = true;
        }
        private void EqualsButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(pendingOperator))
            {
                ApplyPendingOperation();
                pendingOperator = "";
            }

            isNewEntry = true;
        }
        private void ClearButton_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            storedValue = 0;
            pendingOperator = "";
            isNewEntry = true;
        }
        private void DecimalButton_Click(object sender, EventArgs e)
        {
            if (isNewEntry)
            {
                txtDisplay.Text = "0.";
                isNewEntry = false;
            }
            else if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text += ".";
        }
        private void BackspaceButton_Click(object sender, EventArgs e)
        {
            if (isNewEntry)
                return;

            if (txtDisplay.Text.Length > 1)
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);

            else
            {
                txtDisplay.Text = "0";
                isNewEntry = true;
            }
        }
        private void PercentButton_Click(object sender, EventArgs e)
        {
            double value = Convert.ToDouble(txtDisplay.Text);

            if (string.IsNullOrEmpty(pendingOperator))
            {
                value /= 100;
                txtDisplay.Text = value.ToString();
                isNewEntry = false;
                return;
            }

            if (pendingOperator == "+" || pendingOperator == "-")
            {
                value = (storedValue * value) / 100;
                txtDisplay.Text = value.ToString();
                isNewEntry = false;
            }
            else // × or ÷
            {
                value /= 100;
                txtDisplay.Text = value.ToString();
                ApplyPendingOperation();
                isNewEntry = true;
            }
        }
        private void CalculatorForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Numbers (top row & numpad)
            if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) ||
                (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))
            {
                int digit = e.KeyCode >= Keys.NumPad0
                    ? e.KeyCode - Keys.NumPad0
                    : e.KeyCode - Keys.D0;

                SimulateButtonClick(digit.ToString());
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Add:
                case Keys.Oemplus when e.Shift:
                    SimulateButtonClick("+");
                    break;

                case Keys.Subtract:
                case Keys.OemMinus:
                    SimulateButtonClick("-");
                    break;

                case Keys.Multiply:
                    SimulateButtonClick("×");
                    break;

                case Keys.Divide:
                case Keys.OemQuestion:
                    SimulateButtonClick("÷");
                    break;

                case Keys.Enter:
                    EqualsButton_Click(this, EventArgs.Empty);
                    break;

                case Keys.Back:
                    BackspaceButton_Click(this, EventArgs.Empty);
                    break;

                case Keys.Escape:
                    ClearButton_Click(this, EventArgs.Empty);
                    break;

                case Keys.Decimal:
                case Keys.OemPeriod:
                    DecimalButton_Click(this, EventArgs.Empty);
                    break;

                case Keys.Oem5: // %
                    PercentButton_Click(this, EventArgs.Empty);
                    break;
            }
        }
    }
}
