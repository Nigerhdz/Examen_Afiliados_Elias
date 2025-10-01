namespace Examen_Afiliados_Elias
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            NumeroAfiliados = new Label();
            FechaFinal = new DateTimePicker();
            FechaInicial = new DateTimePicker();
            Filtro = new CheckBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            Estado = new ComboBox();
            Municipio = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            Label = new Label();
            NombreArchivo = new TextBox();
            butBorrar = new Button();
            butCargar = new Button();
            dataGridView1 = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = SystemColors.Info;
            splitContainer1.Panel1.Controls.Add(NumeroAfiliados);
            splitContainer1.Panel1.Controls.Add(FechaFinal);
            splitContainer1.Panel1.Controls.Add(FechaInicial);
            splitContainer1.Panel1.Controls.Add(Filtro);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(Estado);
            splitContainer1.Panel1.Controls.Add(Municipio);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(Label);
            splitContainer1.Panel1.Controls.Add(NombreArchivo);
            splitContainer1.Panel1.Controls.Add(butBorrar);
            splitContainer1.Panel1.Controls.Add(butCargar);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = SystemColors.GradientActiveCaption;
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(800, 386);
            splitContainer1.SplitterDistance = 269;
            splitContainer1.TabIndex = 0;
            // 
            // NumeroAfiliados
            // 
            NumeroAfiliados.AutoSize = true;
            NumeroAfiliados.BackColor = SystemColors.ActiveCaption;
            NumeroAfiliados.Location = new Point(97, 299);
            NumeroAfiliados.Name = "NumeroAfiliados";
            NumeroAfiliados.Size = new Size(37, 15);
            NumeroAfiliados.TabIndex = 16;
            NumeroAfiliados.Text = "00000";
            // 
            // FechaFinal
            // 
            FechaFinal.Location = new Point(82, 239);
            FechaFinal.Name = "FechaFinal";
            FechaFinal.Size = new Size(165, 23);
            FechaFinal.TabIndex = 15;
            // 
            // FechaInicial
            // 
            FechaInicial.Location = new Point(82, 193);
            FechaInicial.Name = "FechaInicial";
            FechaInicial.Size = new Size(165, 23);
            FechaInicial.TabIndex = 14;
            // 
            // Filtro
            // 
            Filtro.AutoSize = true;
            Filtro.Location = new Point(151, 298);
            Filtro.Name = "Filtro";
            Filtro.Size = new Size(87, 19);
            Filtro.TabIndex = 13;
            Filtro.Text = "Filtro Fecha";
            Filtro.UseVisualStyleBackColor = true;
            Filtro.CheckedChanged += Filtro_CheckedChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 298);
            label5.Name = "label5";
            label5.Size = new Size(72, 15);
            label5.TabIndex = 12;
            label5.Text = "No.Afiliados";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(4, 245);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 9;
            label4.Text = "Fecha final";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(4, 193);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 8;
            label3.Text = "Fecha inicial";
            // 
            // Estado
            // 
            Estado.FormattingEnabled = true;
            Estado.Location = new Point(82, 147);
            Estado.Name = "Estado";
            Estado.Size = new Size(121, 23);
            Estado.TabIndex = 7;
            // 
            // Municipio
            // 
            Municipio.FormattingEnabled = true;
            Municipio.Location = new Point(82, 101);
            Municipio.Name = "Municipio";
            Municipio.Size = new Size(121, 23);
            Municipio.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 147);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 5;
            label2.Text = "Estado:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Archivo:";
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Location = new Point(4, 104);
            Label.Name = "Label";
            Label.Size = new Size(64, 15);
            Label.TabIndex = 4;
            Label.Text = "Municipio:";
            // 
            // NombreArchivo
            // 
            NombreArchivo.Location = new Point(69, 24);
            NombreArchivo.Name = "NombreArchivo";
            NombreArchivo.Size = new Size(157, 23);
            NombreArchivo.TabIndex = 1;
            // 
            // butBorrar
            // 
            butBorrar.BackColor = SystemColors.Info;
            butBorrar.Location = new Point(151, 59);
            butBorrar.Name = "butBorrar";
            butBorrar.Size = new Size(75, 23);
            butBorrar.TabIndex = 3;
            butBorrar.Text = "Borrar";
            butBorrar.UseVisualStyleBackColor = false;
            butBorrar.Click += butBorrar_Click;
            // 
            // butCargar
            // 
            butCargar.BackColor = SystemColors.Info;
            butCargar.Location = new Point(12, 59);
            butCargar.Name = "butCargar";
            butCargar.Size = new Size(75, 23);
            butCargar.TabIndex = 2;
            butCargar.Text = "Cargar";
            butCargar.UseVisualStyleBackColor = false;
            butCargar.Click += butCargar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ActiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(527, 386);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 386);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "Form1";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button butBorrar;
        private Button butCargar;
        private TextBox NombreArchivo;
        private Label label1;
        private Label label2;
        private Label Label;
        private Label label4;
        private Label label3;
        private ComboBox Estado;
        private ComboBox Municipio;
        private DataGridView dataGridView1;
        private CheckBox Filtro;
        private Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DateTimePicker FechaInicial;
        private Label NumeroAfiliados;
        private DateTimePicker FechaFinal;
    }
}
