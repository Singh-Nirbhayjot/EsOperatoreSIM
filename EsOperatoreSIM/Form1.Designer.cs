namespace EsOperatoreSIM
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            label1 = new Label();
            txtNumeroTelefono = new TextBox();
            txtCredito = new TextBox();
            txtDurata = new TextBox();
            txtDestinatario = new TextBox();
            txtCercaNumero = new TextBox();
            lstTelefonate = new ListBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnCreaSIM = new Button();
            btnAggiungiTelefonata = new Button();
            btnMinutiTotali = new Button();
            btnCercaNumero = new Button();
            btnStampaDati = new Button();
            label8 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(308, 9);
            label1.Name = "label1";
            label1.Size = new Size(198, 35);
            label1.TabIndex = 0;
            label1.Text = "OPERATORE SIM";
            // 
            // txtNumeroTelefono
            // 
            txtNumeroTelefono.Location = new Point(93, 126);
            txtNumeroTelefono.Name = "txtNumeroTelefono";
            txtNumeroTelefono.Size = new Size(177, 27);
            txtNumeroTelefono.TabIndex = 1;
            // 
            // txtCredito
            // 
            txtCredito.Location = new Point(93, 180);
            txtCredito.Name = "txtCredito";
            txtCredito.Size = new Size(125, 27);
            txtCredito.TabIndex = 2;
            // 
            // txtDurata
            // 
            txtDurata.Location = new Point(93, 240);
            txtDurata.Name = "txtDurata";
            txtDurata.Size = new Size(125, 27);
            txtDurata.TabIndex = 3;
            // 
            // txtDestinatario
            // 
            txtDestinatario.Location = new Point(93, 295);
            txtDestinatario.Name = "txtDestinatario";
            txtDestinatario.Size = new Size(177, 27);
            txtDestinatario.TabIndex = 4;
            // 
            // txtCercaNumero
            // 
            txtCercaNumero.Location = new Point(93, 350);
            txtCercaNumero.Name = "txtCercaNumero";
            txtCercaNumero.Size = new Size(177, 27);
            txtCercaNumero.TabIndex = 5;
            // 
            // lstTelefonate
            // 
            lstTelefonate.FormattingEnabled = true;
            lstTelefonate.Location = new Point(403, 102);
            lstTelefonate.Name = "lstTelefonate";
            lstTelefonate.Size = new Size(385, 304);
            lstTelefonate.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 102);
            label2.Name = "label2";
            label2.Size = new Size(140, 20);
            label2.TabIndex = 7;
            label2.Text = "Numero di telefono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(93, 157);
            label3.Name = "label3";
            label3.Size = new Size(136, 20);
            label3.TabIndex = 8;
            label3.Text = "Credito disponibile";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(222, 183);
            label4.Name = "label4";
            label4.Size = new Size(17, 20);
            label4.TabIndex = 9;
            label4.Text = "€";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(93, 217);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 10;
            label5.Text = "Durata";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(93, 272);
            label6.Name = "label6";
            label6.Size = new Size(90, 20);
            label6.TabIndex = 11;
            label6.Text = "Destinatario";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(93, 327);
            label7.Name = "label7";
            label7.Size = new Size(104, 20);
            label7.TabIndex = 12;
            label7.Text = "Cerca Numero";
            // 
            // btnCreaSIM
            // 
            btnCreaSIM.Location = new Point(280, 124);
            btnCreaSIM.Name = "btnCreaSIM";
            btnCreaSIM.Size = new Size(110, 29);
            btnCreaSIM.TabIndex = 13;
            btnCreaSIM.Text = "Crea SIM";
            btnCreaSIM.UseVisualStyleBackColor = true;
            btnCreaSIM.Click += btnCreaSIM_Click;
            // 
            // btnAggiungiTelefonata
            // 
            btnAggiungiTelefonata.Location = new Point(280, 238);
            btnAggiungiTelefonata.Name = "btnAggiungiTelefonata";
            btnAggiungiTelefonata.Size = new Size(110, 29);
            btnAggiungiTelefonata.TabIndex = 14;
            btnAggiungiTelefonata.Text = "Aggiungi";
            btnAggiungiTelefonata.UseVisualStyleBackColor = true;
            btnAggiungiTelefonata.Click += btnAggiungiTelefonata_Click;
            // 
            // btnMinutiTotali
            // 
            btnMinutiTotali.Location = new Point(403, 420);
            btnMinutiTotali.Name = "btnMinutiTotali";
            btnMinutiTotali.Size = new Size(120, 29);
            btnMinutiTotali.TabIndex = 15;
            btnMinutiTotali.Text = "Minuti Totali";
            btnMinutiTotali.UseVisualStyleBackColor = true;
            btnMinutiTotali.Click += btnMinutiTotali_Click;
            // 
            // btnCercaNumero
            // 
            btnCercaNumero.Location = new Point(280, 348);
            btnCercaNumero.Name = "btnCercaNumero";
            btnCercaNumero.Size = new Size(110, 29);
            btnCercaNumero.TabIndex = 16;
            btnCercaNumero.Text = "Cerca";
            btnCercaNumero.UseVisualStyleBackColor = true;
            btnCercaNumero.Click += btnCercaNumero_Click;
            // 
            // btnStampaDati
            // 
            btnStampaDati.Location = new Point(535, 420);
            btnStampaDati.Name = "btnStampaDati";
            btnStampaDati.Size = new Size(120, 29);
            btnStampaDati.TabIndex = 17;
            btnStampaDati.Text = "Stampa Dati";
            btnStampaDati.UseVisualStyleBackColor = true;
            btnStampaDati.Click += btnStampaDati_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(216, 243);
            label8.Name = "label8";
            label8.Size = new Size(34, 20);
            label8.TabIndex = 18;
            label8.Text = "min";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 470);
            Controls.Add(label8);
            Controls.Add(btnStampaDati);
            Controls.Add(btnCercaNumero);
            Controls.Add(btnMinutiTotali);
            Controls.Add(btnAggiungiTelefonata);
            Controls.Add(btnCreaSIM);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lstTelefonate);
            Controls.Add(txtCercaNumero);
            Controls.Add(txtDestinatario);
            Controls.Add(txtDurata);
            Controls.Add(txtCredito);
            Controls.Add(txtNumeroTelefono);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Operatore SIM";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private TextBox txtNumeroTelefono;
        private TextBox txtCredito;
        private TextBox txtDurata;
        private TextBox txtDestinatario;
        private TextBox txtCercaNumero;
        private ListBox lstTelefonate;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnCreaSIM;
        private Button btnAggiungiTelefonata;
        private Button btnMinutiTotali;
        private Button btnCercaNumero;
        private Button btnStampaDati;
        private Label label8;
    }
}