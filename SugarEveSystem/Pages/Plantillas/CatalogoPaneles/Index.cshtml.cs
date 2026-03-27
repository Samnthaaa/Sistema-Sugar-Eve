using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.CatalogoPaneles
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Catalogo de Paneles";
        public override string Titulo => "Venta/Renta de Paneles";
        public override string Descripcion => "Diseño y fabricacion de paneles decorativos personalizados.";
        public override string Icono => "fas fa-palette";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
