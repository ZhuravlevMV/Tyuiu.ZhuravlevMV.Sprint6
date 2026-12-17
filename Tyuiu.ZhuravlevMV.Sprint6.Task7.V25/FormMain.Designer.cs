namespace Tyuiu.ZhuravlevMV.Sprint6.Task7.V25
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.DataGridView dataGridViewIn;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.DataGridView dataGridViewOut;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonSaveFile;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix;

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
            this.dataGridViewIn = new System.Windows.Forms.DataGridView();
            this.groupBoxOutput = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut = new System.Windows.Forms.DataGridView();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonSaveFile = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.openFileDialogTask = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialogMatrix = new System.Windows.Forms.SaveFileDialog();
            this.groupBoxTask.SuspendLayout();
            this.groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn)).BeginInit();
            this.groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut)).BeginInit();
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
            this.labelTask.Text = "Дан файл InPutFileTask7V25.csv с матрицей целых чисел. Загрузить файл через openFileDialog в dataGridViewIn. Изменить в седьмом столбце элементы кратные 5 на 2. Вывести результат в dataGridViewOut и сохранить в OutPutFileTask7.csv через saveFileDialog.";

            // groupBoxInput
            this.groupBoxInput.Controls.Add(this.dataGridViewIn);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 102);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(370, 290);
            this.groupBoxInput.TabIndex = 1;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Ввод данных";

            // dataGridViewIn
            this.dataGridViewIn.AllowUserToAddRows = false;
            this.dataGridViewIn.ColumnHeadersVisible = false;
            this.dataGridViewIn.Location = new System.Drawing.Point(12, 22);
            this.dataGridViewIn.Name = "dataGridViewIn";
            this.dataGridViewIn.ReadOnly = true;
            this.dataGridViewIn.RowHeadersVisible = false;
            this.dataGridViewIn.Size = new System.Drawing.Size(346, 255);

            // groupBoxOutput
            this.groupBoxOutput.Controls.Add(this.dataGridViewOut);
            this.groupBoxOutput.Location = new System.Drawing.Point(402, 102);
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Size = new System.Drawing.Size(370, 290);
            this.groupBoxOutput.TabIndex = 2;
            this.groupBoxOutput.TabStop = false;
            this.groupBoxOutput.Text = "Вывод данных";

            // dataGridViewOut
            this.dataGridViewOut.AllowUserToAddRows = false;
            this.dataGridViewOut.ColumnHeadersVisible = false;
            this.dataGridViewOut.Location = new System.Drawing.Point(12, 22);
            this.dataGridViewOut.Name = "dataGridViewOut";
            this.dataGridViewOut.ReadOnly = true;
            this.dataGridViewOut.RowHeadersVisible = false;
            this.dataGridViewOut.Size = new System.Drawing.Size(346, 255);

            // buttonOpenFile
            this.buttonOpenFile.Location = new System.Drawing.Point(12, 405);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(140, 35);
            this.buttonOpenFile.Text = "Открыть файл";
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);

            // buttonDone
            this.buttonDone.Enabled = false;
            this.buttonDone.Location = new System.Drawing.Point(165, 405);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(140, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            // buttonSaveFile
            this.buttonSaveFile.Enabled = false;
            this.buttonSaveFile.Location = new System.Drawing.Point(318, 405);
            this.buttonSaveFile.Name = "buttonSaveFile";
            this.buttonSaveFile.Size = new System.Drawing.Size(140, 35);
            this.buttonSaveFile.Text = "Сохранить файл";
            this.buttonSaveFile.Click += new System.EventHandler(this.buttonSaveFile_Click);

            // buttonHelp
            this.buttonHelp.Location = new System.Drawing.Point(722, 405);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(50, 35);
            this.buttonHelp.Text = "?";
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            // FormMain
            this.ClientSize = new System.Drawing.Size(784, 452);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonSaveFile);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.buttonOpenFile);
            this.Controls.Add(this.groupBoxOutput);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxTask);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 7 | Вариант 25 | Журавлев М. В.";
            this.groupBoxTask.ResumeLayout(false);
            this.groupBoxInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn)).EndInit();
            this.groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
