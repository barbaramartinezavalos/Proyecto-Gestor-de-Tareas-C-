using ProyectoBasico.Models;

namespace ProyectoBasico.Services
{
    public class TareaService
    {
        private List<Tarea> tareas = new List<Tarea>();
        private string filePath = "ProyectoBasico/Data/tareas.txt";

        public TareaService()
        {
            CargarDesdeArchivo();
        }

        public void Agregar(string descripcion)
        {
            int id = tareas.Count == 0 ? 1 : tareas.Max(t => t.Id) + 1;
            tareas.Add(new Tarea(id, descripcion));
            GuardarEnArchivo();
        }

        public void Listar()
        {
            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas registradas.");
                return;
            }

            foreach (var tarea in tareas)
            {
                Console.WriteLine(tarea);
            }
        }

        public void Completar(int id)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
            {
                tarea.Completada = true;
                GuardarEnArchivo();
            }
            else
            {
                Console.WriteLine("No se encontró la tarea.");
            }
        }

        private void GuardarEnArchivo()
        {
            Directory.CreateDirectory("ProyectoBasico/Data");
            File.WriteAllLines(filePath, tareas.Select(t => $"{t.Id}|{t.Descripcion}|{t.Completada}"));
        }

        private void CargarDesdeArchivo()
        {
            if (!File.Exists(filePath)) return;

            var lineas = File.ReadAllLines(filePath);
            foreach (var linea in lineas)
            {
                var partes = linea.Split('|');
                tareas.Add(new Tarea(int.Parse(partes[0]), partes[1])
                {
                    Completada = bool.Parse(partes[2])
                });
            }
        }
    }
}
