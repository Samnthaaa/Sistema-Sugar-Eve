using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Palomitas
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Palomitas";
        public override string Titulo => "Estacion de Palomitas";
        public override string Descripcion => "Palomitas de maiz recien hechas con variedad de salsas.";
        public override string Icono => "fas fa-popcorn";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
