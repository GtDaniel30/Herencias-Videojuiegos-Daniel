internal class Program
{

        static Juego[] juegos = new Juego[10];

       

        private static void Main(string[] args)
    {

        static void Main()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- GESTIÓN DE VIDEOJUEGOS ---");
                Console.WriteLine("1. Almacenar juego");
                Console.WriteLine("2. Mostrar juegos por categoría");
                Console.WriteLine("0. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: AlmacenarJuego(); break;
                    case 2: MostrarPorCategoria(); break;
                }

            } while (opcion != 0);
        }

        static void AlmacenarJuego()
        {
            for (int i = 0; i < juegos.Length; i++)
            {
                if (juegos[i] == null)
                {
                    Console.WriteLine("Tipo de juego:");
                    Console.WriteLine("1. Shoot");
                    Console.WriteLine("2. Aventura gráfica");
                    Console.WriteLine("3. Simulación");
                    int tipo = int.Parse(Console.ReadLine());

                    Console.WriteLine("Nombre:");
                    string nombre = Console.ReadLine();

                    Console.WriteLine("Año de publicación:");
                    int pub = int.Parse(Console.ReadLine());

                    Console.WriteLine("Estudio:");
                    string estudio = Console.ReadLine();

                    if (tipo == 1)
                    {
                        Console.WriteLine("PEGI:");
                        int pegi = int.Parse(Console.ReadLine());
                        juegos[i] = new JuegoShoot(nombre, pub, estudio, pegi);
                    }
                    else if (tipo == 2)
                    {
                        juegos[i] = new AventuraGrafica(nombre, pub, estudio);
                    }
                    else if (tipo == 3)
                    {
                        Console.WriteLine("Ámbito:");
                        string ambito = Console.ReadLine();
                        juegos[i] = new Simulacion(nombre, pub, estudio, ambito);
                    }

                    Console.WriteLine("Juego almacenado en posición " + i);
                    return;
                }
            }

            Console.WriteLine("No hay espacio disponible");
        }

    }

    class Juego
    {
        protected string nombre;
        protected int publicacion;
        protected string estudio;

        public Juego(string nombre, int publicacion, string estudio)
        {
            this.nombre = nombre;
            this.publicacion = publicacion;
            this.estudio = estudio;
        }

        public string ObtenerNombre()
        {
            return nombre;
        }

        public int ObtenerPublicacion()
        {
            return publicacion;
        }

        public string ObtenerEstudio()
        {
            return estudio;
        }
    }

    class JuegoShoot : Juego
    {
        int pegi;
        Random rnd = new Random();

        public JuegoShoot(string nombre, int publicacion, string estudio, int pegi)
            : base(nombre, publicacion, estudio)
        {
            this.pegi = pegi;
        }

        public int ObtenerHorasJuego()
        {
            return rnd.Next(5, 31); // entre 5 y 30 horas
        }

        public int ObtenerPegi()
        {
            return pegi;
        }
    }
    class AventuraGrafica : Juego
    {
        public AventuraGrafica(string nombre, int publicacion, string estudio)
            : base(nombre, publicacion, estudio)
        {
        }
    }
    class Simulacion : Juego
    {
        string ambito;
        Random rnd = new Random();

        public Simulacion(string nombre, int publicacion, string estudio, string ambito)
            : base(nombre, publicacion, estudio)
        {
            this.ambito = ambito;
        }

        public int ObtenerTurnos()
        {
            return rnd.Next(10, 101); // entre 10 y 100 turnos
        }

        public string ObtenerAmbito()
        {
            return ambito;
        }
    }
    static void MostrarPorCategoria()
    {
        Console.WriteLine("¿Qué categoría quieres ver?");
        Console.WriteLine("1. Shoot");
        Console.WriteLine("2. Aventura gráfica");
        Console.WriteLine("3. Simulación");
        int tipo = int.Parse(Console.ReadLine());

        for (int i = 0; i < juegos.Length; i++)
        {
            if (juegos[i] != null)
            {
                if (tipo == 1 && juegos[i] is JuegoShoot)
                {
                    JuegoShoot js = (JuegoShoot)juegos[i];
                    Console.WriteLine(js.ObtenerNombre() +
                        " | PEGI: " + js.ObtenerPegi() +
                        " | Horas: " + js.ObtenerHorasJuego());
                }
                else if (tipo == 2 && juegos[i] is AventuraGrafica)
                {
                    Console.WriteLine(juegos[i].ObtenerNombre() +
                        " | Aventura gráfica");
                }
                else if (tipo == 3 && juegos[i] is Simulacion)
                {
                    Simulacion s = (Simulacion)juegos[i];
                    Console.WriteLine(s.ObtenerNombre() +
                        " | Ámbito: " + s.ObtenerAmbito() +
                        " | Turnos: " + s.ObtenerTurnos());
                }
            }
        }
    }
}



