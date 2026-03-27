using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Esquites
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Esquites";
        public override string Titulo => "Estacion de Esquites";
        public override string Descripcion => "Elotes desgranados preparados con mayonesa, queso y chile.";
        public override string Icono => "fas fa-stroopwafel";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
