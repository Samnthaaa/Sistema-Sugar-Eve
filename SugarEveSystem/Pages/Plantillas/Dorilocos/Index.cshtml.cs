using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Dorilocos
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Dorilocos";
        public override string Titulo => "Estacion de Dorilocos";
        public override string Descripcion => "Botana preparada con Doritos, cueritos, jicama, pepino y salsas.";
        public override string Icono => "fas fa-fire";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
