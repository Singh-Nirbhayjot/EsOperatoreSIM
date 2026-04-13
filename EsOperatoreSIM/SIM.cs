using System;
using System.Collections.Generic;
using System.Text;

namespace EsOperatoreSIM
{
    public class SIM
    {
        //costruttore per creare sim con numero, credito e lst vuota
        public string numeroProprietario;
        public double credito;
        public List<Telefonata> telefonate;
        public SIM(string numeroProprietario, double credito)
        {
            this.numeroProprietario = numeroProprietario;
            this.credito = credito;
            this.telefonate = new List<Telefonata>();
        }
        //metodo per inserire telefonata
        //numero destinatario, durata
        public void AggiungiTelefonata(int durata, string numeroDestinatario)
        {
            Telefonata t = new Telefonata(durata, numeroDestinatario);
            telefonate.Add(t);
        }
        //calcolo minuti totali chiamate
        //foreach telefonata in Telefonate e sommai durata e return totale
        public int CalcoloMinuti()
        {
            int totale = 0;
            foreach(Telefonata t in  telefonate)
            {
                totale += t.durata;
            }
            return totale;
        }
        //Calcolo telefonate verso un numero
        //foreach telefonata in telefonate. cerchi t.numero. return int contatore
        public int CalcoloTelefonate(string numero)
        {
            int contatore = 0;
            foreach(Telefonata t in telefonate)
            {
                if(t.destinatario == numero)
                {
                    contatore++;
                }
            }
            return contatore;
        }
        //stampa dati e elenco telefonate
        public string StampaDati()
        {
            string dati = $"Numero: {numeroProprietario}\nCredito: {credito}€\nTelefonate:";
            foreach(Telefonata t in telefonate)
            {
                dati += $"Destinatario: {t.destinatario}, Durata: {t.durata}min\n";
            }
            return dati;
        }
    }



}
