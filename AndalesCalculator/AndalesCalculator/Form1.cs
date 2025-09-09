using static System.Net.Mime.MediaTypeNames;

namespace AndalesCalculator
{
    public partial class Form1 : Form
    {
        String currString = "";
        String savedString = "";
        double savedNum = 0;
        char operand;
        double res = 0;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Andales Calculator";
            this.BackColor = Color.FromArgb(176, 224, 230);
            InputField.BackColor = Color.FromArgb(224, 255, 255);
            label.BackColor = Color.FromArgb(224, 255, 255);
            Button[] buttonsNumbers = {button1, button2, button3, button4, button5, button6, button7, button8, button9, button0};
            Button[] operands = {buttonPlus, buttonMinus, buttonDvd, buttonMult};
            foreach (var btn in buttonsNumbers)
                btn.BackColor = Color.FromArgb(230, 242, 242);
            foreach (var btn in operands)
                btn.BackColor = Color.FromArgb(135, 206, 235);
            buttonDecimal.BackColor = Color.FromArgb(173, 216, 230);
            buttonEqual.BackColor = Color.FromArgb(70, 130, 180);
            buttonEqual.ForeColor = Color.White;
            buttonClear.BackColor = Color.FromArgb(255, 107, 107);
            buttonClear.ForeColor = Color.White;

        }

        private void label_TextChanged(object sender, EventArgs e)
        {
        }

        private void InputField_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string text = textBox.Text;

            if (e.KeyChar == (char)Keys.Back)
                return;

            if (char.IsDigit(e.KeyChar))
            {
                if (text == "0")
                {
                    if (e.KeyChar == '0')
                    {
                        e.Handled = true;
                        return;
                    }
                    else
                    {
                        textBox.Text = e.KeyChar.ToString();
                        textBox.SelectionStart = textBox.Text.Length;
                        e.Handled = true;
                        return;
                    }
                }
                return;
            }

            if (e.KeyChar == '.')
            {
                if (text.Length == 0 || text == "-")
                {
                    textBox.Text += "0.";
                    textBox.SelectionStart = textBox.Text.Length;
                    e.Handled = true;
                    return;
                }

                if (text.Contains("."))
                {
                    e.Handled = true;
                    return;
                }
                return;
            }

            if (e.KeyChar == '-')
            {
                if (text.Length == 0 || text == "0")
                {
                    textBox.Text = "-";
                    textBox.SelectionStart = textBox.Text.Length;
                    e.Handled = true;
                    return;
                }
            }

            if (e.KeyChar == '+' || e.KeyChar == '*' || e.KeyChar == '/' || e.KeyChar == '-')
            {
                if (text.Length > 0 && text != "-")
                {
                    savedString = text;
                    textBox.Text = "0";
                    operand = e.KeyChar;
                    label.Text = text + " " + operand;
                    savedNum = double.Parse(text);
                    e.Handled = true;
                    return;
                }

                e.Handled = true;
                return;
            }

            if (e.KeyChar == (char)Keys.Enter)
            {
                if(label.Text == "0")
                {
                    e.Handled = true;
                    return;
                }
                if (label.Text.Length > 0)
                {
                    if (operand == '+')
                        res = savedNum + double.Parse(text);
                    else if (operand == '-')
                        res = savedNum - double.Parse(text);
                    else if (operand == '*')
                        res = savedNum * double.Parse(text);
                    else if (operand == '/')
                    {
                        double divisor = double.Parse(text);

                        if (divisor == 0)
                        {
                            MessageBox.Show("Division by zero is not allowed!",
                                            "Error",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                            return;
                        }

                        res = savedNum / divisor;
                    }

                    textBox.Text = res.ToString("0.#####");
                    label.Text = "0";
                    operand = ' ';
                }
            }

            e.Handled = true;
        }

        private void InputField_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (string.IsNullOrEmpty(textBox.Text))
            {
                textBox.Text = "0";
                textBox.SelectionStart = textBox.Text.Length;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            String clicked = button.Text;

            if (InputField.Text == "0")
            {
                InputField.Text = clicked;
                return;
            }

            InputField.Text += clicked;
        }

        private void buttonOperands(Object sender, EventArgs e)
        {
            Button button = sender as Button;
            String str = button.Text.Trim();
            String text = InputField.Text;

            if (str == "-")
            {
                if (text.Length == 0 || text == "0")
                {
                    InputField.Text = "-";
                    InputField.SelectionStart = InputField.Text.Length;
                    return;
                }
            }

            if (str == "+" || str == "-" || str == "*" || str == "/")
            {
                if (text.Length > 0 && text != "-")
                {
                    savedString = text;
                    InputField.Text = "0";
                    operand = str[0];
                    label.Text = text + " " + operand;
                    savedNum = double.Parse(text);
                }
            }
        }

        private void buttonEquals(Object sender, EventArgs e)
        {
            TextBox textBox = InputField;
            String text = textBox.Text;
            if(label.Text == "0")
            {
                return;
            }
            if (label.Text.Length > 0)
            {
                if (operand == '+')
                    res = savedNum + double.Parse(text);
                else if (operand == '-')
                    res = savedNum - double.Parse(text);
                else if (operand == '*')
                    res = savedNum * double.Parse(text);
                else if (operand == '/')
                {
                    double divisor = double.Parse(text);

                    if (divisor == 0)
                    {
                        MessageBox.Show("Division by zero is not allowed!",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        return;
                    }

                    res = savedNum / divisor;
                }

                textBox.Text = res.ToString("0.#####");
                label.Text = "0";
                operand = ' ';
            }
        }

        private void buttonDecimals(object sender, EventArgs e)
        {
            TextBox textBox = InputField;
            String text = textBox.Text;

            if (text.Length == 0 || text == "-")
            {
                textBox.Text += "0.";
                textBox.SelectionStart = textBox.Text.Length;
                return;
            }

            if (text.Contains("."))
                return;

            textBox.Text += ".";
            textBox.SelectionStart = textBox.Text.Length;
        }

        private void buttonBackSpace(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(InputField.Text))
            {
                InputField.Text = InputField.Text.Substring(0, InputField.Text.Length - 1);
            }

            if (InputField.Text.Length == 0 || InputField.Text == "-")
            {
                InputField.Text = "0";
            }

            InputField.SelectionStart = InputField.Text.Length;
        }

        private void buttonClearAll(object sender, EventArgs e)
        {
            label.Text = "0";
            InputField.Text = "0";
            operand = ' ';
            res = 0;
            savedNum = 0;
        }
    }
}
