using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Churros
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Churros";
        public override string Titulo => "Estacion de Churros";
        public override string Descripcion => "Churros crujientes con azucar, canela y una variedad de toppings.";
        public override string Icono => "fas fa-hotdog";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
