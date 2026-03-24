namespace SLNE.Client
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.NumericUpDown numericSize;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.Button btnTestLarge;
        private System.Windows.Forms.Button btnAddServer;
        private System.Windows.Forms.DataGridView dgvMatrix;
        private System.Windows.Forms.DataGridView dgvB;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListBox lbServers;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.GroupBox groupBoxParams;
        private System.Windows.Forms.GroupBox groupBoxServers;
        private System.Windows.Forms.GroupBox groupBoxMatrix;
        private System.Windows.Forms.GroupBox groupBoxB;
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxMode;
        private System.Windows.Forms.RadioButton radioSequential;
        private System.Windows.Forms.RadioButton radioParallel;
        private System.Windows.Forms.RadioButton radioBoth;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.numericSize = new System.Windows.Forms.NumericUpDown();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnSolve = new System.Windows.Forms.Button();
            this.btnCompare = new System.Windows.Forms.Button();
            this.btnTestLarge = new System.Windows.Forms.Button();
            this.btnAddServer = new System.Windows.Forms.Button();
            this.dgvMatrix = new System.Windows.Forms.DataGridView();
            this.dgvB = new System.Windows.Forms.DataGridView();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lbServers = new System.Windows.Forms.ListBox();
            this.txtServerIP = new System.Windows.Forms.TextBox();
            this.groupBoxParams = new System.Windows.Forms.GroupBox();
            this.groupBoxServers = new System.Windows.Forms.GroupBox();
            this.groupBoxMatrix = new System.Windows.Forms.GroupBox();
            this.groupBoxB = new System.Windows.Forms.GroupBox();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numericSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvB)).BeginInit();
            this.groupBoxParams.SuspendLayout();
            this.groupBoxServers.SuspendLayout();
            this.groupBoxMatrix.SuspendLayout();
            this.groupBoxB.SuspendLayout();
            this.groupBoxResults.SuspendLayout();
            this.SuspendLayout();

            this.groupBoxParams.Controls.Add(this.label1);
            this.groupBoxParams.Controls.Add(this.numericSize);
            this.groupBoxParams.Controls.Add(this.btnGenerate);
            this.groupBoxParams.Location = new System.Drawing.Point(12, 12);
            this.groupBoxParams.Name = "groupBoxParams";
            this.groupBoxParams.Size = new System.Drawing.Size(400, 100);
            this.groupBoxParams.TabIndex = 0;
            this.groupBoxParams.TabStop = false;
            this.groupBoxParams.Text = "Параметры задачи (макс. 5000)";

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Размерность матрицы:";

            this.numericSize.Location = new System.Drawing.Point(150, 27);
            this.numericSize.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numericSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericSize.Name = "numericSize";
            this.numericSize.Size = new System.Drawing.Size(100, 23);
            this.numericSize.TabIndex = 1;
            this.numericSize.Value = new decimal(new int[] { 100, 0, 0, 0 });

            this.btnGenerate.Location = new System.Drawing.Point(260, 25);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(130, 25);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Сгенерировать";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            this.groupBoxServers.Controls.Add(this.lbServers);
            this.groupBoxServers.Location = new System.Drawing.Point(420, 12);
            this.groupBoxServers.Name = "groupBoxServers";
            this.groupBoxServers.Size = new System.Drawing.Size(200, 100);
            this.groupBoxServers.TabIndex = 1;
            this.groupBoxServers.TabStop = false;
            this.groupBoxServers.Text = "Серверы";

            this.lbServers.Location = new System.Drawing.Point(10, 25);
            this.lbServers.Name = "lbServers";
            this.lbServers.Size = new System.Drawing.Size(180, 60);
            this.lbServers.TabIndex = 0;

            this.txtServerIP.Location = new System.Drawing.Point(630, 25);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(120, 23);
            this.txtServerIP.TabIndex = 8;
            this.txtServerIP.Text = "127.0.0.1";

            this.btnAddServer.Location = new System.Drawing.Point(630, 55);
            this.btnAddServer.Name = "btnAddServer";
            this.btnAddServer.Size = new System.Drawing.Size(120, 30);
            this.btnAddServer.TabIndex = 9;
            this.btnAddServer.Text = "Добавить сервер";
            this.btnAddServer.UseVisualStyleBackColor = true;
            this.btnAddServer.Click += new System.EventHandler(this.btnAddServer_Click);

            this.groupBoxMatrix.Controls.Add(this.dgvMatrix);
            this.groupBoxMatrix.Location = new System.Drawing.Point(12, 120);
            this.groupBoxMatrix.Name = "groupBoxMatrix";
            this.groupBoxMatrix.Size = new System.Drawing.Size(500, 250);
            this.groupBoxMatrix.TabIndex = 2;
            this.groupBoxMatrix.TabStop = false;
            this.groupBoxMatrix.Text = "Матрица A";

            this.dgvMatrix.AllowUserToAddRows = false;
            this.dgvMatrix.AllowUserToDeleteRows = false;
            this.dgvMatrix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMatrix.Location = new System.Drawing.Point(3, 19);
            this.dgvMatrix.Name = "dgvMatrix";
            this.dgvMatrix.ReadOnly = true;
            this.dgvMatrix.RowHeadersVisible = false;
            this.dgvMatrix.RowTemplate.Height = 25;
            this.dgvMatrix.Size = new System.Drawing.Size(494, 228);
            this.dgvMatrix.TabIndex = 0;

            this.groupBoxB.Controls.Add(this.dgvB);
            this.groupBoxB.Location = new System.Drawing.Point(520, 120);
            this.groupBoxB.Name = "groupBoxB";
            this.groupBoxB.Size = new System.Drawing.Size(150, 250);
            this.groupBoxB.TabIndex = 3;
            this.groupBoxB.TabStop = false;
            this.groupBoxB.Text = "Вектор B";

            this.dgvB.AllowUserToAddRows = false;
            this.dgvB.AllowUserToDeleteRows = false;
            this.dgvB.ColumnCount = 1;
            this.dgvB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvB.Columns[0].HeaderText = "B[i]";
            this.dgvB.Columns[0].Width = 100;
            this.dgvB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvB.Location = new System.Drawing.Point(3, 19);
            this.dgvB.Name = "dgvB";
            this.dgvB.ReadOnly = true;
            this.dgvB.RowHeadersVisible = false;
            this.dgvB.RowTemplate.Height = 25;
            this.dgvB.Size = new System.Drawing.Size(144, 228);
            this.dgvB.TabIndex = 0;

            this.btnSolve.Location = new System.Drawing.Point(12, 380);
            this.btnSolve.Name = "btnSolve";
            this.btnSolve.Size = new System.Drawing.Size(150, 40);
            this.btnSolve.TabIndex = 4;
            this.btnSolve.Text = "Решить на сервере";
            this.btnSolve.UseVisualStyleBackColor = true;
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);

            this.btnCompare.Location = new System.Drawing.Point(170, 380);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(150, 40);
            this.btnCompare.TabIndex = 5;
            this.btnCompare.Text = "Сравнить методы";
            this.btnCompare.UseVisualStyleBackColor = true;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);

            this.btnTestLarge.Location = new System.Drawing.Point(330, 380);
            this.btnTestLarge.Name = "btnTestLarge";
            this.btnTestLarge.Size = new System.Drawing.Size(150, 40);
            this.btnTestLarge.TabIndex = 10;
            this.btnTestLarge.Text = "Нагрузочный тест";
            this.btnTestLarge.UseVisualStyleBackColor = true;
            this.btnTestLarge.Click += new System.EventHandler(this.btnTestLarge_Click);

            this.groupBoxMode = new System.Windows.Forms.GroupBox();
            this.radioSequential = new System.Windows.Forms.RadioButton();
            this.radioParallel = new System.Windows.Forms.RadioButton();
            this.radioBoth = new System.Windows.Forms.RadioButton();

            // groupBoxMode
            this.groupBoxMode.Controls.Add(this.radioSequential);
            this.groupBoxMode.Controls.Add(this.radioParallel);
            this.groupBoxMode.Controls.Add(this.radioBoth);
            this.groupBoxMode.Location = new System.Drawing.Point(500, 380);
            this.groupBoxMode.Name = "groupBoxMode";
            this.groupBoxMode.Size = new System.Drawing.Size(250, 50);
            this.groupBoxMode.TabIndex = 11;
            this.groupBoxMode.TabStop = false;
            this.groupBoxMode.Text = "Режим решения";

            // radioSequential
            this.radioSequential.AutoSize = true;
            this.radioSequential.Location = new System.Drawing.Point(10, 20);
            this.radioSequential.Name = "radioSequential";
            this.radioSequential.Size = new System.Drawing.Size(75, 19);
            this.radioSequential.TabIndex = 0;
            this.radioSequential.Text = "Однопот.";
            this.radioSequential.UseVisualStyleBackColor = true;

            // radioParallel
            this.radioParallel.AutoSize = true;
            this.radioParallel.Location = new System.Drawing.Point(90, 20);
            this.radioParallel.Name = "radioParallel";
            this.radioParallel.Size = new System.Drawing.Size(80, 19);
            this.radioParallel.TabIndex = 1;
            this.radioParallel.Text = "Многопот.";
            this.radioParallel.UseVisualStyleBackColor = true;

            // radioBoth
            this.radioBoth.AutoSize = true;
            this.radioBoth.Checked = true;
            this.radioBoth.Location = new System.Drawing.Point(175, 20);
            this.radioBoth.Name = "radioBoth";
            this.radioBoth.Size = new System.Drawing.Size(65, 19);
            this.radioBoth.TabIndex = 2;
            this.radioBoth.TabStop = true;
            this.radioBoth.Text = "Оба";
            this.radioBoth.UseVisualStyleBackColor = true;

            // Добавить в Controls
            this.Controls.Add(this.groupBoxMode);
            this.groupBoxResults.Controls.Add(this.richTextBox1);
            this.groupBoxResults.Location = new System.Drawing.Point(12, 430);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(760, 180);
            this.groupBoxResults.TabIndex = 6;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Результаты";

            this.richTextBox1.BackColor = System.Drawing.Color.White;
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBox1.Location = new System.Drawing.Point(3, 19);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(754, 158);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 620);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(81, 15);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Статус: Готов";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 661);
            this.Controls.Add(this.btnTestLarge);
            this.Controls.Add(this.txtServerIP);
            this.Controls.Add(this.btnAddServer);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.btnCompare);
            this.Controls.Add(this.btnSolve);
            this.Controls.Add(this.groupBoxB);
            this.Controls.Add(this.groupBoxMatrix);
            this.Controls.Add(this.groupBoxServers);
            this.Controls.Add(this.groupBoxParams);
            this.Name = "Form1";
            this.Text = "Клиент LU-разложения (до 5000)";

            ((System.ComponentModel.ISupportInitialize)(this.numericSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvB)).EndInit();
            this.groupBoxParams.ResumeLayout(false);
            this.groupBoxParams.PerformLayout();
            this.groupBoxServers.ResumeLayout(false);
            this.groupBoxMatrix.ResumeLayout(false);
            this.groupBoxB.ResumeLayout(false);
            this.groupBoxResults.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}