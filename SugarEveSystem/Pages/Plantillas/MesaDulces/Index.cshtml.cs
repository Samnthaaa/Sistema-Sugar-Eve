using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.MesaDulces
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Mesa de Dulces";
        public override string Titulo => "Mesa de Dulces Tematica";
        public override string Descripcion => "Diseño y montaje de mesa con dulces variados y decoracion personalizada.";
        public override string Icono => "fas fa-candy-cane";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
