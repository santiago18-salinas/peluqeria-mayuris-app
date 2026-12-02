using SQLite;
namespace Peluqueria_Mayuris.Models
{
    public class Cita
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NombreClienta { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = "Repolarización";
        public DateTime FechaHoraInicio { get; set; }
        public int DuracionMinutos { get; set; } = 90;

        [Ignore]
        public DateTime FechaHoraFin => FechaHoraInicio.AddMinutes(DuracionMinutos);
    }
}
