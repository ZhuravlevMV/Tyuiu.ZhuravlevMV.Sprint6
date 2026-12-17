namespace Tyuiu.ZhuravlevMV.Sprint6.Task3.V17
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.DataGridView dataGridViewMatrixIn;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.DataGridView dataGridViewMatrixOut;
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
            this.dataGridViewMatrixIn = new System.Windows.Forms.DataGridView();
            this.groupBoxOutput = new System.Windows.Forms.GroupBox();
            this.dataGridViewMatrixOut = new System.Windows.Forms.DataGridView();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.groupBoxTask.SuspendLayout();
            this.groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixIn)).BeginInit();
            this.groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixOut)).BeginInit();
            this.SuspendLayout();

            // groupBoxTask
            this.groupBoxTask.Controls.Add(this.labelTask);
            this.groupBoxTask.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask.Name = "groupBoxTask";
            this.groupBoxTask.Size = new System.Drawing.Size(580, 80);
            this.groupBoxTask.TabIndex = 0;
            this.groupBoxTask.TabStop = false;
            this.groupBoxTask.Text = "Условие";

            // labelTask
            this.labelTask.Location = new System.Drawing.Point(15, 22);
            this.labelTask.Name = "labelTask";
            this.labelTask.Size = new System.Drawing.Size(550, 48);
            this.labelTask.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию в четвёртом столбце. Результат вывести в DataGridView.";

            // groupBoxInput
            this.groupBoxInput.Controls.Add(this.dataGridViewMatrixIn);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 105);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(280, 210);
            this.groupBoxInput.TabIndex = 1;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Ввод данных (исходный массив)";

            // dataGridViewMatrixIn
            this.dataGridViewMatrixIn.AllowUserToAddRows = false;
            this.dataGridViewMatrixIn.ColumnHeadersVisible = false;
            this.dataGridViewMatrixIn.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewMatrixIn.Name = "dataGridViewMatrixIn";
            this.dataGridViewMatrixIn.ReadOnly = true;
            this.dataGridViewMatrixIn.RowHeadersVisible = false;
            this.dataGridViewMatrixIn.Size = new System.Drawing.Size(250, 170);

            // groupBoxOutput
            this.groupBoxOutput.Controls.Add(this.dataGridViewMatrixOut);
            this.groupBoxOutput.Location = new System.Drawing.Point(312, 105);
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Size = new System.Drawing.Size(280, 210);
            this.groupBoxOutput.TabIndex = 2;
            this.groupBoxOutput.TabStop = false;
            this.groupBoxOutput.Text = "Вывод данных (результат)";

            // dataGridViewMatrixOut
            this.dataGridViewMatrixOut.AllowUserToAddRows = false;
            this.dataGridViewMatrixOut.ColumnHeadersVisible = false;
            this.dataGridViewMatrixOut.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewMatrixOut.Name = "dataGridViewMatrixOut";
            this.dataGridViewMatrixOut.ReadOnly = true;
            this.dataGridViewMatrixOut.RowHeadersVisible = false;
            this.dataGridViewMatrixOut.Size = new System.Drawing.Size(250, 170);

            // buttonHelp
            this.buttonHelp.Location = new System.Drawing.Point(410, 330);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(45, 35);
            this.buttonHelp.Text = "?";
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            // buttonDone
            this.buttonDone.Location = new System.Drawing.Point(465, 330);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(127, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            // FormMain
            this.ClientSize = new System.Drawing.Size(604, 380);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.groupBoxOutput);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxTask);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 3 | Вариант 17 | Журавлев М. В.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.groupBoxTask.ResumeLayout(false);
            this.groupBoxInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixIn)).EndInit();
            this.groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixOut)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
