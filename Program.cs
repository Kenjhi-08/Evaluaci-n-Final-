using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Evaluacion_Final
{
    public class Combo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
    }

    internal class Program
    {
        const int NUM_TURNOS = 2;
        const int MAX_RESERVAS_POR_TURNO = 20;

        static string[,] matrizReservas = new string[NUM_TURNOS, MAX_RESERVAS_POR_TURNO];

        static List<Combo> combos = new List<Combo>
        {
            new Combo { Id = 1, Nombre = "Combo 1: Café + Pan", Precio = 3.50 },
            new Combo { Id = 2, Nombre = "Combo 2: Jugo + Sándwich", Precio = 5.00 },
            new Combo { Id = 3, Nombre = "Combo 3: Ensalada + Agua", Precio = 4.25 },
            new Combo { Id = 4, Nombre = "Combo 4: Sopa + Pan", Precio = 6.00 }
        };

        static void MostrarMenuCombos()
        {
            Console.WriteLine("\n### ☕ Menú de Combos Disponibles ###");
            foreach (var combo in combos)
            {
                Console.WriteLine($"- ID {combo.Id}: {combo.Nombre} (Precio: {combo.Precio:C})");
            }
        }

        static string ObtenerNombreTurno(int turno)
        {
            return turno == 0 ? "Mañana" : "Tarde";
        }

        static int ObtenerCupoDisponible(int turno)
        {
            for (int col = 0; col < MAX_RESERVAS_POR_TURNO; col++)
            {
                if (string.IsNullOrEmpty(matrizReservas[turno, col]))
                {
                    return col;
                }
            }
            return -1;
        }

        static bool RegistrarReserva(int turno, string nombreEstudiante, int idCombo)
        {
            int cupo = ObtenerCupoDisponible(turno);
            string nombreTurno = ObtenerNombreTurno(turno);

            if (cupo != -1)
            {
                string infoReserva = $"{nombreEstudiante}|{idCombo}";
                matrizReservas[turno, cupo] = infoReserva;
                Console.WriteLine($"\n✅ Reserva registrada con éxito para {nombreEstudiante} en turno {nombreTurno} (Cupo #{cupo + 1}).");
                return true;
            }
            else
            {
                Console.WriteLine($"\n❌ No hay cupos disponibles para el turno de {nombreTurno}. (Límite: {MAX_RESERVAS_POR_TURNO})");
                return false;
            }
        }

        static bool CancelarReserva(int turno, string nombreEstudiante)
        {
            string nombreTurno = ObtenerNombreTurno(turno);
            string nombreBuscado = nombreEstudiante.ToLower();
            bool cancelada = false;

            for (int col = 0; col < MAX_RESERVAS_POR_TURNO; col++)
            {
                string reserva = matrizReservas[turno, col];

                if (!string.IsNullOrEmpty(reserva))
                {
                    string[] partes = reserva.Split('|');
                    string nombreGuardado = partes[0].ToLower();

                    if (nombreGuardado.Equals(nombreBuscado))
                    {
                        matrizReservas[turno, col] = null;
                        Console.WriteLine($"\n✅ Reserva de {nombreEstudiante} cancelada con éxito del turno {nombreTurno} (Cupo #{col + 1}).");
                        cancelada = true;
                        return true;
                    }
                }
            }

            if (!cancelada)
            {
                Console.WriteLine($"\n❌ No se encontró ninguna reserva para '{nombreEstudiante}' en el turno de {nombreTurno}.");
            }
            return cancelada;
        }

        static void ListarReservasPorTurno(int turno)
        {
            string nombreTurno = ObtenerNombreTurno(turno);
            Console.WriteLine($"\n### 📄 Reservas para el Turno de {nombreTurno} ###");
            bool encontrado = false;
            int contador = 0;

            for (int col = 0; col < MAX_RESERVAS_POR_TURNO; col++)
            {
                string reserva = matrizReservas[turno, col];
                if (!string.IsNullOrEmpty(reserva))
                {
                    encontrado = true;
                    string[] partes = reserva.Split('|');
                    string nombre = partes[0];
                    int idCombo = int.Parse(partes[1]);
                    string nombreCombo = combos.FirstOrDefault(c => c.Id == idCombo)?.Nombre ?? "Desconocido";

                    Console.WriteLine($"[Cupo {col + 1}]: Estudiante: {nombre}, Combo: {nombreCombo}");
                    contador++;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine($"No hay reservas activas en el turno de {nombreTurno}.");
            }
            else
            {
                Console.WriteLine($"\nTotal de reservas activas: {contador}/{MAX_RESERVAS_POR_TURNO}");
            }
        }

        static double CalcularIngresosPorTurno(int turno)
        {
            double ingresos = 0.0;

            for (int col = 0; col < MAX_RESERVAS_POR_TURNO; col++)
            {
                string reserva = matrizReservas[turno, col];

                if (!string.IsNullOrEmpty(reserva))
                {
                    string[] partes = reserva.Split('|');
                    if (partes.Length == 2 && int.TryParse(partes[1], out int idCombo))
                    {
                        Combo comboSeleccionado = combos.FirstOrDefault(c => c.Id == idCombo);

                        if (comboSeleccionado != null)
                        {
                            ingresos += comboSeleccionado.Precio;
                        }
                    }
                }
            }
            return ingresos;
        }

        static double CalcularIngresosTotales()
        {
            return CalcularIngresosPorTurno(0) + CalcularIngresosPorTurno(1);
        }

        static void BuscarReservaPorNombre(string nombreEstudiante)
        {
            Console.WriteLine($"Buscando reservas para: {nombreEstudiante}...");

            bool encontrado = false;
            string nombreBuscado = nombreEstudiante.ToLower();

            for (int fila = 0; fila < NUM_TURNOS; fila++)
            {
                string nombreTurno = ObtenerNombreTurno(fila);

                for (int col = 0; col < MAX_RESERVAS_POR_TURNO; col++)
                {
                    string reserva = matrizReservas[fila, col];

                    if (!string.IsNullOrEmpty(reserva))
                    {
                        string[] partes = reserva.Split('|');
                        string nombreGuardado = partes[0].ToLower();
                        int idCombo = int.Parse(partes[1]);
                        string nombreCombo = combos.FirstOrDefault(c => c.Id == idCombo)?.Nombre ?? "Desconocido";

                        if (nombreGuardado.Equals(nombreBuscado))
                        {
                            encontrado = true;
                            Console.WriteLine($"- Encontrada: Turno: {nombreTurno}, Combo: {nombreCombo} (Cupo #{col + 1})");
                        }
                    }
                }
            }

            if (!encontrado)
            {
                Console.WriteLine($"No se encontraron reservas para el estudiante '{nombreEstudiante}'.");
            }
        }

        static void PausaYLimpieza()
        {
            Console.WriteLine("\nPresione cualquier tecla para volver al Menú Principal...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void HandleRegistro()
        {
            Console.Clear();
            Console.WriteLine("\n--- REGISTRAR RESERVA ---");
            MostrarMenuCombos();

            Console.Write("Ingrese el turno (0 para Mañana, 1 para Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || turno < 0 || turno >= NUM_TURNOS)
            {
                Console.WriteLine("Turno no válido.");
                PausaYLimpieza(); return;
            }

            Console.Write("Ingrese el nombre del estudiante: ");
            string nombre = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PausaYLimpieza(); return;
            }

            Console.Write("Ingrese el ID del combo deseado: ");
            if (!int.TryParse(Console.ReadLine(), out int idCombo) || combos.All(c => c.Id != idCombo))
            {
                Console.WriteLine("ID de combo no válido.");
                PausaYLimpieza(); return;
            }

            RegistrarReserva(turno, nombre, idCombo);
            PausaYLimpieza();
        }

        static void HandleCancelacion()
        {
            Console.Clear();
            Console.WriteLine("\n--- CANCELAR RESERVA ---");

            Console.Write("Ingrese el turno de la reserva a cancelar (0 para Mañana, 1 para Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || turno < 0 || turno >= NUM_TURNOS)
            {
                Console.WriteLine("Turno no válido.");
                PausaYLimpieza(); return;
            }

            Console.Write("Ingrese el nombre del estudiante cuya reserva desea cancelar: ");
            string nombre = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PausaYLimpieza(); return;
            }

            CancelarReserva(turno, nombre);
            PausaYLimpieza();
        }

        static void HandleListado()
        {
            Console.Clear();
            Console.WriteLine("\n--- LISTAR RESERVAS ---");
            Console.Write("Ingrese el turno a listar (0 para Mañana, 1 para Tarde): ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || turno < 0 || turno >= NUM_TURNOS)
            {
                Console.WriteLine("Turno no válido.");
                PausaYLimpieza(); return;
            }
            ListarReservasPorTurno(turno);
            PausaYLimpieza();
        }

        static void HandleReportes()
        {
            Console.Clear();
            Console.WriteLine("\n--- 📊 REPORTES DE INGRESOS ---");

            double ingresosManana = CalcularIngresosPorTurno(0);
            double ingresosTarde = CalcularIngresosPorTurno(1);

            Console.WriteLine($"- Ingresos Turno Mañana: {ingresosManana:C}");
            Console.WriteLine($"- Ingresos Turno Tarde: {ingresosTarde:C}");

            double ingresosTotales = CalcularIngresosTotales();
            Console.WriteLine($"\n** INGRESOS TOTALES DEL DÍA: {ingresosTotales:C} **");

            PausaYLimpieza();
        }

        static void HandleBusqueda()
        {
            Console.Clear();
            Console.WriteLine("\n--- 🔎 BUSCAR RESERVA ---");

            Console.Write("Ingrese el nombre del estudiante a buscar: ");
            string nombre = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PausaYLimpieza(); return;
            }

            BuscarReservaPorNombre(nombre);
            PausaYLimpieza();
        }

        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("    SISTEMA DE RESERVAS DE CAFETERÍA UNIVERSITARIA");
            Console.WriteLine("            FUNDAMENTOS DE ALGORITMOS");
            Console.WriteLine("==================================================");

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n### Menú Principal ###");
                Console.WriteLine("1. Registrar reserva");
                Console.WriteLine("2. Cancelar reserva");
                Console.WriteLine("3. Listar reservas por turno");
                Console.WriteLine("4. Reportes (Ingresos por turno y Totales)");
                Console.WriteLine("5. Buscar reserva por nombre del estudiante");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    switch (opcion)
                    {
                        case 1: HandleRegistro(); break;
                        case 2: HandleCancelacion(); break;
                        case 3: HandleListado(); break;
                        case 4: HandleReportes(); break;
                        case 5: HandleBusqueda(); break;
                        case 6:
                            salir = true;
                            Console.WriteLine("Saliendo del sistema. ¡Buen examen!");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intente de nuevo.");
                            PausaYLimpieza();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada no válida. Por favor, ingrese un número.");
                    PausaYLimpieza();
                }
            }
        }
    }
}