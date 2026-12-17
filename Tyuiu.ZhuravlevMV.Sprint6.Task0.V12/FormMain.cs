using System;
using System.Windows.Forms;
using Tyuiu.ZhuravlevMV.Sprint6.Task0.V12.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task0.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ИБКСб-26-1 Журавлев Михаил Владиславович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
