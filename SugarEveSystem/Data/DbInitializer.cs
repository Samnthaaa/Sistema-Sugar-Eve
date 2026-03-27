using SugarEveSystem.Models;
using System.Linq;
using System.Collections.Generic;

namespace SugarEveSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(SugarEveContext context)
        {
            // For development: Force recreation of database to sync schema changes (like new columns)
            // context.Database.EnsureDeleted(); 
            context.Database.EnsureCreated();

            // Seed Servicios if not exists
            if (!context.Servicios.Any())
            {
                var servicios = new List<Servicio>
                {
                    new Servicio { Nombre = "Algodones", Icono = "fas fa-cloud" },
                    new Servicio { Nombre = "Palomitas", Icono = "fas fa-popcorn" },
                    new Servicio { Nombre = "Churros", Icono = "fas fa-hotdog" },
                    new Servicio { Nombre = "Mesa de Dulces", Icono = "fas fa-candy-cane" },
                    new Servicio { Nombre = "Barra de Snacks", Icono = "fas fa-cookie" },
                    new Servicio { Nombre = "Miniferia", Icono = "fas fa-gamepad" },
                    new Servicio { Nombre = "Backdrops", Icono = "fas fa-camera" },
                    new Servicio { Nombre = "Catalogo de Paneles", Icono = "fas fa-palette" },
                    new Servicio { Nombre = "Chicharrones", Icono = "fas fa-pepper-hot" },
                    new Servicio { Nombre = "Dorilocos", Icono = "fas fa-fire" },
                    new Servicio { Nombre = "Esquites", Icono = "fas fa-corn" },
                    new Servicio { Nombre = "Fresas con Crema", Icono = "fas fa-ice-cream" },
                    new Servicio { Nombre = "Charcuteria", Icono = "fas fa-cheese" },
                    new Servicio { Nombre = "Bocadillos", Icono = "fas fa-utensils" }
                };
                context.Servicios.AddRange(servicios);
                context.SaveChanges();
            }

            // Always ensure Checklists are seeded if empty
            if (context.Checklists.Any()) return; 


            var allServicios = context.Servicios.ToList();

            void AddItems(string servMatch, params string[] items) {
                var s = allServicios.FirstOrDefault(x => x.Nombre.Contains(servMatch, System.StringComparison.OrdinalIgnoreCase));
                if (s != null) {
                    foreach (var item in items) {
                        context.Checklists.Add(new Checklist { ServicioId = s.Id, Nombre = item });
                    }
                }
            }

            // PDF Sourced Data
            void AddItemsCat(string servMatch, string cat, params string[] items) {
                var s = allServicios.FirstOrDefault(x => x.Nombre.Contains(servMatch, System.StringComparison.OrdinalIgnoreCase));
                if (s != null) {
                    foreach (var item in items) {
                        context.Checklists.Add(new Checklist { ServicioId = s.Id, Nombre = item, Categoria = cat });
                    }
                }
            }

            // ALGODONES
            AddItemsCat("Algodones", "ALISTAR", "Azúcar", "Cuchara p/azúcar", "Palitos de madera y recipiente ()", "Cerillos");
            AddItemsCat("Algodones", "ALISTAR", "Mandil", "Cubrebocas", "Guantes", "Gorra o red p/cabello");
            AddItemsCat("Algodones", "ALISTAR MOBILIARIO", "puesto/tapa puesto", "Algodonera", "Herrería y techo tela", "Bolsa p/basura", "Letrero", "Extensión", "Trapo y atomizador", "Cajas", "Tanque de gas");

            // PALOMITAS
            AddItemsCat("Palomitas", "ALISTAR", "Maíz palomero", "Salsa picante", "Bolsas craft", "Aceite", "Medidas/ palas para rellenar", "Sal");
            AddItemsCat("Palomitas", "ALISTAR", "Mandil", "Cubrebocas", "Guantes", "Gorra o red p/cabello");
            AddItemsCat("Palomitas", "ALISTAR MOBILIARIO", "puesto/tapa puesto", "Palomera", "Herrería y techo tela", "Bolsa p/basura", "Letrero", "Extensión", "Trapo y atomizador", "Caja para repartir");

            // CHURROS
            AddItemsCat("Churros", "ALISTAR", "Cafés", "Toppings", "Churros", "Bolsas craft", "Agua de garrafón");
            AddItemsCat("Churros", "ALISTAR", "Mandil", "Cubrebocas", "Guantes", "Gorra o red p/cabello");
            AddItemsCat("Churros", "ALISTAR MOBILIARIO", "puesto/tapa puesto", "Cajas", "Herrería y techo tela", "Cafeteras", "Letrero", "Bolsas de basura", "Trapo y atomizador", "Extensión", "Charola p/repartir", "Tijeras");

            // MESA DE DULCES
            AddItemsCat("Mesa de Dulces", "ALISTAR", "Portaretratos", "Floreros", "Paneles", "Patas", "Dulces y bases", "Letrero LED", "Reflectores", "Tiras LED", "Extensiones", "Mesas", "Cortesías", "Elevadores", "Diseño enviado");

            // BACKDROPS
            AddItemsCat("Backdrops", "ALISTAR", "Letrero LED", "Patas", "Mesas", "Cortesías", "Reflectores", "Tiras LED", "Extensiones", "Paneles", "Diseño enviado");

            // MINIFERIA
            AddItemsCat("Miniferia", "ALISTAR", "Estructuras", "Tablas p/escribir", "Estr. techo triángulo", "Fundas p/vestir", "Premios y ligas", "Casacas", "Gorras", "Bancos", "Tickets y lápices", "Caseta de premios");
            AddItemsCat("Miniferia", "JUEGOS", "Canicas", "Fútbol", "Basquetbol", "Pesca de patitos", "Caza de patos", "Lanzamiento de pelotas", "Dardos", "Aros");

            // CHICHARRONES
            AddItemsCat("Chicharrones", "ALISTAR", "Jitomate (medias lunas)", "Crema (en duyas)", "Col/lechuga (picar fina)", "Aguacate", "Cueritos (cortes chicos)", "Chicharrones", "Limones", "Queso");
            AddItemsCat("Chicharrones", "ALISTAR", "Servilletas y servilletero", "Sal", "Tenedores y recipiente", "Cuchara p/aguacate", "Polipapel/ plato desechable", "Salsa picante", "Mandiles, cubrebocas, guantes, gorra y red p/cabello");
            AddItemsCat("Chicharrones", "ALISTAR MOBILIARIO", "Barra, tapa de barra", "Pinzas doradas", "Insertos", "Hielera y geles azules", "Letreros", "Trapo y atomizador", "Sombrilla y base", "Bolsa para basura");

            // DORILOCOS
            AddItemsCat("Dorilocos", "ALISTAR", "Doritos", "Jicama cuadritos", "Pepino cuadritos", "Zanahoria rallada", "Limones en 4 partes", "Inserto: cacahuates + gomitas + churritos");
            AddItemsCat("Dorilocos", "ALISTAR", "Servilletas y servilletero", "Sal/ tijeras", "Tenedores y recipiente", "Chile en polvo", "Polipapel/ plato desechable", "Salsa picante", "Mandiles, cubrebocas, guantes, gorra y red p/cabello");
            AddItemsCat("Dorilocos", "ALISTAR MOBILIARIO", "Barra, tapa de barra", "Pinzas doradas", "Insertos", "Hielera y geles azules", "Letreros", "Trapo y atomizador", "Sombrilla y base", "Bolsa para basura");

            // ESQUITES
            AddItemsCat("Esquites", "ALISTAR", "Queso y mayonesa", "Cucharones", "Olla de esquites", "Palas p/mayonesa", "Chile en polvo", "Cuchara p/queso", "Limones", "Recipiente p/cucharas", "Vasos p/esquites", "Cucharas");
            AddItemsCat("Esquites", "ALISTAR", "Servilletas y servilleteros", "Recipiente p/limones", "Trapo y atomizador", "Florero", "Recipiente p/queso", "Portaretratos", "Mandiles, cubrebocas, guantes, gorra y red p/cabello");
            AddItemsCat("Esquites", "MOBILIARIO", "Barra, tapa de barra", "Bolsa de basura", "Ollas para servir", "Parrilla", "Tanque de gas");

            // FRESAS CON CREMA
            AddItemsCat("Fresas con Crema", "ALISTAR", "Fresas c/crema", "Servilletas y servilletero", "Cuchara para servir", "Cucharas", "Toppings", "Recipiente p/cucharas", "Vasos p/servir");
            AddItemsCat("Fresas con Crema", "ALISTAR", "Insertos y playo", "Florero y flores", "Trapo y atomizador", "Portaretratos", "Mandiles, cubrebocas, guantes, gorra y red p/cabello");
            AddItemsCat("Fresas con Crema", "MOBILIARIO", "Barra, tapa de barra", "Bolsa de basura", "Sombrilla", "Base para sombrilla");

            // CHARCUTERIA
            AddItemsCat("Charcuteria", "ALISTAR", "Banderillas de carnes, quesos y frutas", "Vasos de charcuteria", "Servilletas y servilletero", "Vasos p/servir", "Florero");
            AddItemsCat("Charcuteria", "ALISTAR", "Trapo y atomizador", "Portaretratos", "Mandiles, cubrebocas, guantes y red p/cabello", "Bolsa de basura");
            AddItemsCat("Charcuteria", "MOBILIARIO", "Barra, tapa de barra", "Tapete", "Palma decorativa", "Panel", "Estantes y tornillos");

            // BOCADILLOS
            AddItemsCat("Bocadillos", "ALISTAR", "Bocadillos", "Bebida", "Vino", "Tabla charcutería", "Servilletas y servilletero");
            AddItemsCat("Bocadillos", "ALISTAR", "Trapo y atomizador", "Florero y flores", "Portaretratos", "Pinzas doradas", "Mandiles, cubrebocas, guantes y red p/cabello");
            AddItemsCat("Bocadillos", "MOBILIARIO", "Barra, tapa de barra", "Jarras", "Bases p/alimentos", "Tinas para el vino", "Copas", "Bancos de madera p/tina", "Platos");

            // VASITOS LOCOS
            AddItemsCat("Vasitos Locos", "ALISTAR INSUMOS", "Picar fruta y vegetales", "Todo ponerlo en los insertos y playo", "Botanas en insertos y playo");
            AddItemsCat("Vasitos Locos", "ALISTAR", "Limones, tabla, cuchillo", "Botellas chamoy y salsa", "Servilletas y servilletero", "Vasos de 1/2", "Tenedores y recipiente p/tenedores", "Mandiles", "Sal", "Cubrebocas, guantes, red p/cabello, gorras", "Chile en polvo");
            AddItemsCat("Vasitos Locos", "ALISTAR MOBILIARIO", "Barra, tapa de barra", "Sombrilla", "Insertos", "Pinzas", "Base p/ sombrilla", "Palita p/cacahuates", "Hielera", "Bolsa p/basura", "Trapos y atomizador", "Letrero", "Geles azules");

            // CUMPLEAÑOS
            AddItemsCat("Cumpleaños", "ALISTAR", "Pasteles", "Regalos", "Paquetes de café");
            AddItemsCat("Cumpleaños", "ALISTAR", "Barra, tapa de barra", "Bolsa p/basura", "Servilletas y servilletero", "Tijeras", "Cafetera", "Cucharas y recipiente p/cucharas", "Palas p/pastel", "Florero", "Platos y cucharas desechables", "Velas", "Encendedor/cerillos", "Cubrebocas, guantes, red p/cabello, gorras", "Trapo y atomizador");
;

            context.SaveChanges();
        }
    }
}
