namespace Tyuiu.ZhuravlevMV.Sprint6.Task2.V26
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.Label labelStartStep;
        private System.Windows.Forms.TextBox textBoxStartStep;
        private System.Windows.Forms.Label labelStopStep;
        private System.Windows.Forms.TextBox textBoxStopStep;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.DataGridView dataGridViewFunction;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnX;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnY;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.Button buttonDone;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxTask = new System.Windows.Forms.GroupBox();
            this.labelTask = new System.Windows.Forms.Label();
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.labelStartStep = new System.Windows.Forms.Label();
            this.textBoxStartStep = new System.Windows.Forms.TextBox();
            this.labelStopStep = new System.Windows.Forms.Label();
            this.textBoxStopStep = new System.Windows.Forms.TextBox();
            this.groupBoxOutput = new System.Windows.Forms.GroupBox();
            this.dataGridViewFunction = new System.Windows.Forms.DataGridView();
            this.ColumnX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.groupBoxTask.SuspendLayout();
            this.groupBoxInput.SuspendLayout();
            this.groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFunction)).BeginInit();
            this.SuspendLayout();

            // groupBoxTask
            this.groupBoxTask.Controls.Add(this.labelTask);
            this.groupBoxTask.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask.Name = "groupBoxTask";
            this.groupBoxTask.Size = new System.Drawing.Size(580, 95);
            this.groupBoxTask.TabIndex = 0;
            this.groupBoxTask.TabStop = false;
            this.groupBoxTask.Text = "Условие";

            // labelTask
            this.labelTask.Location = new System.Drawing.Point(15, 22);
            this.labelTask.Name = "labelTask";
            this.labelTask.Size = new System.Drawing.Size(550, 65);
            this.labelTask.Text = "Написать программу, которая выводит таблицу значений функции F(x) = sin(x) + cos(2x)/2 - 1,5x на заданном диапазоне [-5; 5] с шагом 1. Значения занести в DataGridView. Округлить до двух знаков после запятой.";

            // groupBoxInput
            this.groupBoxInput.Controls.Add(this.textBoxStopStep);
            this.groupBoxInput.Controls.Add(this.labelStopStep);
            this.groupBoxInput.Controls.Add(this.textBoxStartStep);
            this.groupBoxInput.Controls.Add(this.labelStartStep);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 118);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(250, 175);
            this.groupBoxInput.TabIndex = 1;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Ввод данных";

            // labelStartStep
            this.labelStartStep.AutoSize = true;
            this.labelStartStep.Location = new System.Drawing.Point(15, 30);
            this.labelStartStep.Name = "labelStartStep";
            this.labelStartStep.Text = "Начало отрезка:";

            // textBoxStartStep
            this.textBoxStartStep.Location = new System.Drawing.Point(18, 52);
            this.textBoxStartStep.Name = "textBoxStartStep";
            this.textBoxStartStep.Size = new System.Drawing.Size(140, 22);
            this.textBoxStartStep.Text = "-5";

            // labelStopStep
            this.labelStopStep.AutoSize = true;
            this.labelStopStep.Location = new System.Drawing.Point(15, 95);
            this.labelStopStep.Name = "labelStopStep";
            this.labelStopStep.Text = "Конец отрезка:";

            // textBoxStopStep
            this.textBoxStopStep.Location = new System.Drawing.Point(18, 117);
            this.textBoxStopStep.Name = "textBoxStopStep";
            this.textBoxStopStep.Size = new System.Drawing.Size(140, 22);
            this.textBoxStopStep.Text = "5";

            // groupBoxOutput
            this.groupBoxOutput.Controls.Add(this.dataGridViewFunction);
            this.groupBoxOutput.Location = new System.Drawing.Point(275, 118);
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Size = new System.Drawing.Size(317, 255);
            this.groupBoxOutput.TabIndex = 2;
            this.groupBoxOutput.TabStop = false;
            this.groupBoxOutput.Text = "Вывод данных";

            // dataGridViewFunction
            this.dataGridViewFunction.AllowUserToAddRows = false;
            this.dataGridViewFunction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFunction.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnX,
            this.ColumnY});
            this.dataGridViewFunction.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewFunction.Name = "dataGridViewFunction";
            this.dataGridViewFunction.ReadOnly = true;
            this.dataGridViewFunction.RowHeadersVisible = false;
            this.dataGridViewFunction.Size = new System.Drawing.Size(287, 215);

            // ColumnX
            this.ColumnX.HeaderText = "X";
            this.ColumnX.Name = "ColumnX";
            this.ColumnX.ReadOnly = true;
            this.ColumnX.Width = 130;

            // ColumnY
            this.ColumnY.HeaderText = "F(x)";
            this.ColumnY.Name = "ColumnY";
            this.ColumnY.ReadOnly = true;
            this.ColumnY.Width = 140;

            // buttonHelp
            this.buttonHelp.Location = new System.Drawing.Point(12, 310);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(45, 35);
            this.buttonHelp.Text = "?";
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            // buttonDone
            this.buttonDone.Location = new System.Drawing.Point(70, 310);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(192, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            // FormMain
            this.ClientSize = new System.Drawing.Size(604, 385);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.groupBoxOutput);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxTask);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 2 | Вариант 26 | Журавлев М. В.";
            this.groupBoxTask.ResumeLayout(false);
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            this.groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFunction)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
