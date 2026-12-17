using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.ZhuravlevMV.Sprint6.Task7.V25.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task7.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            lines = lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

            rows = lines.Length;
            char sep = lines[0].Contains(";") ? ';' : ',';
            columns = lines[0].Split(sep).Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(sep);
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c].Trim());
                }
            }
            return arrayValues;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            openFileDialogTask.FileName = "InPutFileTask7V25.csv";
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask.FileName;
                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn.ColumnCount = columns;
                dataGridViewIn.RowCount = rows;
                dataGridViewOut.ColumnCount = columns;
                dataGridViewOut.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewIn.Columns[i].Width = 38;
                    dataGridViewOut.Columns[i].Width = 38;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewIn.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                groupBoxInput.Text = "Ввод данных: " + openFilePath;
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] arrayValues = ds.GetMatrix(openFilePath);

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewOut.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonSaveFile.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix.FileName;
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                int rowsCount = dataGridViewOut.RowCount;
                int columnsCount = dataGridViewOut.ColumnCount;
                string str = "";

                for (int i = 0; i < rowsCount; i++)
                {
                    for (int j = 0; j < columnsCount; j++)
                    {
                        if (j != columnsCount - 1)
                        {
                            str += dataGridViewOut.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str += dataGridViewOut.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }

                MessageBox.Show("Файл успешно сохранён!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИБКСб-26-1 Журавлев Михаил Владиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
