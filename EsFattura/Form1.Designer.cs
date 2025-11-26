namespace EsFattura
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
            txtProdotto = new TextBox();
            txtImponibile = new TextBox();
            txtIVA = new TextBox();
            lstFatture = new ListBox();
            btnAggiungi = new Button();
            btnRimuovi = new Button();
            btnCalcolaIVA = new Button();
            lblDescrizione = new Label();
            lblImponibile = new Label();
            lblIva = new Label();
            SuspendLayout();
            // 
            // txtProdotto
            // 
            txtProdotto.Location = new Point(337, 86);
            txtProdotto.Name = "txtProdotto";
            txtProdotto.Size = new Size(100, 23);
            txtProdotto.TabIndex = 0;
            // 
            // txtImponibile
            // 
            txtImponibile.Location = new Point(337, 146);
            txtImponibile.Name = "txtImponibile";
            txtImponibile.Size = new Size(100, 23);
            txtImponibile.TabIndex = 1;
            // 
            // txtIVA
            // 
            txtIVA.Location = new Point(337, 206);
            txtIVA.Name = "txtIVA";
            txtIVA.Size = new Size(100, 23);
            txtIVA.TabIndex = 2;
            // 
            // lstFatture
            // 
            lstFatture.FormattingEnabled = true;
            lstFatture.ItemHeight = 15;
            lstFatture.Location = new Point(41, 53);
            lstFatture.Name = "lstFatture";
            lstFatture.Size = new Size(266, 334);
            lstFatture.TabIndex = 3;
            // 
            // btnAggiungi
            // 
            btnAggiungi.Location = new Point(362, 280);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(78, 23);
            btnAggiungi.TabIndex = 4;
            btnAggiungi.Text = "Aggiungi";
            btnAggiungi.UseVisualStyleBackColor = true;
            // 
            // btnRimuovi
            // 
            btnRimuovi.Location = new Point(440, 280);
            btnRimuovi.Name = "btnRimuovi";
            btnRimuovi.Size = new Size(78, 23);
            btnRimuovi.TabIndex = 5;
            btnRimuovi.Text = "Rimuovi";
            btnRimuovi.UseVisualStyleBackColor = true;
            // 
            // btnCalcolaIVA
            // 
            btnCalcolaIVA.Location = new Point(362, 309);
            btnCalcolaIVA.Name = "btnCalcolaIVA";
            btnCalcolaIVA.Size = new Size(156, 23);
            btnCalcolaIVA.TabIndex = 6;
            btnCalcolaIVA.Text = "Calcola IVA";
            btnCalcolaIVA.UseVisualStyleBackColor = true;
            // 
            // lblDescrizione
            // 
            lblDescrizione.AutoSize = true;
            lblDescrizione.Location = new Point(464, 89);
            lblDescrizione.Name = "lblDescrizione";
            lblDescrizione.Size = new Size(54, 15);
            lblDescrizione.TabIndex = 7;
            lblDescrizione.Text = "Prodotto";
            // 
            // lblImponibile
            // 
            lblImponibile.AutoSize = true;
            lblImponibile.Location = new Point(464, 149);
            lblImponibile.Name = "lblImponibile";
            lblImponibile.Size = new Size(64, 15);
            lblImponibile.TabIndex = 8;
            lblImponibile.Text = "Imponibile";
            // 
            // lblIva
            // 
            lblIva.AutoSize = true;
            lblIva.Location = new Point(464, 209);
            lblIva.Name = "lblIva";
            lblIva.Size = new Size(24, 15);
            lblIva.TabIndex = 9;
            lblIva.Text = "IVA";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 450);
            Controls.Add(lblIva);
            Controls.Add(lblImponibile);
            Controls.Add(lblDescrizione);
            Controls.Add(btnCalcolaIVA);
            Controls.Add(btnRimuovi);
            Controls.Add(btnAggiungi);
            Controls.Add(lstFatture);
            Controls.Add(txtIVA);
            Controls.Add(txtImponibile);
            Controls.Add(txtProdotto);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtProdotto;
        private TextBox txtImponibile;
        private TextBox txtIVA;
        private ListBox lstFatture;
        private Button btnAggiungi;
        private Button btnRimuovi;
        private Button btnCalcolaIVA;
        private Label lblDescrizione;
        private Label lblImponibile;
        private Label lblIva;
    }
}
