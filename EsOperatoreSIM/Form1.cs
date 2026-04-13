using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EsOperatoreSIM
{
    public partial class Form1 : Form
    {
        SIM sim = null;
        public Form1()
        {
            InitializeComponent();
        }
        private bool IsNumeroValido(string numero)
        {
            if (numero.Length != 10) return false;
            foreach (char c in numero)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }
        private void btnCreaSIM_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNumeroTelefono.Text) || !IsNumeroValido(txtNumeroTelefono.Text) || !double.TryParse(txtCredito.Text, out double credito) || credito < 0)
            {
                MessageBox.Show("Errore nell'inserimento dati. Il numero deve essere di 10 cifre e il credito deve essere un numero positivo.");
                return;
            }
            sim = new SIM(txtNumeroTelefono.Text, credito);
            MessageBox.Show("SIM creata con successo.");
            txtNumeroTelefono.Clear();
            txtCredito.Clear();
        }

        private void btnAggiungiTelefonata_Click(object sender, EventArgs e)
        {
            if (sim == null)
            {
                MessageBox.Show("Prima crea una SIM.");
                return;
            }
            if (string.IsNullOrEmpty(txtDestinatario.Text) || !IsNumeroValido(txtDestinatario.Text) || !int.TryParse(txtDurata.Text, out int durata) || durata <= 0)
            {
                MessageBox.Show("Inserisci correttamente il numero destinatario (10 cifre) e la durata (numero intero positivo).");
                return;
            }
            sim.AggiungiTelefonata(durata, txtDestinatario.Text);
            MessageBox.Show("Telefonata aggiunta con successo.");
            txtDurata.Clear();
            txtDestinatario.Clear();
            AggiornaList();
        }

        private void btnMinutiTotali_Click(object sender, EventArgs e)
        {
            if (sim == null)
            {
                MessageBox.Show("Crea prima una SIM.");
                return;
            }
            if (sim.telefonate.Count == 0)
            {
                MessageBox.Show("Non ci sono telefonate registrate.");
                return;
            }
            MessageBox.Show($"Minuti totali: {sim.CalcoloMinuti()} min");
        }

        private void btnCercaNumero_Click(object sender, EventArgs e)
        {
            if (sim == null)
            {
                MessageBox.Show("Crea prima una SIM.");
                return;
            }
            if (string.IsNullOrEmpty(txtCercaNumero.Text) || !IsNumeroValido(txtCercaNumero.Text))
            {
                MessageBox.Show("Inserisci un numero valido da cercare (10 cifre).");
                return;
            }
            if (sim.telefonate.Count == 0)
            {
                MessageBox.Show("Non ci sono telefonate registrate.");
                return;
            }
            int count = sim.CalcoloTelefonate(txtCercaNumero.Text);
            if (count == 0)
            {
                MessageBox.Show($"Nessuna telefonata trovata verso il numero {txtCercaNumero.Text}.");
            }
            else
            {
                MessageBox.Show($"Telefonate verso {txtCercaNumero.Text}: {count}");
            }
            txtCercaNumero.Clear();
        }

        private void btnStampaDati_Click(object sender, EventArgs e)
        {
            if (sim == null)
            {
                MessageBox.Show("Crea prima una SIM.");
                return;
            }
            lstTelefonate.Items.Clear();
            string dati = sim.StampaDati();
            string[] righe = dati.Split('\n');
            foreach (string riga in righe)
            {
                lstTelefonate.Items.Add(riga);
            }
        }

        private void AggiornaList()
        {
            lstTelefonate.Items.Clear();
            foreach (Telefonata t in sim.telefonate)
            {
                lstTelefonate.Items.Add($"Destinatario: {t.destinatario}, Durata: {t.durata} min");
            }
        }
    }
}