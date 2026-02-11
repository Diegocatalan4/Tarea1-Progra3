using System;

namespace Cafeteria
{
    public enum TipoEmpleado
    {
        Cocinero,
        Mesero
    }

    public abstract class Empleado
    {
        private string _nombre;
        private int _energia;
        private int _habilidad;
        private TipoEmpleado _tipo;

        protected Empleado(string nombre, int energia, int habilidad, TipoEmpleado tipo)
        {
            _nombre = nombre;
            Energia = energia;
            _habilidad = habilidad;
            _tipo = tipo;
        }

        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }

        public int Energia
        {
            get => _energia;
            set => _energia = value < 0 ? 0 : value;
        }

        public int Habilidad
        {
            get => _habilidad;
            set => _habilidad = value;
        }

        public TipoEmpleado Tipo => _tipo;

        public virtual void Trabajar(Empleado compañero)
        {
            Console.WriteLine($"{Nombre} colabora con {compañero.Nombre} para mejorar el servicio.");
            compañero.RecibirAyuda(Habilidad);
        }

        public void RecibirAyuda(int puntos)
        {
            Energia += puntos;
            Console.WriteLine($"{Nombre} recibe {puntos} puntos de energía. Energía actual: {Energia}");
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Nombre     : {Nombre}");
            Console.WriteLine($"Energía    : {Energia}");
            Console.WriteLine($"Habilidad  : {Habilidad}");
            Console.WriteLine($"Tipo       : {Tipo}");
        }
    }

    public class Cocinero : Empleado
    {
        private string _especialidad;

        public Cocinero(string nombre, int energia, int habilidad, string especialidad)
            : base(nombre, energia, habilidad, TipoEmpleado.Cocinero)
        {
            _especialidad = especialidad;
        }

        public string Especialidad => _especialidad;

        public override void Trabajar(Empleado compañero)
        {
            Console.WriteLine($"{Nombre} prepara {Especialidad} para apoyar a {compañero.Nombre}.");
            compañero.RecibirAyuda(Habilidad);
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Especialidad: {Especialidad}");
        }
    }

    public class Mesero : Empleado
    {
        private string _area;

        public Mesero(string nombre, int energia, int habilidad, string area)
            : base(nombre, energia, habilidad, TipoEmpleado.Mesero)
        {
            _area = area;
        }

        public string Area => _area;

        public override void Trabajar(Empleado compañero)
        {
            if (Energia < 10)
            {
                Console.WriteLine($"{Nombre} está demasiado cansado para ayudar.");
                return;
            }

            Console.WriteLine($"{Nombre} atiende el área de {Area} para apoyar a {compañero.Nombre}.");
            compañero.RecibirAyuda(Habilidad);
            Energia -= 10;
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Área       : {Area}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== SISTEMA DE EMPLEADOS DE CAFETERÍA ===\n");

            var cocinero1 = new Cocinero("Carlos", 100, 25, "Pasteles");
            var mesero1 = new Mesero("Ana", 80, 20, "Terraza");
            var cocinero2 = new Cocinero("Luis", 90, 15, "Cafés");
            var mesero2 = new Mesero("Sofía", 70, 18, "Interior");

            Console.WriteLine("--- EMPLEADOS ---\n");
            MostrarEmpleado(cocinero1);
            MostrarEmpleado(mesero1);
            MostrarEmpleado(cocinero2);
            MostrarEmpleado(mesero2);

            Console.WriteLine("\n--- TURNO DE TRABAJO ---\n");

            cocinero1.Trabajar(cocinero2);
            mesero1.Trabajar(mesero2);
            cocinero2.Trabajar(cocinero1);
            mesero2.Trabajar(mesero1);

            Console.WriteLine("\n--- ESTADO FINAL ---");

            Empleado[] empleados = { cocinero1, mesero1, cocinero2, mesero2 };

            foreach (var empleado in empleados)
            {
                Console.WriteLine($"\n{empleado.Nombre}:");
                empleado.MostrarInfo();
            }

            Console.WriteLine("\n=== FIN DEL PROGRAMA ===");
            Console.ReadKey();
        }

        static void MostrarEmpleado(Empleado empleado)
        {
            empleado.MostrarInfo();
            Console.WriteLine();
        }
    }
}
