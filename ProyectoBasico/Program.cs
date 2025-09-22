using ProyectoBasico.Services;

class Program
{
    static void Main(string[] args)
    {
        TareaService service = new TareaService();
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("====== GESTOR DE TAREAS ======");
            Console.WriteLine("1. Listar tareas");
            Console.WriteLine("2. Agregar tarea");
            Console.WriteLine("3. Completar tarea");
            Console.WriteLine("0. Salir");
            Console.Write("Selecciona una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    service.Listar();
                    Console.ReadKey();
                    break;

                case 2:
                    Console.Clear();
                    Console.Write("Descripción de la tarea: ");
                    string descripcion = Console.ReadLine();
                    service.Agregar(descripcion);
                    Console.WriteLine("✅ Tarea agregada.");
                    Console.ReadKey();
                    break;

                case 3:
                    Console.Clear();
                    Console.Write("ID de la tarea a completar: ");
                    int id;
                    if (int.TryParse(Console.ReadLine(), out id))
                    {
                        service.Completar(id);
                        Console.WriteLine("✔️ Tarea marcada como completada.");
                    }
                    else
                    {
                        Console.WriteLine("❌ ID inválido.");
                    }
                    Console.ReadKey();
                    break;

                case 0:
                    Console.WriteLine("👋 Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("❌ Opción inválida.");
                    Console.ReadKey();
                    break;
            }
        } while (opcion != 0);
    }
}
