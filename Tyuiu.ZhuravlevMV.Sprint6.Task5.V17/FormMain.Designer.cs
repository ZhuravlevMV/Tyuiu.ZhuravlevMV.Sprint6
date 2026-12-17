namespace Tyuiu.ZhuravlevMV.Sprint6.Task5.V17
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.DataGridView dataGridViewNums;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnValue;
        private System.Windows.Forms.GroupBox groupBoxChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBoxTask = new System.Windows.Forms.GroupBox();
            this.labelTask = new System.Windows.Forms.Label();
            this.groupBoxOutput = new System.Windows.Forms.GroupBox();
            this.dataGridViewNums = new System.Windows.Forms.DataGridView();
            this.ColumnIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxChart = new System.Windows.Forms.GroupBox();
            this.chartDiag = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.openFileDialogTask = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxTask.SuspendLayout();
            this.groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums)).BeginInit();
            this.groupBoxChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDiag)).BeginInit();
            this.SuspendLayout();

            // groupBoxTask
            this.groupBoxTask.Controls.Add(this.labelTask);
            this.groupBoxTask.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask.Name = "groupBoxTask";
            this.groupBoxTask.Size = new System.Drawing.Size(760, 80);
            this.groupBoxTask.TabIndex = 0;
            this.groupBoxTask.TabStop = false;
            this.groupBoxTask.Text = "Условие";

            // labelTask
            this.labelTask.Location = new System.Drawing.Point(15, 22);
            this.labelTask.Name = "labelTask";
            this.labelTask.Size = new System.Drawing.Size(730, 50);
            this.labelTask.Text = "Прочитать данные из файла InPutFileTask5V17.txt. Вывести в DataGridView все отрицательные числа. Построить диаграмму по этим значениям. У вещественных значений округлить до трёх знаков после запятой.";

            // groupBoxOutput
            this.groupBoxOutput.Controls.Add(this.dataGridViewNums);
            this.groupBoxOutput.Location = new System.Drawing.Point(12, 102);
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Size = new System.Drawing.Size(270, 300);
            this.groupBoxOutput.TabIndex = 1;
            this.groupBoxOutput.TabStop = false;
            this.groupBoxOutput.Text = "Вывод данных";

            // dataGridViewNums
            this.dataGridViewNums.AllowUserToAddRows = false;
            this.dataGridViewNums.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNums.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnIndex,
            this.ColumnValue});
            this.dataGridViewNums.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewNums.Name = "dataGridViewNums";
            this.dataGridViewNums.ReadOnly = true;
            this.dataGridViewNums.RowHeadersVisible = false;
            this.dataGridViewNums.Size = new System.Drawing.Size(240, 260);

            // ColumnIndex
            this.ColumnIndex.HeaderText = "№";
            this.ColumnIndex.Name = "ColumnIndex";
            this.ColumnIndex.ReadOnly = true;
            this.ColumnIndex.Width = 70;

            // ColumnValue
            this.ColumnValue.HeaderText = "Значение";
            this.ColumnValue.Name = "ColumnValue";
            this.ColumnValue.ReadOnly = true;
            this.ColumnValue.Width = 150;

            // groupBoxChart
            this.groupBoxChart.Controls.Add(this.chartDiag);
            this.groupBoxChart.Location = new System.Drawing.Point(295, 102);
            this.groupBoxChart.Name = "groupBoxChart";
            this.groupBoxChart.Size = new System.Drawing.Size(477, 300);
            this.groupBoxChart.TabIndex = 2;
            this.groupBoxChart.TabStop = false;
            this.groupBoxChart.Text = "Диаграмма";

            // chartDiag
            chartArea1.Name = "ChartArea1";
            this.chartDiag.ChartAreas.Add(chartArea1);
            this.chartDiag.Location = new System.Drawing.Point(12, 22);
            this.chartDiag.Name = "chartDiag";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            this.chartDiag.Series.Add(series1);
            this.chartDiag.Size = new System.Drawing.Size(453, 265);

            // buttonOpenFile
            this.buttonOpenFile.Location = new System.Drawing.Point(12, 415);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(150, 35);
            this.buttonOpenFile.Text = "Открыть файл";
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);

            // buttonDone
            this.buttonDone.Location = new System.Drawing.Point(175, 415);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(150, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            // buttonHelp
            this.buttonHelp.Location = new System.Drawing.Point(722, 415);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(50, 35);
            this.buttonHelp.Text = "?";
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            // FormMain
            this.ClientSize = new System.Drawing.Size(784, 462);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.buttonOpenFile);
            this.Controls.Add(this.groupBoxChart);
            this.Controls.Add(this.groupBoxOutput);
            this.Controls.Add(this.groupBoxTask);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 5 | Вариант 17 | Журавлев М. В.";
            this.groupBoxTask.ResumeLayout(false);
            this.groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums)).EndInit();
            this.groupBoxChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDiag)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
