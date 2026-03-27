using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Bocadillos
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Bocadillos";
        public override string Titulo => "Barra de Bocadillos";
        public override string Descripcion => "Variedad de bocatines, canapes y aperitivos gourmet para el evento.";
        public override string Icono => "fas fa-utensils";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
