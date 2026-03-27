using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Algodones
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Algodones";
        public override string Titulo => "Estacion de Algodones";
        public override string Descripcion => "Carrito de algodones de azucar frescos en el evento.";
        public override string Icono => "fas fa-cloud";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
