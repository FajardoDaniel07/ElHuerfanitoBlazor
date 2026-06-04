using System;
using System.Collections.Generic;
using System.Text;

namespace HuerfanitoControlador.Entidades
{
    public class Mascota
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int Edad { get; set; }

        public string Estado { get; set; } = "Disponible";

        public int TipoMascotaId { get; set; }

        public TipoMascota? TipoMascota { get; set; }
    }
}
