using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR14_Plesko_CHerkina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            try
            {
                listBoxTab.Items.Clear();

                var a = Convert.ToDouble(textBoxA.Text);
                var b = Convert.ToDouble(textBoxB.Text);
                var h = Convert.ToDouble(textBoxH.Text);

                if (h <= 0)
                {
                    MessageBox.Show("Шаг h должен быть положительным числом!");
                    return;
                }

                if (a >= b)
                {
                    MessageBox.Show("Начальное значение a должно быть меньше конечного значения b!");
                    return;
                }

                double y;

                listBoxTab.Items.Add("x\t\ty");

                for (double x = a; x <= b; x += h)
                {
                    if (x >= 0.9)
                    {
                        y = 1 / Math.Pow((0.1 + x), 2);
                    }
                    else if (x >= 0 && x < 0.9)
                    {
                        y = 0.2 * x + 0.1;
                    }
                    else
                    {
                        y = Math.Pow(x, 2) + 0.2;
                    }

                    listBoxTab.Items.Add($"{Math.Round(x, 2)}\t\t{Math.Round(y, 2)}");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }
    }
}
