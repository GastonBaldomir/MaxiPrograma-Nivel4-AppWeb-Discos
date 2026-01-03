using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio
{
    public class Estilo
    {
       
        public int Id { get; set; }

        [Display(Name = "Estilo")]
        public string Descripcion { get; set; }
        
    }
}
