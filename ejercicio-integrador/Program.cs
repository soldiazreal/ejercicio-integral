namespace ejercicio_integrador
{

    class Instancia
    {
        protected String version;
        protected String sistemaOperativo;
        protected int estado;


        public void cambiarEstado(int estado)
        {
            this.estado = estado;
        }

        public void levantarInstancia()
        {
            cambiarEstado(1);
            Console.WriteLine("Se ha levantado correctamente la instancia");
        }

        public void bajarInstancia()
        {
            cambiarEstado(0);
            Console.WriteLine("Se apago la instancia");
        }


        public Instancia(string version, string sistemaOperativo)
        {
            this.version = version;
            this.sistemaOperativo = sistemaOperativo;
            this.estado = 0;
        }

        public Instancia()
        {
        }

        public Instancia(string version, string sistemaOperativo, int estado) : this(version, sistemaOperativo)
        {
            this.version = version;
            this.sistemaOperativo = sistemaOperativo;
            this.estado = estado;
        }
    }

    class ProcesoDeDatos: Instancia
    {
        private String datosOrigen;
        private String datosFin;

        public void clonarBaseDeDatos()
        {
            Console.WriteLine("Clonando base de datos");
        }

        public void filtrarBaseDeDatos()
        {
            Console.WriteLine("Filtrando base");
        }

        public void almacenar()
        {
            Console.WriteLine("Almacenar proceso");
        }

        public ProcesoDeDatos() { }

        public ProcesoDeDatos(string datosOrigen, string datosFin, string version, string sistemaOperativo):base(version, sistemaOperativo)
        {
            this.datosOrigen = datosOrigen;
            this.datosFin = datosFin;

            Console.WriteLine("Posee acceso a datos de origen almacenados y datos de fin almacenados");

        }
        
    }

    class Aplicacion : Instancia
    {
        private string versionLenguaje;
        private string urlDB;

        public void implementar()
        {
            Console.WriteLine("Implementando aplicacion");
        }

        public void publicar()
        {
            Console.WriteLine("Publicando en nube");
        }

        public Aplicacion()
        {
        }

        public Aplicacion(string versionLenguaje, string urlDB, string version, string sistemaOperativo) : base(version, sistemaOperativo)
        {
            this.versionLenguaje = versionLenguaje;
            this.urlDB = urlDB;

            Console.WriteLine("Version del sistema operativo instalada en la version deseada");
            Console.WriteLine("Acceso correcto a la base de datos");

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Instancia[] instancias =
            [
                new Aplicacion("4.7", "mysql.com", "1.0.0", "iOS"),
                new Aplicacion("5.1", "mongoDB.com", "2.4.0", "Windows"),
                new ProcesoDeDatos("datos entrada", "datos salida", "0.0.99", "Ubuntu"),
                new ProcesoDeDatos("entrada", "salida", "1.4.1", "SmartPos"),
            ];
            foreach(Instancia instancia in instancias) 
            {
                instancia.levantarInstancia();
                instancia.bajarInstancia();
            }
        }
    }
}
