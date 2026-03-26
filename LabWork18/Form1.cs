using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Lab18_Variant3
{
    public partial class Form1 : Form
    {
        private double[,] matrix;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSolveArray_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtArrayInput.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Введіть елементи одновимірного масиву.");
                    return;
                }

                double[] arr = input
                    .Split(new char[] { ' ', ',', ';', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                    .ToArray();

                if (arr.Length == 0)
                {
                    MessageBox.Show("Масив порожній.");
                    return;
                }

                double productNegative = 1;
                bool hasNegative = false;

                foreach (double item in arr)
                {
                    if (item < 0)
                    {
                        productNegative *= item;
                        hasNegative = true;
                    }
                }

                int maxIndex = 0;
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] > arr[maxIndex])
                        maxIndex = i;
                }

                double sumPositiveBeforeMax = 0;
                for (int i = 0; i < maxIndex; i++)
                {
                    if (arr[i] > 0)
                        sumPositiveBeforeMax += arr[i];
                }

                double[] reversed = (double[])arr.Clone();
                Array.Reverse(reversed);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Початковий масив:");
                sb.AppendLine(string.Join(" ", arr.Select(x => x.ToString(CultureInfo.InvariantCulture))));
                sb.AppendLine();

                sb.AppendLine("Добуток від'ємних елементів:");
                sb.AppendLine(hasNegative ? productNegative.ToString(CultureInfo.InvariantCulture) : "Від'ємних елементів немає");
                sb.AppendLine();

                sb.AppendLine("Сума додатних елементів до максимального елемента:");
                sb.AppendLine(sumPositiveBeforeMax.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine();

                sb.AppendLine("Масив у зворотному порядку:");
                sb.AppendLine(string.Join(" ", reversed.Select(x => x.ToString(CultureInfo.InvariantCulture))));

                txtArrayResult.Text = sb.ToString();
            }
            catch
            {
                MessageBox.Show("Помилка введення одновимірного масиву. Вводьте числа через пробіл.");
            }
        }

        private void btnCreateMatrix_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = int.Parse(txtRows.Text);
                int cols = int.Parse(txtCols.Text);

                if (rows <= 0 || cols <= 0)
                {
                    MessageBox.Show("Кількість рядків і стовпців повинна бути більшою за 0.");
                    return;
                }

                string input = txtMatrixInput.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Введіть елементи двовимірного масиву.");
                    return;
                }

                double[] values = input
                    .Split(new char[] { ' ', ',', ';', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                    .ToArray();

                if (values.Length != rows * cols)
                {
                    MessageBox.Show("Кількість введених елементів не відповідає розміру матриці.");
                    return;
                }

                matrix = new double[rows, cols];
                int index = 0;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        matrix[i, j] = values[index++];
                    }
                }

                txtMatrixResult.Text = MatrixToString(matrix);
            }
            catch
            {
                MessageBox.Show("Помилка створення двовимірного масиву.");
            }
        }

        private void btnShowSecondRowElement_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку створіть двовимірний масив.");
                return;
            }

            try
            {
                int colIndex = int.Parse(txtSecondRowCol.Text);

                if (matrix.GetLength(0) < 2)
                {
                    MessageBox.Show("У масиві немає другого рядка.");
                    return;
                }

                if (colIndex < 0 || colIndex >= matrix.GetLength(1))
                {
                    MessageBox.Show("Неправильний номер стовпця.");
                    return;
                }

                double value = matrix[1, colIndex];
                MessageBox.Show($"Елемент другого рядка [1, {colIndex}] = {value.ToString(CultureInfo.InvariantCulture)}");
            }
            catch
            {
                MessageBox.Show("Помилка введення номера стовпця.");
            }
        }

        private void btnShowAnyElement_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку створіть двовимірний масив.");
                return;
            }

            try
            {
                int rowIndex = int.Parse(txtAnyRow.Text);
                int colIndex = int.Parse(txtAnyCol.Text);

                if (rowIndex < 0 || rowIndex >= matrix.GetLength(0) ||
                    colIndex < 0 || colIndex >= matrix.GetLength(1))
                {
                    MessageBox.Show("Індекси виходять за межі масиву.");
                    return;
                }

                double value = matrix[rowIndex, colIndex];
                MessageBox.Show($"Елемент [{rowIndex}, {colIndex}] = {value.ToString(CultureInfo.InvariantCulture)}");
            }
            catch
            {
                MessageBox.Show("Помилка введення індексів.");
            }
        }

        private string MatrixToString(double[,] arr)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Двовимірний масив:");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    sb.Append(arr[i, j].ToString(CultureInfo.InvariantCulture).PadRight(10));
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}