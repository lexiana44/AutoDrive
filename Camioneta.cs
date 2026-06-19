using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrive
{
    class Camioneta : Vehiculo
    {
        public bool Traccion4x4 { get; set; }

        public Camioneta(string marca, bool traccion4x4)
            : base(marca)
        {
            Traccion4x4 = traccion4x4;
        }

        public override string Arrancar()
        {
            string tipoTraccion = Traccion4x4 ? "con tracción 4x4" : "sin tracción 4x4";
            return $"La camioneta {Marca} arranca {tipoTraccion}.";
        }
    }
}