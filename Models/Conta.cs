using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetoBanco.Models{
    
    public class Conta
    {
      public int Id { get; set; }

        public decimal Saldo { get; set; }

        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; }

        public List<Transacao> Transacoes { get; set; }


    }
    
    }

