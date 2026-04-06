using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        Label display;
        double firstNumber = 0;
        string op = "";
        bool newEntry = true;

        public Form1()
        {
            this.Text = "Calculator";
            this.Size = new Size(320, 480);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 30);

            display = new Label();
            display.Size = new Size(280, 60);
            display.Location = new Point(10, 10);
            display.Text = "0";
            display.Font = new Font("Arial", 28, FontStyle.Bold);
            display.TextAlign = ContentAlignment.MiddleRight;
            display.BackColor = Color.Black;
            display.ForeColor = Color.White;
            this.Controls.Add(display);

            string[,] buttons = {
                {"C",  "±",  "%",  "÷"},
                {"7",  "8",  "9",  "×"},
                {"4",  "5",  "6",  "−"},
                {"1",  "2",  "3",  "+"},
                {"0",  "",   ".",  "="}
            };

            int bw = 65, bh = 65, startX = 10, startY = 85;

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    string label = buttons[row, col];
                    if (label == "") continue;

                    Button btn = new Button();
                    btn.Text = label;
                    btn.Font = new Font("Arial", 18, FontStyle.Bold);
                    btn.Size = (label == "0")
                        ? new Size(bw * 2 + 5, bh)
                        : new Size(bw, bh);
                    btn.Location = new Point(startX + col * (bw + 5),
                                             startY + row * (bh + 5));
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    if (label == "=" || label == "÷" || label == "×"
                        || label == "−" || label == "+")
                    {
                        btn.BackColor = Color.FromArgb(255, 149, 0);
                        btn.ForeColor = Color.White;
                    }
                    else if (label == "C" || label == "±" || label == "%")
                    {
                        btn.BackColor = Color.FromArgb(80, 80, 80);
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(50, 50, 50);
                        btn.ForeColor = Color.White;
                    }

                    btn.Click += Btn_Click;
                    this.Controls.Add(btn);
                }
            }
        }

        void Btn_Click(object? sender, EventArgs e)
        {
            string t = ((Button)sender).Text;

            if (t == "C") { display.Text = "0"; firstNumber = 0; op = ""; newEntry = true; }
            else if (t == "±") { if (double.TryParse(display.Text, out double v)) display.Text = (-v).ToString(); }
            else if (t == "%") { if (double.TryParse(display.Text, out double v)) display.Text = (v / 100).ToString(); }
            else if (t == "÷" || t == "×" || t == "−" || t == "+")
            {
                firstNumber = double.Parse(display.Text);
                op = t; newEntry = true;
            }
            else if (t == "=")
            {
                double second = double.Parse(display.Text);
                double result = op switch {
                    "+" => firstNumber + second,
                    "−" => firstNumber - second,
                    "×" => firstNumber * second,
                    "÷" => second != 0 ? firstNumber / second : double.NaN,
                    _ => second
                };
                display.Text = double.IsNaN(result) ? "Error" : result.ToString();
                newEntry = true;
            }
            else if (t == ".")
            {
                if (newEntry) { display.Text = "0."; newEntry = false; }
                else if (!display.Text.Contains(".")) display.Text += ".";
            }
            else
            {
                display.Text = (newEntry || display.Text == "0") ? t : display.Text + t;
                newEntry = false;
            }
        }

        
    }
}