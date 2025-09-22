namespace ProyectoBasico.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public bool Completada { get; set; }

        public Tarea(int id, string descripcion)
        {
            Id = id;
            Descripcion = descripcion;
            Completada = false;
        }

        public override string ToString()
        {
            return $"{Id}. {Descripcion} - {(Completada ? "✅ Completada" : "⏳ Pendiente")}";
        }
    }
}
