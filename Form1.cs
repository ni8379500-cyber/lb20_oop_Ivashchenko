using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lb20_oop_Ivashchenko
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        struct FuzzyNumber
        {
            public double A;
            public double B;

            public FuzzyNumber(double a, double b)
            {
                A = a;
                B = b;
            }
        }
        FuzzyNumber Divide(FuzzyNumber x, FuzzyNumber y)
        {
            if (y.A == 0 || y.B == 0)
                throw new DivideByZeroException("Помилка: ділення на 0!");

            return new FuzzyNumber(x.A / y.B, x.B / y.A);
        }
        private void buttonResult_Click(object sender, EventArgs e)
        {
            // Перевірка введення
            if (!double.TryParse(textBoxA1.Text, out double a1))
            {
                MessageBox.Show("Неправильно введене значення в A1");
                return;
            }

            if (!double.TryParse(textBoxA2.Text, out double a2))
            {
                MessageBox.Show("Неправильно введене значення в A2");
                return;
            }

            if (!double.TryParse(textBoxB1.Text, out double b1))
            {
                MessageBox.Show("Неправильно введене значення в B1");
                return;
            }

            if (!double.TryParse(textBoxB2.Text, out double b2))
            {
                MessageBox.Show("Неправильно введене значення в B2");
                return;
            }

            try
            {
                FuzzyNumber A = new FuzzyNumber(a1, a2);
                FuzzyNumber B = new FuzzyNumber(b1, b2);

                FuzzyNumber result = Divide(A, B);

                textBoxResult.Text = $"({result.A}; {result.B})";
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Інша помилка: " + ex.Message);
            }
        }

        // Кнопка "Очистити"
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxA1.Clear();
            textBoxA2.Clear();
            textBoxB1.Clear();
            textBoxB2.Clear();
            textBoxResult.Clear();

            textBoxA1.Focus();
        }
    }
}