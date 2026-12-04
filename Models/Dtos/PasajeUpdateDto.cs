using System.ComponentModel.DataAnnotations;

namespace T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos
{
    public class PasajeUpdateDto
    {
        [Required(ErrorMessage = "El ID del pasaje es obligatorio.")]
        [Display(Name = "ID Pasaje")]
        public int id_pasaje { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un pasajero.")]
        [Display(Name = "Pasajero")]
        public int id_pasajero { get; set; }

        [Required(ErrorMessage = "El ID de vuelo es obligatorio.")]
        [Display(Name = "ID Vuelo")]
        public int id_vuelo { get; set; }

        [Required(ErrorMessage = "La fecha de compra es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Compra")]
        public DateTime fecha_compra { get; set; }

        [Required(ErrorMessage = "El precio pagado es obligatorio.")]
        [Range(0.01, 99999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
        [Display(Name = "Precio Pagado")]
        public decimal precio_pagado { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [StringLength(20, ErrorMessage = "El estado no puede superar los 20 caracteres.")]
        [Display(Name = "Estado")]
        public string estado { get; set; } = string.Empty;
    }
}
