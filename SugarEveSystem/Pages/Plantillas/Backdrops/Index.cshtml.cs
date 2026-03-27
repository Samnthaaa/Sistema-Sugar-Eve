using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Backdrops
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Backdrops";
        public override string Titulo => "Muros y Backdrops";
        public override string Descripcion => "Estructuras decorativas para sesiones fotograficas y fondos de evento.";
        public override string Icono => "fas fa-camera";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
