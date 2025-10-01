namespace estacionamento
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
            label1 = new Label();
            txtplaca = new TextBox();
            label2 = new Label();
            txtcor = new TextBox();
            label3 = new Label();
            txtmodelo = new TextBox();
            chkentrada = new CheckBox();
            chksaida = new CheckBox();
            btnconfirmar = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            txtid = new TextBox();
            label7 = new Label();
            label8 = new Label();
            dateTimePicker1 = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Dubai", 10.2F);
            label1.Location = new Point(58, 131);
            label1.Name = "label1";
            label1.Size = new Size(53, 29);
            label1.TabIndex = 0;
            label1.Text = "Placa:";
            // 
            // txtplaca
            // 
            txtplaca.Location = new Point(137, 131);
            txtplaca.Margin = new Padding(3, 5, 3, 5);
            txtplaca.Name = "txtplaca";
            txtplaca.Size = new Size(140, 36);
            txtplaca.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Dubai", 10.2F);
            label2.Location = new Point(62, 272);
            label2.Name = "label2";
            label2.Size = new Size(41, 29);
            label2.TabIndex = 2;
            label2.Text = "Cor:";
            // 
            // txtcor
            // 
            txtcor.Location = new Point(137, 269);
            txtcor.Margin = new Padding(3, 5, 3, 5);
            txtcor.Name = "txtcor";
            txtcor.Size = new Size(140, 36);
            txtcor.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Dubai", 10.2F);
            label3.Location = new Point(58, 200);
            label3.Name = "label3";
            label3.Size = new Size(69, 29);
            label3.TabIndex = 5;
            label3.Text = "Modelo:";
            // 
            // txtmodelo
            // 
            txtmodelo.Location = new Point(137, 200);
            txtmodelo.Margin = new Padding(3, 5, 3, 5);
            txtmodelo.Name = "txtmodelo";
            txtmodelo.Size = new Size(140, 36);
            txtmodelo.TabIndex = 6;
            // 
            // chkentrada
            // 
            chkentrada.AutoSize = true;
            chkentrada.Font = new Font("Dubai", 9F);
            chkentrada.Location = new Point(62, 390);
            chkentrada.Margin = new Padding(3, 5, 3, 5);
            chkentrada.Name = "chkentrada";
            chkentrada.Size = new Size(81, 29);
            chkentrada.TabIndex = 7;
            chkentrada.Text = "entrada";
            chkentrada.UseVisualStyleBackColor = true;
            // 
            // chksaida
            // 
            chksaida.AutoSize = true;
            chksaida.Font = new Font("Dubai", 9F);
            chksaida.Location = new Point(177, 390);
            chksaida.Margin = new Padding(3, 5, 3, 5);
            chksaida.Name = "chksaida";
            chksaida.Size = new Size(65, 29);
            chksaida.TabIndex = 8;
            chksaida.Text = "saida";
            chksaida.UseVisualStyleBackColor = true;
            // 
            // btnconfirmar
            // 
            btnconfirmar.BackColor = Color.DarkOrchid;
            btnconfirmar.Cursor = Cursors.Hand;
            btnconfirmar.FlatStyle = FlatStyle.Flat;
            btnconfirmar.Font = new Font("Dubai", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnconfirmar.ForeColor = SystemColors.ButtonFace;
            btnconfirmar.Location = new Point(432, 476);
            btnconfirmar.Margin = new Padding(3, 5, 3, 5);
            btnconfirmar.Name = "btnconfirmar";
            btnconfirmar.Size = new Size(125, 36);
            btnconfirmar.TabIndex = 9;
            btnconfirmar.Text = "confirmar";
            btnconfirmar.UseVisualStyleBackColor = false;
            btnconfirmar.Click += btnconfirmar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 389);
            label4.Name = "label4";
            label4.Size = new Size(0, 29);
            label4.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Dubai", 10.2F);
            label5.Location = new Point(58, 483);
            label5.Name = "label5";
            label5.Size = new Size(164, 29);
            label5.TabIndex = 11;
            label5.Text = "Vaga: (ocupada/livre)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Dubai", 10.7999992F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(62, 30);
            label6.Name = "label6";
            label6.Size = new Size(122, 30);
            label6.TabIndex = 12;
            label6.Text = "Cadastro carro:";
            label6.Click += label6_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.DarkMagenta;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(432, 80);
            dataGridView1.Margin = new Padding(3, 5, 3, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(396, 251);
            dataGridView1.TabIndex = 13;
            // 
            // txtid
            // 
            txtid.Location = new Point(137, 75);
            txtid.Margin = new Padding(3, 5, 3, 5);
            txtid.Name = "txtid";
            txtid.Size = new Size(140, 36);
            txtid.TabIndex = 15;
            txtid.TextChanged += txtid_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Dubai", 10.2F);
            label7.Location = new Point(62, 79);
            label7.Name = "label7";
            label7.Size = new Size(31, 29);
            label7.TabIndex = 14;
            label7.Text = "ID:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Dubai", 10.2F);
            label8.Location = new Point(52, 345);
            label8.Name = "label8";
            label8.Size = new Size(51, 29);
            label8.TabIndex = 16;
            label8.Text = "Vaga:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(109, 338);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 36);
            dateTimePicker1.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(903, 573);
            Controls.Add(dateTimePicker1);
            Controls.Add(label8);
            Controls.Add(txtid);
            Controls.Add(label7);
            Controls.Add(dataGridView1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnconfirmar);
            Controls.Add(chksaida);
            Controls.Add(chkentrada);
            Controls.Add(txtmodelo);
            Controls.Add(label3);
            Controls.Add(txtcor);
            Controls.Add(label2);
            Controls.Add(txtplaca);
            Controls.Add(label1);
            Font = new Font("Dubai", 10.2F);
            Margin = new Padding(3, 5, 3, 5);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtplaca;
        private Label label2;
        private TextBox txtcor;
        private Label label3;
        private TextBox txtmodelo;
        private CheckBox chkentrada;
        private CheckBox chksaida;
        private Button btnconfirmar;
        private Label label4;
        private Label label5;
        private Label label6;
        private DataGridView dataGridView1;
        private TextBox txtid;
        private Label label7;
        private Label label8;
        private DateTimePicker dateTimePicker1;
    }
}
