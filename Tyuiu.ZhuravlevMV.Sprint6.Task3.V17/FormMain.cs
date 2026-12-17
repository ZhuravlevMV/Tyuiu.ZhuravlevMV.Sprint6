using System;
using System.Windows.Forms;
using Tyuiu.ZhuravlevMV.Sprint6.Task3.V17.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task3.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            { 22, 32, -16, 24, 27 },
            { 3, -20, 24, -20, 25 },
            { 21, 17, -8, -19, 17 },
            { 8, 22, 28, 27, 19 },
            { 11, 20, 12, 27, 29 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrixIn.ColumnCount = columns;
            dataGridViewMatrixIn.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrixIn.Columns[i].Width = 45;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrixIn.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(mtrx);
            int rows = res.GetUpperBound(0) + 1;
            int columns = res.Length / rows;

            dataGridViewMatrixOut.ColumnCount = columns;
            dataGridViewMatrixOut.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrixOut.Columns[i].Width = 45;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrixOut.Rows[i].Cells[j].Value = Convert.ToString(res[i, j]);
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИБКСб-26-1 Журавлев Михаил Владиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
