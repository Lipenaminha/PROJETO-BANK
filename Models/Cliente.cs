using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetoBanco.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        
        public string Nome { get; set; }

        public string Sobrenome {get; set;}

        public DateTime DataNascimento { get; set; }

        public string Cpf { get; set; }       

          // RELACIONAMENTOS
    public Conta Conta { get; set; }   // 1 pra 1
    public Login Login { get; set; }   // 1 pra 1 

        


    }
}