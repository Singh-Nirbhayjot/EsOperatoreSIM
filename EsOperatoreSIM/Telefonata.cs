using System;
using System.Collections.Generic;
using System.Text;

namespace EsOperatoreSIM
{
    public class Telefonata
    {
        public int durata;
        public string destinatario;

        public Telefonata(int durata, string destinatario)
        {
            this.durata = durata;
            this.destinatario = destinatario;
        }
    }
}
