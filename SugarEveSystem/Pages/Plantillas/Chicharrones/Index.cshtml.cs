using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Chicharrones
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Chicharrones";
        public override string Titulo => "Chicharrones Preparados";
        public override string Descripcion => "Chicharrones con cueritos, verdura, crema y salsas.";
        public override string Icono => "fas fa-pepper-hot";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
