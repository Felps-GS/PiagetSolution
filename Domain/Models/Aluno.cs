using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Aluno : Base
    {
        public String? Nome { get; set; }
        public String? Telefone { get; set; }
        public String? Email { get; set; }
    }
}
