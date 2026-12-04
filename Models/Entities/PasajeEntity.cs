namespace T2CAMPOSCRUZJHOSEPANTONY.Models.Entities
{
    public class PasajeEntity
    {
        public int id_pasaje { get; set; }
        public DateTime fecha_compra { get; set; }
        public decimal precio_pagado { get; set; }
        public string estado { get; set; } = string.Empty;
        public int id_pasajero { get; set; }
        public string nompasajero { get; set; } = string.Empty;
        public int id_vuelo { get; set; }
        public string ruta { get; set; } = string.Empty;
        public string aerolinea { get; set; } = string.Empty;
        public DateTime fecha_salida { get; set; }
    }
}
