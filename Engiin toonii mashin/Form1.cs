
using System;
using System.Windows.Forms;

namespace Engiin_toonii_mashin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnSubtract.Click += btnSubtract_Click;
            btnMultiply.Click += btnMultiply_Click;
            btnDivide.Click += btnDivide_Click;
            btnClear.Click += btnClear_Click;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Calculate("+");
        }

        private void btnSubtract_Click(object? sender, EventArgs e)
        {
            Calculate("-");
        }

        private void btnMultiply_Click(object? sender, EventArgs e)
        {
            Calculate("*");
        }

        private void btnDivide_Click(object? sender, EventArgs e)
        {
            Calculate("/");
        }

        private void Calculate(string operation)
        {
            double a, b;

            if (!double.TryParse(txtNumber1.Text, out a) ||
                !double.TryParse(txtNumber2.Text, out b))
            {
                MessageBox.Show("Хоёр тоогоо зөв оруулна уу!");
                return;
            }

            double result = 0;

            if (operation == "+")
                result = a + b;

            else if (operation == "-")
                result = a - b;

            else if (operation == "*")
                result = a * b;

            else if (operation == "/")
            {
                if (b == 0)
                {
                    MessageBox.Show("Тэгт хувааж болохгүй!");
                    return;
                }

                result = a / b;
            }

            lblResult.Text = "Үр дүн: " + result;
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtNumber1.Clear();
            txtNumber2.Clear();
            lblResult.Text = "Үр дүн: 0";
        }
    }
}