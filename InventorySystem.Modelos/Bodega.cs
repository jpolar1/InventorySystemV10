using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace InventorySystem.Modelos
{
    public class Bodega
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nombre de la Bodega es Requerido")]
        [MaxLength(60, ErrorMessage = "Nombre debe ser Maximo 60 Caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Descripcion de la Bodega es Requerido")]
        [MaxLength(100, ErrorMessage = "Descripcion debe ser Maximo 100 Caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Estado de la Bodega es Requerido")]
        public bool Estado { get; set; }
    }
}
