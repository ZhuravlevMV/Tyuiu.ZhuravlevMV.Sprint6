using System;
using System.Windows.Forms;
using Tyuiu.ZhuravlevMV.Sprint6.Task5.V17.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task5.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutFileTask5V17.txt";

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            openFileDialogTask.FileName = "InPutFileTask5V17.txt";
            openFileDialogTask.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask.FileName;
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewNums.Rows.Clear();
                chartDiag.Series[0].Points.Clear();

                this.chartDiag.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartDiag.ChartAreas[0].AxisY.Title = "Ось Y";

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewNums.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartDiag.Series[0].Points.AddXY(i, numsMass[i]);
                }
            }
            catch
            {
                MessageBox.Show("Не выбран файл или введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИБКСб-26-1 Журавлев Михаил Владиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
