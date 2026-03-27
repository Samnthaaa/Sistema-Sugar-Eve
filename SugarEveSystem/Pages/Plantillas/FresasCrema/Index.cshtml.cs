using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.FresasCrema
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Fresas con Crema";
        public override string Titulo => "Barra de Fresas con Crema";
        public override string Descripcion => "Fresas frescas acompañadas de crema dulce y variedad de toppings.";
        public override string Icono => "fas fa-ice-cream";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
